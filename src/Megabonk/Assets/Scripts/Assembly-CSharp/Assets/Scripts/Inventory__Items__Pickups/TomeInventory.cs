using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data.ShopItems;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5547

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups
{

    public partial class TomeInventory
    {
        [global::System.NonSerialized] public bool isMaxed; // 0x10
        public static Action<ETome, EStat> A_TomeUpgrade; // static @0x0
        public Dictionary<ETome, int> tomeLevels; // 0x18
        public Dictionary<EStat, HashSet<ETome>> statToTomes; // 0x20
        public Dictionary<ETome, StatModifier> tomeUpgrade; // 0x28
        // RVA: 0x42F950 VA: 0x18042F950
        public void AddTome(TomeData tomeData, List<StatModifier> upgradeOffer, ERarity rarity)
        {
            ETome t = tomeData.eTome;
            EStat stat = tomeData.statModifier.stat;
            if (!this.tomeLevels.ContainsKey(t)) this.tomeLevels.Add(t, 0);
            if (this.tomeLevels[t] < tomeData.GetMaxLevel()) this.tomeLevels[t]++;
            else Debug.LogError("Tried to upgrade tome: " + t + " but it's already maxed!");
            if (!this.statToTomes.ContainsKey(stat)) this.statToTomes.Add(stat, new HashSet<ETome>());
            if (!this.tomeUpgrade.ContainsKey(t))
                this.tomeUpgrade.Add(t, new StatModifier
                {
                    stat = stat,
                    modifyType = tomeData.statModifier.modifyType,
                    modification = tomeData.statModifier.modifyType == EStatModifyType.Multiplication ? 1f : 0f
                });
            foreach (StatModifier m in upgradeOffer) this.tomeUpgrade[t].modification += m.modification;
            this.statToTomes[stat].Add(t);
            this.CheckMaxed();
            TomeUtility.CheckSpecialTomes(tomeData, rarity);
            TomeInventory.A_TomeUpgrade?.Invoke(t, stat);
        }
        // RVA: 0x42F780 VA: 0x18042F780
        public void AddMaxedTome(TomeData tomeData)
        {
            this.tomeLevels[tomeData.eTome] = tomeData.GetMaxLevel();
            if (!this.statToTomes.ContainsKey(tomeData.statModifier.stat))
                this.statToTomes.Add(tomeData.statModifier.stat, new HashSet<ETome>());
            this.statToTomes[tomeData.statModifier.stat].Add(tomeData.eTome);
            TomeInventory.A_TomeUpgrade?.Invoke(tomeData.eTome, tomeData.statModifier.stat);
        }
        // RVA: 0x430040 VA: 0x180430040
        public int GetTomeLevel(ETome tome)
        {
            return this.tomeLevels.ContainsKey(tome) ? this.tomeLevels[tome] : 0;
        }
        // RVA: 0x42FFF0 VA: 0x18042FFF0
        public int GetNumTomes()
        {
            return this.tomeLevels.Count;
        }
        // RVA: 0x42FE90 VA: 0x18042FE90
        public void CheckMaxed() { this.isMaxed = this.tomeLevels.Keys.All(t => this.IsMaxLevel(t)); }
        // RVA: 0x430130 VA: 0x180430130
        public bool IsMaxLevel(ETome eTome)
        {
            if (!this.tomeLevels.ContainsKey(eTome)) return false;
            return this.tomeLevels[eTome] >= DataManager.Instance.GetTome(eTome).GetMaxLevel();
        }
        // RVA: 0x430200 VA: 0x180430200
        public bool IsMaxed() => this.tomeLevels.Count >= InventoryUtility.GetNumAvailableTomeSlots() && this.tomeLevels.Keys.All(t => this.IsMaxLevel(t));
        // RVA: 0x4300D0 VA: 0x1804300D0
        public bool HasTome(ETome eTome)
        {
            return this.tomeLevels.ContainsKey(eTome);
        }
        // RVA: 0x4303B0 VA: 0x1804303B0
        public TomeInventory() : base()
        {
        Dictionary<ETome, int> dictionary21 = new Dictionary<ETome, int>();
        this.tomeLevels = dictionary21;
        Dictionary<EStat, HashSet<ETome>> dictionary22 = new Dictionary<EStat, HashSet<ETome>>();
        this.statToTomes = dictionary22;
        Dictionary<ETome, StatModifier> dictionary23 = new Dictionary<ETome, StatModifier>();
        this.tomeUpgrade = dictionary23;
        }
    }
}
