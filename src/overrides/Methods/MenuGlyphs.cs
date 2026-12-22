using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.UI;

// Hand-ported input glyph lookup (recovered bodies + disassembly).
namespace Rewired.Glyphs
{
    public abstract partial class GlyphSet
    {
        // the same body serves EntryBase and EntryBase<TValue>
        public abstract partial class EntryBase { public EntryBase() : base() { } }
    }

    public partial class SpriteGlyphSet
    {
        // EntryBase<TValue>.GetValue cannot be hand-ported (its id collides with the abstract EntryBase.GetValue), so the only user overrides it
        public partial class Entry { public override object GetValue() => this._value; }
    }

    public partial class GlyphSetCollection
    {
        public virtual IEnumerable<GlyphSet> IterateSetsRecursively(List<GlyphSetCollection> processedCollections)
        {
            if (this._sets != null)
                foreach (GlyphSet set in this._sets) if (set != null) yield return set;
            if (this._collections != null)
                foreach (GlyphSetCollection c in this._collections)
                {
                    if (c == null) continue;
                    if (processedCollections.Contains(c)) { LogCircularDependency(); continue; }
                    processedCollections.Add(c);
                    foreach (GlyphSet set in c.IterateSetsRecursively(processedCollections)) yield return set;
                }
        }
    }

    public partial class GlyphProvider
    {
        public virtual bool Initialize()
        {
            this._initialized = false;
            this._glyphs.Clear();
            foreach (GlyphSetCollection collection in this._glyphSetCollections)
            {
                if (collection == null) continue;
                foreach (GlyphSet set in collection.IterateSetsRecursively())
                {
                    if (set == null || set._baseKeys == null) continue;
                    foreach (string baseKey in set._baseKeys)
                    {
                        if (string.IsNullOrEmpty(baseKey)) continue;
                        int count = set.glyphCount;
                        for (int i = 0; i < count; i++)
                        {
                            GlyphSet.EntryBase entry = set.GetEntry(i);
                            if (entry == null || string.IsNullOrEmpty(entry._key)) continue;
                            object value = entry.GetValue();
                            if (value == null) continue;
                            string key = baseKey + "/" + entry._key;
                            if (this._glyphs.ContainsKey(key)) Debug.LogError("Rewired: Duplicate glyph key found: " + key);
                            else this._glyphs.Add(key, value);
                        }
                    }
                }
            }
            this._initialized = true;
            return true;
        }
    }

    public partial class ControllerElementGlyphSelectorOptions
    {
        public ControllerElementGlyphSelectorOptions() : base()
        {
            this._controllerTypeOrder = new ControllerType[] { ControllerType.Joystick, ControllerType.Custom, ControllerType.Mouse, ControllerType.Keyboard };
        }
    }

    public static partial class GlyphTools
    {
        public static bool TryGetActionElementMaps(int playerId, int actionId, AxisRange actionRange, ControllerElementGlyphSelectorOptions options, List<ActionElementMap> workingActionElementMaps, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
        {
            aemResult1 = null;
            aemResult2 = null;
            if (!ReInput.isReady || options == null) return false;
            InputAction action = ReInput.mapping.GetAction(actionId);
            Player player = ReInput.players.GetPlayer(playerId);
            if (action == null || player == null) return false;
            List<ActionElementMap> work = workingActionElementMaps;
            Controller last = player.controllers.GetLastActiveController();
            work.Clear();
            if (options._useLastActiveController && last != null)
            {
                // keyboard and mouse count as one device
                Controller primary = last, secondary = null;
                if (last.type == ControllerType.Keyboard || last.type == ControllerType.Mouse)
                {
                    if (IsMousePrioritizedOverKeyboard(options))
                    {
                        if (ReInput.controllers.Mouse.enabled && player.controllers.hasMouse) { primary = ReInput.controllers.Mouse; secondary = ReInput.controllers.Keyboard; }
                    }
                    else if (ReInput.controllers.Keyboard.enabled && player.controllers.hasKeyboard) { primary = ReInput.controllers.Keyboard; secondary = ReInput.controllers.Mouse; }
                }
                if (GetElementMapsWithAction(player, primary.type, primary.id, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
                if (secondary != null && GetElementMapsWithAction(player, secondary.type, secondary.id, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
                if (GetElementMapsWithAction(player, primary.type, actionId, true, work) > 0
                    && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
            }
            ControllerType type;
            int start;
            for (int i = 0; options.TryGetControllerTypeOrder(i, out type); i++)
            {
                start = work.Count;
                player.controllers.maps.GetElementMapsWithAction(type, actionId, true, work);
                RemoveInvalidElementMaps(player, work, start);
                if (work.Count - start > 0 && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2)) return true;
            }
            start = work.Count;
            player.controllers.maps.GetElementMapsWithAction(actionId, true, work);
            RemoveInvalidElementMaps(player, work, start);
            return work.Count - start > 0 && TryGetActionElementMaps(action, actionRange, work, out aemResult1, out aemResult2);
        }

        public static bool TryGetActionElementMaps(InputAction action, AxisRange actionRange, List<ActionElementMap> tempAems, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
        {
            aemResult1 = null;
            aemResult2 = null;
            if (tempAems.Count == 0) return false;
            if (action.type == InputActionType.Axis && actionRange == AxisRange.Full)
            {
                aemResult1 = FindFirstFullAxisBinding(tempAems);
                if (aemResult1 != null) return true;
                if (FindFirstSplitAxisBindingPair(tempAems, out aemResult1, out aemResult2)) return true;
            }
            aemResult1 = FindFirstBinding(tempAems, actionRange);
            return aemResult1 != null;
        }

        public static ActionElementMap FindFirstBinding(List<ActionElementMap> actionElementMaps, AxisRange actionRange)
        {
            foreach (ActionElementMap aem in actionElementMaps)
            {
                if (actionRange == AxisRange.Full) { if (aem.axisRange == AxisRange.Full) return aem; continue; }
                if (aem.axisType == AxisType.Normal) continue;
                if (aem.axisContribution == (actionRange == AxisRange.Positive ? Pole.Positive : Pole.Negative)) return aem;
            }
            if (actionRange == AxisRange.Full)
                foreach (ActionElementMap aem in actionElementMaps)
                    if (aem.axisType != AxisType.Normal && aem.axisContribution == Pole.Positive) return aem;
            return null;
        }

        public static bool FindFirstSplitAxisBindingPair(List<ActionElementMap> actionElementMaps, out ActionElementMap negativeAem, out ActionElementMap positiveAem)
        {
            negativeAem = null;
            positiveAem = null;
            foreach (ActionElementMap aem in actionElementMaps)
            {
                bool usable = aem.elementType == ControllerElementType.Button || (aem.elementType == ControllerElementType.Axis && aem.axisType == AxisType.Split);
                if (!usable) continue;
                if (aem.axisContribution == Pole.Positive) { if (positiveAem == null) positiveAem = aem; }
                else if (negativeAem == null) negativeAem = aem;
            }
            return negativeAem != null || positiveAem != null;
        }

        public static bool IsMousePrioritizedOverKeyboard(ControllerElementGlyphSelectorOptions options)
        {
            if (options == null) return false;
            ControllerType type;
            for (int i = 0; options.TryGetControllerTypeOrder(i, out type); i++)
            {
                if (type == ControllerType.Mouse) return true;
                if (type == ControllerType.Keyboard) return false;
            }
            return false;
        }

        public static int RemoveInvalidElementMaps(Player player, List<ActionElementMap> results, int startIndex)
        {
            int before = results.Count;
            for (int i = before - 1; i >= startIndex; i--)
            {
                Controller c = results[i].controllerMap.controller;
                if (!player.controllers.ContainsController(c) || !c.enabled) results.RemoveAt(i);
            }
            return before - results.Count;
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    // The original builds TMP sprite assets by reflection for the <rewiredElement ...> tags. Its only use in the game is the "back" hint
    // of the menus, so this port writes the element's name ("ESC") instead of its sprite.
    public partial class UnityUITextMeshProGlyphHelper
    {
        private static readonly Regex TagRx = new Regex("<rewired(Element|Action|Player)\\s+([^>]*)>", RegexOptions.IgnoreCase);
        private static readonly Regex AttrRx = new Regex("(\\w+)\\s*=\\s*(\"[^\"]*\"|[^\\s\"]+)");
        [NonSerialized] private static ControllerElementGlyphSelectorOptions webDefaults;

        public UnityUITextMeshProGlyphHelper() : base()
        {
            this._spriteOptions = new UnityUITextMeshProGlyphHelper.TMProSpriteOptions { _scale = 1.5f, _offsetSizeMultiplier = new Vector2(0f, 0.75f), _xAdvanceWidthMultiplier = 1f };
            this._overrideSpriteMaterialProperties = true;
            this._spriteMaterialProperties = new UnityUITextMeshProGlyphHelper.SpriteMaterialProperties { _color = Color.white };
            this._tempAems = new List<ActionElementMap>();
            this._assignedAssets = new List<UnityUITextMeshProGlyphHelper.Asset>();
        }

        public virtual void OnEnable() { this.Initialize(); }

        public bool Initialize()
        {
            if (this._initialized) return true;
            this._tmProText = this.GetComponent<TextMeshProUGUI>();
            this._initialized = true;
            this._rebuildRequired = true;
            return true;
        }

        public virtual void OnDestroy() { }

        public virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
        {
            if (this._options != null && this._options.options != null) return this._options.options;
            if (webDefaults == null) webDefaults = new ControllerElementGlyphSelectorOptions();
            return webDefaults;
        }

        public void MainUpdate()
        {
            if (this._tmProText == null) return;
            // bindings and the active device change rarely: look them up a few times a second
            if (!this._rebuildRequired && this._text == this._textPrev && Time.frameCount % 15 != 0) return;
            this._textPrev = this._text;
            this._rebuildRequired = false;
            string result = TagRx.Replace(this._text ?? "", new MatchEvaluator(this.ReplaceTag));
            if (this._tmProText.text != result) this._tmProText.text = result;
        }

        // Rewired_Core.dll is an empty shell here (ReInput is never ready): use the fixed keys of WebPort/WebInput.cs
        private static string WebKey(string action)
        {
            switch (action)
            {
                case "UIAbort": case "UICancel": return "ESC";
                case "UISubmit": case "Interact": return "E";
                case "Jump": return "SPACE";
                case "Slide": return "CTRL";
                case "Aim": return "RMB";
                case "QuickReset": return "R";
                case "MapOverlay": return "TAB";
                default: return "";
            }
        }

        private string ReplaceTag(Match m)
        {
            if (!ReInput.isReady)
            {
                foreach (Match a in AttrRx.Matches(m.Groups[2].Value))
                    if (a.Groups[1].Value.ToLowerInvariant() == "actionname") return WebKey(a.Groups[2].Value.Trim('"'));
                return "";
            }
            int playerId = 0, actionId = -1;
            AxisRange range = AxisRange.Full;
            foreach (Match a in AttrRx.Matches(m.Groups[2].Value))
            {
                string v = a.Groups[2].Value.Trim('"');
                switch (a.Groups[1].Value.ToLowerInvariant())
                {
                    case "playerid": int.TryParse(v, out playerId); break;
                    case "playername": { Player p = ReInput.players.GetPlayer(v); if (p != null) playerId = p.id; break; }
                    case "actionid": int.TryParse(v, out actionId); break;
                    case "actionname": actionId = ReInput.mapping.GetActionId(v); break;
                    case "actionrange": Enum.TryParse<AxisRange>(v, true, out range); break;
                }
            }
            string kind = m.Groups[1].Value.ToLowerInvariant();
            if (kind == "player") { Player p = ReInput.players.GetPlayer(playerId); return p == null ? "" : p.descriptiveName; }
            InputAction action = actionId < 0 ? null : ReInput.mapping.GetAction(actionId);
            if (action == null) return "";
            if (kind == "action") return action.GetDisplayName(range);
            ActionElementMap first, second;
            if (!GlyphTools.TryGetActionElementMaps(playerId, actionId, range, this.GetOptionsOrDefault(), this._tempAems, out first, out second)) return "";
            string s = first != null ? first.elementIdentifierName : "";
            if (second != null) s = s == "" ? second.elementIdentifierName : s + " " + second.elementIdentifierName;
            return s;
        }
    }
}

public partial class ControllerGlyphs
{
    public void Init()
    {
        foreach (InputGlyph g in this.xboxGlyphs) this.xboxGlyphsDict[g.keycode] = g.glyph;
        foreach (InputGlyph g in this.playstationGlyphs) this.playstationGlyphsDict[g.keycode] = g.glyph;
        foreach (InputGlyph g in this.pcGlyphs) this.pcGlyphsDict[g.keycode] = g.glyph;
    }
}

public partial class ControllerManager
{
    public bool GetGlyph(KeyCode keycode, out Texture glyph)
    {
        glyph = this.controllerGlyphs.GetGlyph(EControllerType.Xbox, keycode);
        if (glyph == null && !this.controllerGlyphs.pcGlyphsDict.TryGetValue(keycode, out glyph)) glyph = null;
        return glyph != null;
    }
}

public partial class GlyphContainer
{
    public void Set(KeyCode keycode)
    {
        Texture texture;
        bool has = ControllerManager.Instance.GetGlyph(keycode, out texture);
        this.manualParent.SetActive(!has);
        this.glyph.gameObject.SetActive(has);
        if (has) this.glyph.texture = texture;
        else this.manualText.text = KeyDisplay.GetKeyName(keycode);
        if (this.textSizer == null) return;
        this.textSizer.Refresh();
        this.textSizer.Recalculate();
        UiUtility.RebuildUi(this.transform);
    }
}

public partial class MyGlyphDisplay
{
    public void RefreshGlyphSize()
    {
        if (this.elementMap == null) return;
        Sprite sprite = this.elementMap.elementIdentifierGlyph as Sprite;
        this.t_text.enabled = sprite == null;
        this.i_glyph.enabled = sprite != null;
        if (sprite == null) { this.t_text.text = this.elementMap.elementIdentifierName; return; }
        this.i_glyph.sprite = sprite;
        Vector2 size = this.i_glyph.rectTransform.sizeDelta;
        Vector2 result = size;
        if (this.autoHeight && size.y > 60f) result = new Vector2(60f / size.y * size.x, 60f);
        if (this.autoWidth && size.x > 245f) result = new Vector2(245f, 245f / size.x * size.y);
        this.i_glyph.rectTransform.sizeDelta = result;
    }
}
