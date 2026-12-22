using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.UI;

// Second batch of hand-ported Rewired glyph / TMP helper members (recovered from the
// decompiler output; helper prefix Rg2_).
// Property accessors are not hand-portable by this pipeline (only methods and
// constructors are matched), so get_/set_ members stay stubbed.

namespace Rewired.Glyphs
{
    public abstract partial class ControllerElementGlyphBase
    {
        // Instantiates the prefab until the entry list holds `count` glyph/text objects.
        public virtual bool CreateObjectsAsNeeded(Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries, int count)
        {
            if (count <= 0) return false;
            GameObject prefab = this.GetGlyphOrTextPrefabOrDefault();
            if (prefab == null) { Debug.LogError("Rewired: Default prefab is null."); return false; }
            if (entries == null) return false;
            int current = entries.Count;
            if (current >= count) return true;
            Transform transform = parent;
            int num = current;
            do
            {
                GameObject go = UnityEngine.Object.Instantiate<GameObject>(prefab);
                if (go == null) break;
                go.name = "Object";
                go.hideFlags = HideFlags.DontSave;
                Transform goTransform = go.transform;
                if (goTransform == null) break;
                goTransform.SetParent(transform, false);
                GlyphOrTextBase glyphOrText = go.GetComponent<GlyphOrTextBase>();
                if (glyphOrText == null)
                {
                    Debug.LogError(string.Concat("Rewired: Prefab does not contain a ", typeof(GlyphOrTextBase).ToString(), " component."));
                    UnityEngine.Object.Destroy(go);
                }
                else
                {
                    ControllerElementGlyphBase.GlyphOrTextObject entry = new ControllerElementGlyphBase.GlyphOrTextObject(glyphOrText);
                    entries.Add(entry);
                    if (entries != this._entries)
                    {
                        if (this._entries == null) throw new NullReferenceException();
                        this._entries.Add(entry);
                    }
                }
                if (!(num + 1 < count)) return true;
                transform = parent;
                num++;
            }
            while (true);
            throw new NullReferenceException();
        }

        // Shows the entries' root object only when at least one entry is visible.
        public virtual void EvaluateObjectVisibility(Transform transform, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
        {
            if (transform == this.transform) return;
            if (entries == null) throw new NullReferenceException();
            bool anyVisible = false;
            for (int i = 0; i < entries.Count; i++)
            {
                ControllerElementGlyphBase.GlyphOrTextObject entry = entries[i];
                if (entry == null) throw new NullReferenceException();
                if (entry.isVisible) anyVisible = true;
            }
            if (transform.gameObject.activeSelf == anyVisible) return;
            transform.gameObject.SetActive(anyVisible);
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public abstract partial class UnityUIPlayerControllerElementGlyphBase
    {
        // The configured options, else the global defaults (with a warning when a SO is
        // present but has no options). ControllerElementGlyphSelectorOptions.defaultOptions
        // itself is an accessor and stays stubbed.
        public virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
        {
            if (this._options == null) return ControllerElementGlyphSelectorOptions.defaultOptions;
            if (this._options.options == null)
            {
                Debug.LogError(string.Concat("Rewired: Options missing on ", typeof(ControllerElementGlyphSelectorOptions).Name, ". Global default options will be used instead."));
                return ControllerElementGlyphSelectorOptions.defaultOptions;
            }
            return this._options.options;
        }
    }

    public abstract partial class UnityUIControllerElementGlyphBase
    {
        // Builds the legacy uGUI glyph/text prefab: an Image child for the glyph and a
        // Text child for the fallback text, parented under a VerticalLayoutGroup root.
        public static GameObject CreateDefaultGlyphOrTextPrefab()
        {
            if (UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider != null)
                return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider.Invoke();
            GameObject root = new GameObject("Glyph or text prefab");
            root.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(root);
            UnityUIGlyphOrText glyphOrText = root.AddComponent<UnityUIGlyphOrText>();
            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            if (layout != null)
            {
                layout.childControlHeight = true;
                layout.childControlWidth = true;
                layout.childForceExpandHeight = true;
                layout.childForceExpandWidth = true;
            }
            GameObject glyphGo = new GameObject("Glyph");
            glyphGo.hideFlags = HideFlags.HideAndDontSave;
            glyphGo.transform.SetParent(root.transform, false);
            Image image = glyphGo.AddComponent<Image>();
            if (image != null)
            {
                image.preserveAspect = true;
                if (glyphOrText != null) glyphOrText._glyphComponent = image;
            }
            GameObject textGo = new GameObject("Text");
            textGo.hideFlags = HideFlags.HideAndDontSave;
            textGo.transform.SetParent(root.transform, false);
            Text text = textGo.AddComponent<Text>();
            if (text != null)
            {
                text.alignment = TextAnchor.MiddleCenter;
                text.fontSize = 32;
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = 10;
                text.resizeTextMaxSize = 32;
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.raycastTarget = false;
                if (glyphOrText != null) glyphOrText._textComponent = text;
            }
            return root;
        }
    }

    public partial class UnityUIDefaultGlyphOrTextTMProPrefabProvider
    {
        // Same prefab shape as the uGUI one, with a TextMeshProUGUI text child.
        public static GameObject CreateDefaultGlyphOrTextPrefab()
        {
            GameObject root = new GameObject("Glyph or text prefab");
            root.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(root);
            UnityUIGlyphOrTextTMPro glyphOrText = root.AddComponent<UnityUIGlyphOrTextTMPro>();
            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            if (layout != null)
            {
                layout.childControlHeight = true;
                layout.childControlWidth = true;
                layout.childForceExpandHeight = true;
                layout.childForceExpandWidth = true;
            }
            GameObject glyphGo = new GameObject("Glyph");
            glyphGo.hideFlags = HideFlags.HideAndDontSave;
            glyphGo.transform.SetParent(root.transform, false);
            Image image = glyphGo.AddComponent<Image>();
            if (image != null)
            {
                image.preserveAspect = true;
                if (glyphOrText != null) glyphOrText._glyphComponent = image;
            }
            GameObject textGo = new GameObject("Text");
            textGo.hideFlags = HideFlags.HideAndDontSave;
            textGo.transform.SetParent(root.transform, false);
            TextMeshProUGUI text = textGo.AddComponent<TextMeshProUGUI>();
            if (text != null)
            {
                text.alignment = TextAlignmentOptions.Center;
                text.fontSize = 32f;
                text.enableAutoSizing = true;
                text.fontSizeMin = 10f;
                text.fontSizeMax = 32f;
                text.raycastTarget = false;
                if (glyphOrText != null) glyphOrText._textComponent = text;
            }
            return root;
        }
    }

    public partial class UnityUITextMeshProGlyphHelper
    {
        // Tag handlers, backing the stubbed tagHandlers accessor: the getter only builds this
        // dictionary once ("rewiredelement"/"rewiredaction"/"rewiredplayer").
        private Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> Rg2_TagHandlers()
        {
            if (this.__tagHandlers == null)
            {
                Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> handlers = new Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler>();
                handlers.Add("rewiredelement", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_ControllerElement));
                handlers.Add("rewiredaction", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Action));
                handlers.Add("rewiredplayer", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Player));
                this.__tagHandlers = handlers;
            }
            return this.__tagHandlers;
        }

        // Parses the whole text into newText: every tag is consumed by ProcessNextTag, the
        // current tag list and the used-asset list are recycled first.
        public bool ParseText(string text, out string newText)
        {
            string remaining = text;
            newText = null;
            if (this._currentTags != null)
            {
                int count = this._currentTags.Count;
                for (int i = 0; i < count; i++)
                {
                    UnityUITextMeshProGlyphHelper.Tag tag = this._currentTags[i];
                    if (tag != null && tag._pool != null) tag._pool.Return(tag);
                }
                this._currentTags.Clear();
            }
            this._currentlyUsedAssets.Clear();
            bool result = false;
            while (this.ProcessNextTag(ref remaining, this._processTagSb))
            {
                newText = remaining;
                result = true;
            }
            this.RemoveUnusedAssets();
            if (this._rebuildRequired) this._rebuildRequired = false;
            return result;
        }

        // Scans text[startIndex, startIndex+count) for key=value pairs: key characters are
        // lowercased letters/digits/underscore, values are either quoted or bare digits.
        public static void ParseAttributes(string text, int startIndex, int count, StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (startIndex < 0) return;
            if (startIndex >= text.Length) return;
            results.Clear();
            sbKey.Length = 0;
            sbValue.Length = 0;
            bool quoted = true;
            int state = 0;
            int index = startIndex;
            try
            {
                while (index < count + startIndex)
                {
                    char c = text[index];
                    if (state == 0)
                    {
                        if (!UnityUITextMeshProGlyphHelper.IsValidKeyChar(c)) index++;
                        else { sbKey.Length = 0; state = 1; }
                    }
                    else if (state == 1)
                    {
                        if (c == '=')
                        {
                            if (sbKey.Length == 0) throw new Exception("Key was blank.");
                            state = 2;
                            index++;
                        }
                        else if (UnityUITextMeshProGlyphHelper.IsValidKeyChar(c))
                        {
                            sbKey.Append(char.ToLowerInvariant(c));
                            index++;
                        }
                        else
                        {
                            if (!char.IsWhiteSpace(c)) throw new Exception("Error parsing key.");
                            index++;
                        }
                    }
                    else if (state == 2)
                    {
                        if (c == '"')
                        {
                            sbValue.Length = 0;
                            quoted = true;
                            state = 3;
                            index++;
                        }
                        else if (char.IsDigit(c))
                        {
                            sbValue.Length = 0;
                            quoted = false;
                            state = 3;
                        }
                        else
                        {
                            quoted = false;
                            index++;
                        }
                    }
                    else if (quoted)
                    {
                        if (c == '"')
                        {
                            UnityUITextMeshProGlyphHelper.Rg2_AddAttribute(sbKey, sbValue, results);
                            state = 0;
                        }
                        else sbValue.Append(c);
                        index++;
                    }
                    else if (index == count - 1 + startIndex)
                    {
                        sbValue.Append(c);
                        UnityUITextMeshProGlyphHelper.Rg2_AddAttribute(sbKey, sbValue, results);
                        state = 0;
                        index++;
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        UnityUITextMeshProGlyphHelper.Rg2_AddAttribute(sbKey, sbValue, results);
                        state = 0;
                        index++;
                    }
                    else
                    {
                        sbValue.Append(c);
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        // Common tail of a parsed attribute: the value must not be blank.
        private static void Rg2_AddAttribute(StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
        {
            if (sbValue.Length == 0) throw new Exception("Value was blank.");
            results.Add(sbKey.ToString(), sbValue.ToString());
        }

        // Consumes the first tag in text: finds "<name attrs>", runs the matching tag handler
        // and rewrites text with the handler's replacement.
        public bool ProcessNextTag(ref string text, StringBuilder sb)
        {
            UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler handler = null;
            string replacement = null;
            int tagStart = -1;
            int state = 0;
            int index = 0;
            while (true)
            {
                if (index >= text.Length) return false;
                try
                {
                    char c = text[index];
                    if (state == 0)
                    {
                        if (c != '<') index++;
                        else { sb.Length = 0; tagStart = index; state = 1; index++; }
                    }
                    else if (state == 1)
                    {
                        if (UnityUITextMeshProGlyphHelper.IsValidTagNameChar(c))
                        {
                            sb.Append(char.ToLowerInvariant(c));
                            index++;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            if (sb.Length > 0)
                            {
                                if (this.Rg2_TagHandlers().TryGetValue(sb.ToString(), out handler))
                                {
                                    sb.Length = 0;
                                    state = 2;
                                    index++;
                                }
                                else state = 0;
                            }
                            else index++;
                        }
                        else state = 0;
                    }
                    else if (state == 2) break;
                    else index++;
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
            int end = text.IndexOf('>', index);
            if (end < 0) throw new Exception("Malformed tag.");
            if (handler == null) throw new NullReferenceException();
            if (!handler(text, index, end - index, out replacement)) throw new Exception("Error parsing attributes.");
            sb.Length = 0;
            if (tagStart > 0) sb.Append(text, 0, tagStart);
            sb.Append(replacement);
            if (end + 1 < text.Length) sb.Append(text, end + 1, text.Length - (end + 1));
            text = sb.ToString();
            return true;
        }

        public bool ProcessTag_ControllerElement(string text, int startIndex, int count, out string replacement)
        {
            UnityUITextMeshProGlyphHelper.ControllerElementTag tag = null;
            if (!UnityUITextMeshProGlyphHelper.ControllerElementTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.controllerElementTagPool, out tag))
            {
                replacement = null;
                return false;
            }
            this._currentTags.Add(tag);
            tag.glyphsOrText.Clear();
            if (this.TryGetControllerElementGlyphsOrText(tag, tag.glyphsOrText))
                return this.TryCreateTMProString(tag.glyphsOrText, out replacement);
            replacement = null;
            return true;
        }

        public bool ProcessTag_Action(string text, int startIndex, int count, out string replacement)
        {
            UnityUITextMeshProGlyphHelper.ActionTag tag = null;
            if (!UnityUITextMeshProGlyphHelper.ActionTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.actionTagPool, out tag))
            {
                replacement = null;
                return false;
            }
            this._currentTags.Add(tag);
            if (tag != null)
            {
                InputAction action = ReInput.mapping.GetAction(tag.actionId);
                if (action != null)
                {
                    replacement = action.GetDisplayName(tag.actionRange);
                    tag._displayName = replacement;
                    return true;
                }
            }
            replacement = null;
            return true;
        }

        public bool ProcessTag_Player(string text, int startIndex, int count, out string replacement)
        {
            UnityUITextMeshProGlyphHelper.PlayerTag tag = null;
            if (!UnityUITextMeshProGlyphHelper.PlayerTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.playerTagPool, out tag))
            {
                replacement = null;
                return false;
            }
            this._currentTags.Add(tag);
            if (tag != null)
            {
                Player player = ReInput.players.GetPlayer(tag.playerId);
                if (player != null)
                {
                    replacement = player.descriptiveName;
                    tag._displayName = replacement;
                    return true;
                }
            }
            replacement = null;
            return true;
        }

        public sealed partial class ControllerElementTag
        {
            // Parses type/player/action/range attributes into a pooled tag; throws on
            // unknown ids, names or ranges.
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> pool, out UnityUITextMeshProGlyphHelper.ControllerElementTag result)
            {
                string value;
                result = null;
                if (string.IsNullOrEmpty(text)) return false;
                if (startIndex < 0) return false;
                if (startIndex + count >= text.Length) return false;
                UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                if (workDictionary.Count == 0) return false;
                result = pool.Get();
                Dictionary<string, string> dictionary = workDictionary;
                if (workDictionary.TryGetValue("type", out value))
                {
                    int i = 0;
                    while (true)
                    {
                        string[] names = UnityUITextMeshProGlyphHelper.s_displayTypeNames;
                        if (names == null) throw new NullReferenceException();
                        if (i >= names.Length) throw new Exception("Invalid type: " + value);
                        if (string.Equals(value, names[i], StringComparison.OrdinalIgnoreCase))
                        {
                            result.type = UnityUITextMeshProGlyphHelper.s_displayTypeValues[i];
                            break;
                        }
                        i++;
                    }
                }
                else
                {
                    result.type = UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
                }
                if (dictionary.TryGetValue("playerid", out value))
                {
                    result.playerId = int.Parse(value);
                    Player player = ReInput.players.GetPlayer(result.playerId);
                    if (player == null) throw new Exception("Invalid Player Id: " + result.playerId.ToString());
                }
                else if (dictionary.TryGetValue("playername", out value))
                {
                    Player player = ReInput.players.GetPlayer(value);
                    if (player == null) throw new Exception("Invalid Player name: " + value);
                    result.playerId = player.id;
                }
                if (dictionary.TryGetValue("actionid", out value))
                {
                    result.actionId = int.Parse(value);
                    InputAction action = ReInput.mapping.GetAction(result.actionId);
                    if (action == null) throw new Exception("Invalid Action Id: " + result.actionId.ToString());
                }
                else if (dictionary.TryGetValue("actionname", out value))
                {
                    InputAction action = ReInput.mapping.GetAction(value);
                    if (action == null) throw new Exception("Invalid Action name: " + value);
                    result.actionId = action.id;
                }
                if (dictionary.TryGetValue("actionrange", out value))
                {
                    int i = 0;
                    while (true)
                    {
                        string[] names = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                        if (names == null) throw new NullReferenceException();
                        if (i >= names.Length) throw new Exception("Invalid Action Range: " + value);
                        if (string.Equals(value, names[i], StringComparison.OrdinalIgnoreCase))
                        {
                            result.actionRange = UnityUITextMeshProGlyphHelper.s_axisRangeValues[i];
                            break;
                        }
                        i++;
                    }
                }
                else
                {
                    result.actionRange = AxisRange.Full;
                }
                return true;
            }
        }

        public sealed partial class ActionTag
        {
            // id/actionid take precedence over name/actionname; range/actionrange are optional.
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> pool, out UnityUITextMeshProGlyphHelper.ActionTag result)
            {
                string value;
                result = null;
                if (string.IsNullOrEmpty(text)) return false;
                if (startIndex < 0) return false;
                if (startIndex + count >= text.Length) return false;
                UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                if (workDictionary.Count == 0) return false;
                result = pool.Get();
                Dictionary<string, string> dictionary = workDictionary;
                if (dictionary.TryGetValue("id", out value) || dictionary.TryGetValue("actionid", out value))
                {
                    result.actionId = int.Parse(value);
                    InputAction action = ReInput.mapping.GetAction(result.actionId);
                    if (action == null) throw new Exception("Invalid Action Id: " + result.actionId.ToString());
                }
                else
                {
                    if (!dictionary.TryGetValue("name", out value) && !dictionary.TryGetValue("actionname", out value))
                        throw new Exception("Action name/id missing.");
                    InputAction action = ReInput.mapping.GetAction(value);
                    if (action == null) throw new Exception("Invalid Action name: " + value);
                    result.actionId = action.id;
                }
                if (dictionary.TryGetValue("range", out value) || dictionary.TryGetValue("actionrange", out value))
                {
                    int i = 0;
                    while (true)
                    {
                        string[] names = UnityUITextMeshProGlyphHelper.s_axisRangeNames;
                        if (names == null) throw new NullReferenceException();
                        if (i >= names.Length) throw new Exception("Invalid Action Range: " + value);
                        if (string.Equals(value, names[i], StringComparison.OrdinalIgnoreCase))
                        {
                            result.actionRange = UnityUITextMeshProGlyphHelper.s_axisRangeValues[i];
                            break;
                        }
                        i++;
                    }
                }
                else
                {
                    result.actionRange = AxisRange.Full;
                }
                return true;
            }
        }

        public sealed partial class PlayerTag
        {
            // id/playerid take precedence over name/playername.
            public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> pool, out UnityUITextMeshProGlyphHelper.PlayerTag result)
            {
                string value;
                result = null;
                if (string.IsNullOrEmpty(text)) return false;
                if (startIndex < 0) return false;
                if (startIndex + count >= text.Length) return false;
                UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
                if (workDictionary.Count == 0) return false;
                result = pool.Get();
                Dictionary<string, string> dictionary = workDictionary;
                if (dictionary.TryGetValue("id", out value) || dictionary.TryGetValue("playerid", out value))
                {
                    result.playerId = int.Parse(value);
                    Player player = ReInput.players.GetPlayer(result.playerId);
                    if (player == null) throw new Exception("Invalid Player Id: " + result.playerId.ToString());
                }
                else
                {
                    if (!dictionary.TryGetValue("name", out value) && !dictionary.TryGetValue("playername", out value))
                        throw new Exception("Player name/id missing.");
                    Player player = ReInput.players.GetPlayer(value);
                    if (player == null) throw new Exception("Invalid Player name: " + value);
                    result.playerId = player.id;
                }
                return true;
            }
        }

        // Builds the TMP string of one action element map: either the element's glyphs (one
        // GlyphOrText per glyph key) or its text name.
        public static bool TryGetGlyphsOrText(ActionElementMap aem, UnityUITextMeshProGlyphHelper.DisplayType displayType, List<Sprite> glyphs, List<string> keys, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
        {
            if (aem != null && glyphs != null && results != null)
            {
                if (((int)displayType & -3) == 0)
                {
                    int glyphCount = aem.GetElementIdentifierGlyphs<Sprite>(glyphs);
                    if (glyphCount > 0)
                    {
                        aem.GetElementIdentifierFinalGlyphKeys(keys);
                        if (keys.Count != glyphs.Count) Debug.LogError("Rewired: Glyph key count does not match glyph count.");
                        else if (glyphs.Count > 0)
                        {
                            for (int i = 0; i < glyphs.Count; i++)
                                results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText { glyphKey = keys[i], sprite = glyphs[i] });
                            return true;
                        }
                    }
                }
                if ((uint)((int)displayType - 1) <= 1)
                {
                    results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText { name = aem.elementIdentifierName });
                    return true;
                }
            }
            return false;
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {
        public static partial class TMProAssetVersionHelper
        {
            // Picks the TMP sprite wrapper matching the installed TMP: the 1.1.0 object
            // (sprite glyph + sprite character) when the reflected types exist, else the
            // legacy TMP_Sprite record.
            public static UnityUITextMeshProGlyphHelper.ITMProSprite CreateSprite()
            {
                bool supported = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported();
                if (!UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked)
                    UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked = true;
                if (!supported)
                {
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0 sprite = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0();
                    // the game's older TMP had a TMP_Sprite(int) constructor; this TMP's is parameterless and the argument was only the default id/hashCode
                    sprite.spriteInfo = new TMP_Sprite();
                    return sprite;
                }
                UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0 asset = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0();
                asset._spriteGlyph = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph();
                asset._spriteCharacter = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter();
                asset._spriteCharacter._glyph.SetValue(asset._spriteCharacter._source, asset._spriteGlyph._source);
                return asset;
            }
        }

        public partial class TMProSprite_AssetV1_1_0
        {
            // TMP 1.1.0 is usable when its reflected sprite character/glyph/asset types
            // can be constructed; the answer is cached in s_isVersionSupported.
            public static bool CheckVersionSupported()
            {
                if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported.HasValue)
                    return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported.Value;
                try
                {
                    new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter();
                    new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph();
                    new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported = true;
                }
                catch (Exception)
                {
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported = false;
                }
                return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported.Value;
            }

            public partial class TMPro_SpriteCharacter
            {
                // Finds TMPro.TMP_SpriteCharacter in the TMP_SpriteAsset assembly and caches it.
                public static Type GetReflectedType()
                {
                    if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type != null)
                        return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type;
                    Assembly assembly = typeof(TMP_SpriteAsset).Assembly;
                    Type[] types = assembly.GetTypes();
                    if (types == null) return null;
                    for (int i = 0; i < types.Length; i++)
                    {
                        if (types[i].FullName == "TMPro.TMP_SpriteCharacter")
                        {
                            UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type = types[i];
                            break;
                        }
                    }
                    return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type;
                }

                // Wraps the reflected TMP sprite character and caches its glyph/unicode/name/scale/glyphIndex properties.
                public TMPro_SpriteCharacter() : base()
                {
                    Type type = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.GetReflectedType();
                    if (type == null) throw new ArgumentNullException("type");
                    this._source = Activator.CreateInstance(type);
                    if (this._source == null) throw new ArgumentNullException("source");
                    this._glyph = type.GetProperty("glyph", BindingFlags.Instance | BindingFlags.Public);
                    if (this._glyph == null) throw new ArgumentNullException("glyph");
                    this._unicode = type.GetProperty("unicode", BindingFlags.Instance | BindingFlags.Public);
                    if (this._unicode == null) throw new ArgumentNullException("unicode");
                    this._name = type.GetProperty("name", BindingFlags.Instance | BindingFlags.Public);
                    if (this._name == null) throw new ArgumentNullException("name");
                    this._scale = type.GetProperty("scale", BindingFlags.Instance | BindingFlags.Public);
                    if (this._scale == null) throw new ArgumentNullException("scale");
                    this._glyphIndex = type.GetProperty("glyphIndex", BindingFlags.Instance | BindingFlags.Public);
                    if (this._glyphIndex == null) throw new ArgumentNullException("glyphIndex");
                }
            }

            public partial class TMPro_SpriteGlyph
            {
                // Finds TMPro.TMP_SpriteGlyph in the TMP_SpriteAsset assembly and caches it.
                public static Type GetReflectedType()
                {
                    if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type != null)
                        return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type;
                    Assembly assembly = typeof(TMP_SpriteAsset).Assembly;
                    Type[] types = assembly.GetTypes();
                    if (types == null) return null;
                    for (int i = 0; i < types.Length; i++)
                    {
                        if (types[i].FullName == "TMPro.TMP_SpriteGlyph")
                        {
                            UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type = types[i];
                            break;
                        }
                    }
                    return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type;
                }

                // Wraps the reflected TMP sprite glyph, caches its sprite field and resets the glyph metrics.
                public TMPro_SpriteGlyph() : base()
                {
                    Type type = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.GetReflectedType();
                    if (type == null) throw new ArgumentNullException("type");
                    this._source = (Glyph)Activator.CreateInstance(type);
                    if (this._source == null) throw new ArgumentNullException("glyph");
                    this._sprite = type.GetField("sprite", BindingFlags.Instance | BindingFlags.Public);
                    if (this._sprite == null) throw new ArgumentNullException("sprite");
                    this._source.scale = 1f;
                    this._source.atlasIndex = 0;
                }
            }

            public partial class TMPro_SpriteAsset
            {
                // Creates the TMP sprite asset, stamps its version and reflects the character
                // and glyph tables (as IList) used by AddSprite.
                public TMPro_SpriteAsset() : base()
                {
                    this._spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                    if (this._spriteAsset == null) throw new NullReferenceException();
                    this._spriteAsset.hideFlags = HideFlags.DontSave;
                    Type type = typeof(TMP_SpriteAsset);
                    if (type == null) throw new ArgumentNullException("type");
                    PropertyInfo version = type.GetProperty("version", BindingFlags.Instance | BindingFlags.Public);
                    if (version == null) throw new ArgumentNullException("version");
                    version.SetValue(this._spriteAsset, "1.1.0");
                    this._spriteCharacterTable = type.GetProperty("spriteCharacterTable", BindingFlags.Instance | BindingFlags.Public);
                    if (this._spriteCharacterTable == null) throw new ArgumentNullException("spriteCharacterTable");
                    this._spriteCharacterTableList = (IList)this._spriteCharacterTable.GetValue(this._spriteAsset);
                    if (this._spriteCharacterTableList == null) throw new ArgumentNullException("spriteCharacterTableList");
                    this._spriteGlyphTable = type.GetProperty("spriteGlyphTable", BindingFlags.Instance | BindingFlags.Public);
                    if (this._spriteGlyphTable == null) throw new ArgumentNullException("spriteGlyphTable");
                    this._spriteGlyphTableList = (IList)this._spriteGlyphTable.GetValue(this._spriteAsset);
                    if (this._spriteGlyphTableList == null) throw new ArgumentNullException("spriteGlyphTableList");
                    this._sprites = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0>();
                }
            }
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {
        // Finds an assigned asset for the sprite's texture, reuses a pooled one, or builds
        // a fresh asset and registers it in the primary asset's fallback list.
        public UnityUITextMeshProGlyphHelper.Asset GetOrCreateAsset(Sprite sprite)
        {
            if (sprite == null) return null;
            if (sprite.texture == null) return null;
            for (int i = 0; i < this._assignedAssets.Count; i++)
            {
                UnityUITextMeshProGlyphHelper.Asset assigned = this._assignedAssets[i];
                if (assigned != null && assigned._spriteAsset != null && assigned._spriteAsset.spriteSheet == sprite.texture)
                    return assigned;
            }
            UnityUITextMeshProGlyphHelper.Asset asset = null;
            for (int i = 0; i < this._assetsPool.Count; i++)
            {
                UnityUITextMeshProGlyphHelper.Asset pooled = this._assetsPool[i];
                if (pooled == null) continue;
                this._assetsPool.RemoveAt(i);
                asset = pooled;
                break;
            }
            if (asset == null)
            {
                asset = new UnityUITextMeshProGlyphHelper.Asset(this._baseSpriteMaterial);
                if (this._overrideSpriteMaterialProperties && asset._material != null)
                {
                    int colorId = Shader.PropertyToID("_Color");
                    if (asset._material.HasProperty(colorId)) asset._material.color = this._spriteMaterialProperties._color;
                }
            }
            asset._spriteAsset.spriteSheet = sprite.texture;
            asset._material.SetTexture(ShaderUtilities.ID_MainTex, sprite.texture);
            TMP_SpriteAsset spriteAsset = this._primaryAsset._spriteAsset.GetSpriteAsset();
            if (spriteAsset.fallbackSpriteAssets == null) spriteAsset.fallbackSpriteAssets = new List<TMP_SpriteAsset>();
            spriteAsset.fallbackSpriteAssets.Add(asset._spriteAsset.GetSpriteAsset());
            this._assignedAssets.Add(asset);
            return asset;
        }

        // Returns unused assets to the pool, keeping the two that stay in the fallback list.
        public void RemoveUnusedAssets()
        {
            int count = this._assignedAssets.Count;
            if (count - 1 < 0) return;
            int kept = 0;
            for (int i = count - 1; i >= 0; i--)
            {
                UnityUITextMeshProGlyphHelper.Asset asset = this._assignedAssets[i];
                if (asset == null || this._currentlyUsedAssets.Contains(asset)) continue;
                if (kept < 2) { kept++; continue; }
                this._primaryAsset._spriteAsset.GetSpriteAsset().fallbackSpriteAssets.Remove(asset._spriteAsset.GetSpriteAsset());
                asset._spriteAsset.spriteSheet = null;
                asset._spriteAsset.Clear();
                asset._material.SetTexture(ShaderUtilities.ID_MainTex, this._stubTexture);
                this._assetsPool.Add(asset);
                this._assignedAssets.RemoveAt(i);
            }
        }

        public partial class Asset
        {
            // Reserves the next id, creates the version-appropriate sprite asset wrapper,
            // names it "<Helper> SpriteAsset <id>" and gives it a material.
            public Asset(Material baseMaterial) : base()
            {
                this.id = UnityUITextMeshProGlyphHelper.Asset.s_idCounter;
                UnityUITextMeshProGlyphHelper.Asset.s_idCounter = this.id + 1;
                if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported())
                    this._spriteAsset = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
                else
                    this._spriteAsset = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset();
                TMP_SpriteAsset spriteAsset = this._spriteAsset.GetSpriteAsset();
                spriteAsset.name = typeof(UnityUITextMeshProGlyphHelper).Name + " SpriteAsset " + this.id.ToString();
                spriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(spriteAsset.name);
                this._material = UnityUITextMeshProGlyphHelper.Asset.CreateMaterial(baseMaterial, this.id);
                spriteAsset.material = this._material;
                spriteAsset.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(this._material.name);
            }
        }

        public partial class TMProSprite_AssetV1_0_0
        {
            public partial class TMPro_SpriteAsset
            {
                // Appends the sprite info to the TMP sprite list, numbering it by list size.
                public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
                {
                    if (sprite == null) throw new ArgumentException();
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0 typed = (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0)sprite;
                    typed.spriteInfo.id = this._spriteAsset.spriteInfoList.Count;
                    this._spriteAsset.spriteInfoList.Add(typed.spriteInfo);
                    this._sprites.Add(typed);
                }
            }
        }

        public partial class TMProSprite_AssetV1_1_0
        {
            public partial class TMPro_SpriteAsset
            {
                // Numbers the glyph/character by character-table size and adds both reflected
                // objects to their TMP tables.
                public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
                {
                    if (sprite == null) throw new ArgumentException();
                    UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0 typed = (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0)sprite;
                    int count = this._spriteCharacterTableList.Count;
                    typed._spriteGlyph._source.index = (uint)count;
                    typed._spriteCharacter._glyphIndex.SetValue(typed._spriteCharacter._source, (object)(uint)count);
                    this._spriteCharacterTableList.Add(typed._spriteCharacter._source);
                    this._spriteGlyphTableList.Add(typed._spriteGlyph._source);
                    this._sprites.Add(typed);
                }
            }
        }
    }
}

namespace Rewired.Internal
{
    public static partial class ControllerTemplateFactory
    {
        // Maps a template type GUID to the matching Rewired template, else null.
        public static IControllerTemplate Create(Guid typeGuid, object payload)
        {
            if (typeGuid == GamepadTemplate.typeGuid) return new GamepadTemplate(payload);
            if (typeGuid == RacingWheelTemplate.typeGuid) return new RacingWheelTemplate(payload);
            if (typeGuid == HOTASTemplate.typeGuid) return new HOTASTemplate(payload);
            if (typeGuid == FlightYokeTemplate.typeGuid) return new FlightYokeTemplate(payload);
            if (typeGuid == FlightPedalsTemplate.typeGuid) return new FlightPedalsTemplate(payload);
            if (typeGuid == SixDofControllerTemplate.typeGuid) return new SixDofControllerTemplate(payload);
            return null;
        }
    }
}

namespace Rewired.Data
{
    public partial class UserDataStore_KeyValue
    {
        // Comparison for sorting saved controller maps by modified time; a null map sorts first.
        public static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
        {
            ControllerMap mapA = a.map;
            if (mapA == null) return b.map != null ? -1 : 0;
            if (b.map == null) return 1;
            return a.map.modifiedTime.CompareTo(b.map.modifiedTime);
        }
    }

    public partial class UserDataStore_PlayerPrefs
    {
        // Comparison for sorting saved controller maps by modified time; a null map sorts first.
        public static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
        {
            ControllerMap mapA = a.map;
            if (mapA == null) return b.map != null ? -1 : 0;
            if (b.map == null) return 1;
            return a.map.modifiedTime.CompareTo(b.map.modifiedTime);
        }
    }
}

namespace Rewired.Localization
{
    public partial class LocalizedStringProvider
    {
        // Reloads the localization dictionary from the JSON text asset.
        public virtual bool TryLoadLocalizedStringData()
        {
            this._dictionary.Clear();
            if (this._localizedStringsFile != null)
            {
                try
                {
                    this._dictionary = JsonParser.FromJson<Dictionary<string, string>>(this._localizedStringsFile.text);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
            return this._dictionary.Count > 0;
        }
    }
}
