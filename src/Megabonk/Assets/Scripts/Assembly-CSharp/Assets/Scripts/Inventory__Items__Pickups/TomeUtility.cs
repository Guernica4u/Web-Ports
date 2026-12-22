// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5548

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public partial class TomeUtility
    {
        public static float balanceTomeValue; // static @0x0
        public static float chaosTomeMultiplier; // static @0x4
        // RVA: 0x4304C0 VA: 0x1804304C0
        public static void CheckSpecialTomes(TomeData tomeData, ERarity rarity)
        {
            object obj13;
            EffectStat[] effectStatArray1;
            object obj16;
            float real20;
            object obj21;
            bool flag1;
            StatModifier statModifier2;
            ScoreUi scoreUi2;
            if (tomeData != null)
            {
                goto L_1804309be;
            }
            L_1804309bd:
            throw new NullReferenceException();
            L_1804309be:
            if (tomeData.eTome == ETome.Chaos)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EncounterUtility).TypeHandle);
                List<EncounterOffer> list11 = EncounterUtility.GetRandomStatOffers(1, false, false);
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                EncounterOffer encounterOffer1 = list11[0];
                if (encounterOffer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (encounterOffer1.effects == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(encounterOffer1.effects.Length)) <= 0)
                {
                    effectStatArray1 = encounterOffer1.effects;
                    throw new IndexOutOfRangeException();
                }
                EffectStat effectStat1 = encounterOffer1.effects[0x0];
                if (effectStat1 == null)
                {
                    throw new NullReferenceException();
                }
                if (effectStat1.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                StatModifier statModifier1 = effectStat1.statModifier;
                float real1 = effectStat1.statModifier.modification;
                RuntimeHelpers.RunClassConstructor(typeof(TomeUtility).TypeHandle);
                float real2 = real1 * TomeUtility.chaosTomeMultiplier;
                statModifier1.modification = real2;
                float real3 = StatUtility.GetRarityValue(real2, rarity, 3);
                statModifier1.modification = real3;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer1.inventory == null)
                {
                    throw new NullReferenceException();
                }
                StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                if (statInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                real20 = 0;
                statInventory1.ChangeStat(statModifier1, true, 0f, false);
                if (UiManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                if (scoreUi1 == null)
                {
                    throw new NullReferenceException();
                }
                real20 = 1.0f;
                flag1 = true;
                statModifier2 = statModifier1;
                scoreUi2 = scoreUi1;
            }
            else if (tomeData.eTome == ETome.Gambler)
            {
                RuntimeHelpers.RunClassConstructor(typeof(EncounterUtility).TypeHandle);
                List<EncounterOffer> list12 = EncounterUtility.GetRandomStatOffers(1, false, true);
                if (list12 == null)
                {
                    throw new NullReferenceException();
                }
                EncounterOffer encounterOffer2 = list12[0];
                if (encounterOffer2 == null)
                {
                    throw new NullReferenceException();
                }
                if (encounterOffer2.effects == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(encounterOffer2.effects.Length)) <= 0)
                {
                    effectStatArray1 = encounterOffer2.effects;
                    throw new IndexOutOfRangeException();
                }
                EffectStat effectStat2 = encounterOffer2.effects[0x0];
                if (effectStat2 == null)
                {
                    throw new NullReferenceException();
                }
                if (effectStat2.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                float real4 = effectStat2.statModifier.modification * 1.5f;
                effectStat2.statModifier.modification = real4;
                StatModifier statModifier3 = effectStat2.statModifier;
                float real5 = StatUtility.GetRarityValue(real4, rarity, 3);
                statModifier3.modification = real5;
                RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                if (MyRandom.random == null)
                {
                    throw new NullReferenceException();
                }
                double real6 = MyRandom.random.NextDouble();
                bool flag2 = (real6 > 0.25d) == true;
                if (!((real6 > 0.25d) == true))
                {
                    float real7 = statModifier3.modification * -1.0f;
                    statModifier3.modification = real7;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer2.inventory == null)
                {
                    throw new NullReferenceException();
                }
                StatInventory statInventory2 = myPlayer2.inventory.statInventory;
                if (statInventory2 == null)
                {
                    throw new NullReferenceException();
                }
                real20 = 0;
                statInventory2.ChangeStat(statModifier3, true, 0f, false);
                if (UiManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                ScoreUi scoreUi3 = UiManager.Instance.scoreUi;
                if (scoreUi3 == null)
                {
                    throw new NullReferenceException();
                }
                real20 = 1.0f;
                flag1 = flag2;
                statModifier2 = statModifier3;
                scoreUi2 = scoreUi3;
            }
            else
            {
                if (tomeData.eTome != ETome.Hoarder)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(SpawnPositions).TypeHandle);
                Vector3 vector31 = SpawnPositions.GetRandomSpawnPositionOnMap(0f);
                float real8 = (vector31.x - SpawnPositions.INVALID_POS.x) * (vector31.x - SpawnPositions.INVALID_POS.x);
                float real9 = (vector31.y - SpawnPositions.INVALID_POS.y) * (vector31.y - SpawnPositions.INVALID_POS.y) + real8;
                float real10 = real9 + (vector31.z - SpawnPositions.INVALID_POS.z) * (vector31.z - SpawnPositions.INVALID_POS.z);
                if ((9.9999994e-11f > real10) == true)
                {
                    float real11 = vector31.z;
                    float real12 = vector31.y;
                    float real13 = vector31.x;
                    object obj33 = null;
                    return;
                }
                float real14 = vector31.z;
                float real15 = vector31.y;
                float real16 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                EffectManager.Instance.SpawnChest(EffectManager.Instance.openChestNormal, new Vector3 { x = real16, y = real15, z = real14 });
                return;
            }
            scoreUi2.AddScore(statModifier2, flag1, true, real20);
        }
        // RVA: 0x4309D0 VA: 0x1804309D0
        public static string GetUpgradeDescription(TomeData tomeData, ERarity rarity)
        {
            if (tomeData == null)
            {
                throw new NullReferenceException();
            }
            if (tomeData.eTome == ETome.Balance)
            {
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                RuntimeHelpers.RunClassConstructor(typeof(TomeUtility).TypeHandle);
                float real1 = StatUtility.GetRarityValue(TomeUtility.balanceTomeValue, rarity, 3);
                float real2 = real1 * 100.0f;
                object obj4 = (object)(real2);
                string text1 = string.Format("+{0}%", obj4);
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("value", text1);
                string text2 = LocalizationUtility.GetLocalizedString("Tomes", "TOME_BALANCE_DESC", dictionary21);
                return text2;
            }
            Type type1 = typeof(ETome);
            ETome eTome1 = tomeData.eTome;
            string text3 = (eTome1).ToString();
            string text4 = string.Concat("No description for: ", text3);
            return text4;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public TomeUtility() : base()
        {
        }
        // RVA: 0x430B90 VA: 0x180430B90
        static TomeUtility()
        {
            TomeUtility.balanceTomeValue = 0.015f;
            TomeUtility.chaosTomeMultiplier = 1.4f;
        }
    }
}
