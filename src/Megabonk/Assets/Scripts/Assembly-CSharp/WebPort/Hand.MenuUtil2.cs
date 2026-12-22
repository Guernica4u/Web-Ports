using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;

// Hand-ported namespaced helpers used by the menus (recovered bodies + disassembly).
namespace Assets.Scripts.UI
{
    public static partial class UiUtility
    {
    }
}

namespace Assets.Scripts.UI.DynamicWindows
{
    public partial class DWindowBase
    {
    }
}

namespace Assets.Scripts.UI.Menu.Windows
{
    public partial class TabsExplicitNavigation
    {
    }
}

namespace Assets.Scripts.UI.Mouse
{
    public partial class ToolTipsText
    {
        private void CloseActive()
        {
            if (this.currentlyActiveLinkedElement == -1) return;
            TMP_LinkInfo[] links = this.tmpTextBox.textInfo.linkInfo;
            if (A_CloseTooltip != null && this.currentlyActiveLinkedElement < links.Length) A_CloseTooltip(links[this.currentlyActiveLinkedElement].GetLinkID());
            this.currentlyActiveLinkedElement = -1;
        }
    }
}

namespace Assets.Scripts.UI.Debug
{
    public partial class DebugConsole
    {
    }
    public partial class CommandImplementation { }
}

namespace Assets.Scripts.Audio.Music
{
    public partial class MusicTrack
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public static partial class LogUtility
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public static partial class AchievementTracker
    {
        private static bool Roll(string achievement) => MyAchievements.GetAchievementTargetValue(achievement) / 100f >= UnityEngine.Random.Range(0f, 1f);
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class TrackStats
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public static partial class StatUtility
    {
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{
    public static partial class MyAchievements
    {
    }
}

namespace Assets.Scripts.Menu.Shop.Rank
{
    public static partial class Ranks
    {
    }
}
