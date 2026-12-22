using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;

// Hand-ported: members that compiled but threw "raw native address" when reached (work/report/unresolved-native.txt).
public partial class DataManager
{
}

public partial class PPController
{
}

public partial class SlowmoPP
{

    private void FromCurrent()
    {
        this.fromColor = this.cg.colorFilter.value;
        this.fromExposure = this.cg.postExposure.value;
        this.fromSaturation = this.cg.saturation.value;
        this.fromLens = this.lens.intensity.value;
        this.timer = 0f;
    }
}

public partial class DeathPP
{
}

public partial class QuickQuestsWindow
{
}

public partial class ShopItemData
{
}

public partial class CharacterDisplay
{
}

public partial class TransitionUI
{
}

public partial class EnumSetting
{
}

public partial class SliderSetting
{
}

public partial class SteamLeaderboardsManagerNew
{
}

public partial class PlayerInput
{
}

public partial class GameManager
{
}

public partial class GameTimer
{
}

public partial class ResetRunUi
{
}

public partial class GoldFilterUI
{
}

public partial class StatsUi
{
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public partial class MenuMeta
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
    public partial class MyAchievement
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
    public static partial class MyStats
    {
    }

    public static partial class TrackStats
    {
    }
}

namespace Assets.Scripts.Utility
{
    public static partial class MyColorUtility
    {
    }
}

namespace Assets.Scripts.Actors.Player
{
    public partial class MyPlayer
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    public partial class InventoryUtility
    {
        private static ItemBase PlayerItem(EItem item)
        {
            MyPlayer p = MyPlayer.Instance;
            return p == null || p.inventory == null ? null : p.inventory.itemInventory.GetItem(item);
        }
    }

    public partial class Rarity
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
    public partial class EncounterUtility
    {

        private static List<EStat> Stats(params int[] ids) => ids.Select(i => (EStat)i).ToList();

        private static List<EStat> Pick(List<EStat> from, int amount)
        {
            var left = new List<EStat>(from);
            var res = new List<EStat>();
            for (int i = 0; i < amount; i++)
            {
                int k = MyRandom.random.Next(0, left.Count);
                res.Add(left[k]);
                left.RemoveAt(k);
            }
            return res;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
    public partial class StatInventory
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponBase
    {
    }
}

namespace Assets.Scripts.UI.InGame.Levelup
{
    public partial class EncounterWindows
    {
    }
}

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes
{
    public partial class CFOtherSettings
    {
    }

    public partial class CFVisualsSettings
    {
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
    public partial class CFVideoSettings
    {
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes
{
    public partial class CFAudioSettings
    {
    }
}
