using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5683

using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemUnstableTransfusion : ItemBase
    {
        [global::System.NonSerialized] public float chanceToStackPerAmount; // 0x30
        [global::System.NonSerialized] public float totalChance; // 0x34
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.totalChance = (float)(this.amount) * this.chanceToStackPerAmount;
        }
        // RVA: 0x468B50 VA: 0x180468B50 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.totalChance)) return;
            int count;
            if (this.chanceToStackPerAmount > 0f) count = (int)Math.Floor(this.totalChance);
            else count = 0;
            bool proc = ItemUtility.TryProc(dc.procCoefficient, this.totalChance - (float)count);
            int stacks = proc ? count + 1 : count;
            if (dc.enemy == null) throw new NullReferenceException();
            dc.enemy.AddDebuff(EDebuff.Bloodmark, dc, 5f, stacks);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x468C50 VA: 0x180468C50
        public ItemUnstableTransfusion(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.chanceToStackPerAmount = 0.35f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x468950 VA: 0x180468950 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.chanceToStackPerAmount * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}%", obj6);
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("value1", text1);
                Type type1 = typeof(EDebuff);
                string text2 = (EDebuff.Bloodmark).ToString();
                string text3 = LocalizationUtility.GetLocalizedString("DamageSources", text2);
                string text4 = text3 ?? "";
                dictionary21.Add("bloodmark", text4);
                object[] objectArray1 = new object[1];
                if (objectArray1 != null)
                {
                    var obj13 = dictionary21;
                    if (obj13 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                    if (unchecked((uint)(objectArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    objectArray1[0x0] = dictionary21;
                    if (localizedString != null)
                    {
                        return localizedString.GetLocalizedString(objectArray1); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
