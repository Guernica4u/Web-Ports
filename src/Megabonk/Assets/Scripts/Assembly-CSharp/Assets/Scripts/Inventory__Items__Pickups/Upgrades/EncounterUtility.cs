using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5571

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{

    public partial class EncounterUtility
    {
        public static List<EStat> upgradableStatsShrines; // static @0x0
        public static List<EStat> upgradableStatsChaosAndGamble; // static @0x8
        public static List<EStat> upgradableStatsBalanceShrine; // static @0x10
        // RVA: 0x437060 VA: 0x180437060
        public static List<EStat> GetRandomStats(int amount) => Pick(EncounterUtility.upgradableStatsShrines, amount);
        // RVA: 0x436E60 VA: 0x180436E60
        public static List<EStat> GetRandomStatsChaosAndGamble(int amount) => Pick(EncounterUtility.upgradableStatsChaosAndGamble, amount);
        // RVA: 0x436C60 VA: 0x180436C60
        public static List<EStat> GetRandomStatsBalanceShrine(int amount) => Pick(EncounterUtility.upgradableStatsBalanceShrine, amount);
        // RVA: 0x436720 VA: 0x180436720
        public static List<EncounterOffer> GetRandomStatOffers(int amount, bool forceLegendary = false, bool useShrineStats = true)
        {
            var offers = new List<EncounterOffer>();
            foreach (EStat s in useShrineStats ? GetRandomStats(amount) : GetRandomStatsChaosAndGamble(amount))
            {
                var o = new EncounterOffer();
                o.rarity = forceLegendary ? ERarity.Legendary : (ERarity)Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck));
                float v = GetRandomStatValue(s, out EStatModifyType t);
                var m = new StatModifier { stat = s, modifyType = t, modification = (float)Math.Round(v * Rarity.GetMultiplier(o.rarity), 3) };
                o.effects = new EffectStat[] { new EffectStat { effectType = EEncounterEffect.StatChange, statModifier = m } };
                offers.Add(o);
            }
            return offers;
        }
        // RVA: 0x4363F0 VA: 0x1804363F0
        public static List<EncounterOffer> GetBalanceShrineOffers(int amount)
        {
            List<EStat> stats = GetRandomStatsBalanceShrine(amount * 2);
            var offers = new List<EncounterOffer>();
            for (int i = 0; i < amount; i++)
            {
                var o = new EncounterOffer { rarity = ERarity.Rare };
                var fx = new EffectStat[2];
                for (int k = 0; k < 2; k++)
                    fx[k] = new EffectStat
                    {
                        effectType = EEncounterEffect.StatChangeBalanceShrine,
                        statModifier = new StatModifier { stat = stats[i * 2 + k], modifyType = EStatModifyType.Multiplication, modification = k == 1 ? 0.5f : 2f }
                    };
                o.effects = fx;
                offers.Add(o);
            }
            return offers;
        }
        // RVA: 0x436B10 VA: 0x180436B10
        public static float GetRandomStatValue(EStat stat, out EStatModifyType type)
        {
            type = EStatModifyType.Flat;
            switch ((int)stat)
            {
                case 0: return 15f;
                case 1: return 20f;
                case 2: case 3: return 5f;
                case 4: case 5: case 18: case 30: return 0.05f;
                case 16: case 45: case 46: return 1f;
                case 17: return 0.06f;
                case 27: return 0.1f;
                case 38: return 0.08f;
            }
            float v;
            switch ((int)stat)
            {
                case 9: case 10: case 25: v = 0.08f; break;
                case 11: case 19: case 23: case 24: case 26: case 40: v = 0.1f; break;
                case 12: v = 0.12f; break;
                case 15: v = 0.06f; break;
                case 29: v = 0.2f; break;
                case 31: case 32: case 49: v = 0.075f; break;
                case 39: v = 0.15f; break;
                case 41: v = 0.05f; break;
                default: return 0f;
            }
            type = EStatModifyType.Addition;
            return v;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public EncounterUtility() : base()
        {
        }
        // RVA: 0x437260 VA: 0x180437260
        static EncounterUtility()
        {
            upgradableStatsShrines = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 16, 17, 18, 19, 23, 24, 25, 26, 29, 30, 31, 32, 39, 40, 41, 38, 46);
            upgradableStatsChaosAndGamble = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 16, 17, 18, 19, 23, 24, 25);
            upgradableStatsBalanceShrine = Stats(0, 1, 2, 3, 4, 5, 9, 10, 11, 12, 15, 17, 18, 19, 23, 24, 25, 26, 27, 29, 30, 31, 32, 40, 41);
        }
    }
}
