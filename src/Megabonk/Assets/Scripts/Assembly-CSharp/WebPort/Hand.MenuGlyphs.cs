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
        public abstract partial class EntryBase { }
    }

    public partial class SpriteGlyphSet
    {
        // EntryBase<TValue>.GetValue cannot be hand-ported (its id collides with the abstract EntryBase.GetValue), so the only user overrides it
        public partial class Entry { public override object GetValue() => this._value; }
    }

    public partial class GlyphSetCollection
    {
    }

    public partial class GlyphProvider
    {
    }

    public partial class ControllerElementGlyphSelectorOptions
    {
    }

    public static partial class GlyphTools
    {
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
}

public partial class ControllerManager
{
}

public partial class GlyphContainer
{
}

public partial class MyGlyphDisplay
{
}
