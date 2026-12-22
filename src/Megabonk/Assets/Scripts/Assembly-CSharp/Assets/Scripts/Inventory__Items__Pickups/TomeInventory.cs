using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using Utility;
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
            ETome tome = tomeData.eTome;
            EStat stat = tomeData.statModifier.stat;
            if (!this.tomeLevels.ContainsKey(tome)) this.tomeLevels.Add(tome, 0);
            if (this.tomeLevels[tome] < tomeData.GetMaxLevel()) this.tomeLevels[tome]++;
            if (!this.statToTomes.ContainsKey(stat)) this.statToTomes.Add(stat, new HashSet<ETome>());
            if (!this.tomeUpgrade.ContainsKey(tome))
                this.tomeUpgrade.Add(tome, new StatModifier
                {
                    stat = stat,
                    modifyType = tomeData.statModifier.modifyType,
                    modification = tomeData.statModifier.modifyType == EStatModifyType.Multiplication ? 1f : 0f,
                });
            foreach (StatModifier offer in upgradeOffer)
                this.tomeUpgrade[tome].modification += offer.modification;
            this.statToTomes[stat].Add(tome);
            this.CheckMaxed();
            TomeUtility.CheckSpecialTomes(tomeData, rarity);
            A_TomeUpgrade?.Invoke(tome, stat);
        }
        // RVA: 0x42F780 VA: 0x18042F780
        public void AddMaxedTome(TomeData tomeData)
        {
        unsafe
        {
            object obj11;
            object obj12;
        if (tomeData != null)
        {
            goto L_18042f948;
        }
        L_18042f947:
        throw new NullReferenceException();
        L_18042f948:
        ETome eTome1 = tomeData.eTome;
        Dictionary<ETome, int> dictionary21 = this.tomeLevels;
        int num1 = tomeData.GetMaxLevel();
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21[eTome1] = num1;
        if (tomeData.statModifier == null)
        {
            throw new NullReferenceException();
        }
        if (this.statToTomes == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.statToTomes.ContainsKey(tomeData.statModifier.stat)))
        {
            if (tomeData.statModifier == null)
            {
                throw new NullReferenceException();
            }
            EStat eStat1 = tomeData.statModifier.stat;
            Dictionary<EStat, HashSet<ETome>> dictionary22 = this.statToTomes;
            HashSet<ETome> hashSet11 = new HashSet<ETome>();
            if (dictionary22 == null)
            {
                throw new NullReferenceException();
            }
            dictionary22.Add(eStat1, hashSet11);
        }
        if (tomeData.statModifier == null)
        {
            throw new NullReferenceException();
        }
        if (this.statToTomes == null)
        {
            throw new NullReferenceException();
        }
        var obj17 = this.statToTomes[tomeData.statModifier.stat];
        if (obj17 == null)
        {
            throw new NullReferenceException();
        }
        var obj18 = (obj17.Add(tomeData.eTome));
        Action<ETome, EStat> action21 = TomeInventory.A_TomeUpgrade;
        if (action21 == null)
        {
            return;
        }
        if (tomeData.statModifier == null)
        {
            throw new NullReferenceException();
        }
        action21.Invoke(tomeData.eTome, tomeData.statModifier.stat);
        return;
        }
        }
        // RVA: 0x430040 VA: 0x180430040
        public int GetTomeLevel(ETome tome)
        {
        if (this.tomeLevels != null)
        {
            if (!((bool)(this.tomeLevels.ContainsKey(tome))))
            {
                return 0;
            }
            else if (this.tomeLevels == null)
            {
            }
            else
            {
                return this.tomeLevels[tome];
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x42FFF0 VA: 0x18042FFF0
        public int GetNumTomes()
        {
        if (this.tomeLevels == null)
        {
            throw new NullReferenceException();
        }
        return (int)(this.tomeLevels.Count);
        }
        // RVA: 0x42FE90 VA: 0x18042FE90
        public void CheckMaxed() => this.isMaxed = this.AllMaxed();
        // RVA: 0x430130 VA: 0x180430130
        public bool IsMaxLevel(ETome eTome)
        {
        object obj3;
        if (this.tomeLevels == null)
        {
            obj3 = this.tomeLevels;
        }
        else
        {
            if (!((bool)(this.tomeLevels.ContainsKey(eTome))))
            {
                return false;
            }
            if (this.tomeLevels == null)
            {
                obj3 = this.tomeLevels;
            }
            else
            {
                var obj4 = (this.tomeLevels[eTome]);
                if (DataManager.Instance == null)
                {
                    obj3 = DataManager.Instance;
                }
                else
                {
                    TomeData tomeData1 = DataManager.Instance.GetTome(eTome);
                    if (tomeData1 != null)
                    {
                        int num1 = tomeData1.GetMaxLevel();
                        return obj4 >= num1;
                    }
                }
            }
        }
        throw new NullReferenceException();
        }
        // RVA: 0x430200 VA: 0x180430200
        public bool IsMaxed()
            => this.tomeLevels.Count >= InventoryUtility.GetNumAvailableTomeSlots() && this.AllMaxed();
        // RVA: 0x4300D0 VA: 0x1804300D0
        public bool HasTome(ETome eTome)
        {
        if (this.tomeLevels == null)
        {
            throw new NullReferenceException();
        }
        return (bool)(this.tomeLevels.ContainsKey(eTome));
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
