using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;

// Hand-ported menu windows (recovered bodies; Navigation sides and lost floats read from the machine code).
// Coroutines are written as real iterators, so the recovered state machine classes are no longer used.

public partial class MainMenu
{
}

public partial class ItemPurchasedUI
{
    private void ShowPanel(Texture icon, string title)
    {
        this.content.SetActive(true);
        this.sfx.Play();
        this.ps.Play();
        this.background.CrossFadeAlpha(0f, 0f, true);
        this.background.CrossFadeAlpha(this.desiredAlpha, this.fadeInTime, false);
        this.itemDisplay.texture = icon;
        this.itemNameText.text = title ?? "";
        this.itemNameText.transform.localScale = Vector3.zero;
    }
    private void StartAnimation(string extra)
    {
        this.extraText.text = extra + " <size=130%><sprite name=\"Check\" color=#04ff00>";
        this.yRotation = 720f;
        this.animatorTime = 0f;
    }
}

public partial class AchievementPopup
{
}

public partial class QuestsCompletedUi
{
}

public partial class LanguageStartup
{
}

public partial class ConfigWarning
{
}

public partial class StatsUi
{
    // which format each stat uses, from Stat 4 (Armor) on: 0 "50%", 1 "5", 2 "1.5x", 3 doubled "2.0x", 4 "1.50x", 5 capped at 10
    private static readonly byte[] StatFormat = { 0, 0, 1, 1, 1, 2, 2, 2, 2, 1, 1, 0, 1, 0, 0, 3, 1, 1, 1, 2, 2, 4, 1, 0, 1, 1, 0, 2, 5, 1, 1, 1, 1, 1, 0, 2, 2, 2 };
}

public partial class StatEntry
{
}

public partial class MapMenu
{
}

public partial class MapEntry
{
}

public partial class SelectionGroupToggleSingleButtonTier
{
}

public partial class LanguageWindow
{
}

public partial class LocalizationPrewarmer
{
}

public partial class QuestsWindowNew
{
}

public partial class QuickQuestsWindow
{
}

public partial class SelectionArrow
{
}

public partial class TextSizer
{
}

public partial class AlertUi
{
}

public partial class AnimateUi
{
}

public partial class ScaleOnAwake
{
}

public partial class ScaleSquareToMaxScreenSize
{
}

public partial class AutoScrollRect
{
}

public partial class TabGridNavigation
{
}

public partial class TabVerticalNavigation
{
}

public partial class ChallengesUi
{
    private static string Localized(string key, Dictionary<string, string> args) =>
        LocalizationUtility.GetLocalizedStringReference("ChallengesUi", key).GetLocalizedString(new object[] { args });
}

public partial class CharacterDisplay
{
}

public partial class HatSelectionPopupWindow
{
}

public partial class LogsUi
{
}

public partial class MusicSelectionUi
{
}

public partial class RequirementsContainer
{
}

public partial class ShopContainer
{
}

public partial class ShopItemData
{
}

public partial class ItemData
{
}

public partial class DataManager
{
}

public partial class UnlocksUi
{
}

public partial class UnlocksExtraInformation
{
}

public partial class HoverAnimations
{
}

public partial class MyInputManager
{
}

public partial class AlwaysManager
{
    public sealed partial class __c
    {
    }
}

// Key binding page. Rewired_Core.dll in this project is an empty shell (every method returns default), so keys cannot be rebound:
// the page shows the fixed browser bindings of WebPort/WebInput.cs and clicking a binding does nothing.
public partial class InputSettingNew
{
    private string[] WebKeys()
    {
        switch (this._settingName)
        {
            case "keyboard_move_forward": return new[] { "W" };
            case "keyboard_move_backward": return new[] { "S" };
            case "keyboard_move_left": return new[] { "A" };
            case "keyboard_move_right": return new[] { "D" };
            case "keyboard_jump": return new[] { "SPACE" };
            case "keyboard_interact": return new[] { "E" };
            case "keyboard_slide": return new[] { "L CTRL", "L SHIFT" };
            case "keyboard_aim": return new[] { "RMB" };
            case "keyboard_quick_reset": return new[] { "R" };
            case "map_overlay": return new[] { "TAB" };
            default: return new string[0];
        }
    }

    public partial class Hostage
    {
    }
    public partial struct InputKey
    {
    }
}

public partial class KeyListener
{
}

public partial class UnlockContainer
{
}

public partial class UnlocksFooter
{
}
