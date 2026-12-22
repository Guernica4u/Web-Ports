using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5545

using Assets.Scripts.Inventory__Items__Pickups.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public static partial class Rarity
    {
        // RVA: 0x42D2C0 VA: 0x18042D2C0
        public static ERarity GetUpgradeOfferRarity(float luck) => GetEncounterOfferRarity(luck);
        // RVA: 0x42D2C0 VA: 0x18042D2C0
        public static ERarity GetEncounterOfferRarity(float luck)
        {
            float[] w = { 1.5f, 0.3f, 0.15f, 0.04f, 0.0085f };
            CalculateRarityWeights(w, luck);
            int i = Roll(w);
            return i < 0 ? ERarity.Common : offerRarities[i];
        }
        // RVA: 0x42D3F0 VA: 0x18042D3F0
        public static EItemRarity GetItemRarity(float luck)
        {
            var rarities = new List<EItemRarity>();
            var weights = new List<float>();
            float[] w = { 70f, 15f, 6f, 1.5f };
            for (int i = 0; i < 4; i++)
                if (RunUnlockables.availableItems[(EItemRarity)i].Count > 0) { rarities.Add((EItemRarity)i); weights.Add(w[i]); }
            if (weights.Count == 0) return EItemRarity.Common;
            float[] arr = weights.ToArray();
            Rarity.CalculateRarityWeights(arr, luck);
            float r = UnityEngine.Random.Range(0f, 1f), acc = 0f;
            for (int i = 0; i < arr.Length; i++) { acc += arr[i]; if (acc >= r) return rarities[i]; }
            return EItemRarity.Common;
        }
        // RVA: 0x42DA60 VA: 0x18042DA60
        public static EItemRarity GetShadyGuyRarity(float luck, float[] customWeights = default)
        {
            EItemRarity[] r = { EItemRarity.Common, EItemRarity.Rare, EItemRarity.Epic, EItemRarity.Legendary };
            float[] w = customWeights ?? new float[] { 1f, 0.5f, 0.25f, 0.125f };
            CalculateRarityWeights(w, luck);
            int i = Roll(w);
            return i < 0 ? default : r[i];
        }
        // RVA: 0x42D1B0 VA: 0x18042D1B0
        public static void CalculateRarityWeights(float[] rarityWeights, float luck)
        {
            float k = Mathf.Log(luck + 1f) * 1.5f;
            int n = rarityWeights.Length;
            for (int i = 0; i < n; i++) rarityWeights[i] *= Mathf.Pow(1.5f, (n - i - 1) * -k);
            float sum = rarityWeights.Sum();
            for (int i = 0; i < n; i++) rarityWeights[i] /= sum;
        }
        // RVA: 0x42DA00 VA: 0x18042DA00
        public static float GetMultiplier(ERarity rarity)
        {
            if (unchecked((uint)(unchecked((int)(rarity)))) > 5)
            {
                return 1.0f;
            }
            switch (unchecked((long)(int)(rarity)))
            {
                case 0:
                case 1:
                {
                    return 1.0f;
                }
                case 2:
                {
                    return 1.2f;
                }
                case 3:
                {
                    return 1.4f;
                }
                case 4:
                {
                    return 1.6f;
                }
                case 5:
                default:
                {
                    return 2.0f;
                }
            }
        }
    }
}
