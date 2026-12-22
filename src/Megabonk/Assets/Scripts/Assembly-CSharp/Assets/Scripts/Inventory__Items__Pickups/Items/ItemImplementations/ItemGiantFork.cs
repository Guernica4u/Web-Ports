// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5637

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGiantFork : ItemBase
    {
        [global::System.NonSerialized] public float critChancePerAmount; // 0x30
        [global::System.NonSerialized] public float megaCritChancePerAmount; // 0x34
        [global::System.NonSerialized] public float megaCritChance; // 0x38
        [global::System.NonSerialized] public float megaCritDamageMultiplier; // 0x3c
        [global::System.NonSerialized] public float extraDamageMultiplierPerAmount; // 0x40
        [global::System.NonSerialized] public float finalMegacritMultiplier; // 0x44
        // RVA: 0x4582F0 VA: 0x1804582F0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.megaCritChancePerAmount;
            this.megaCritChance = real1;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.CritChance;
            float real2 = (float)(this.amount) * this.critChancePerAmount;
            statModifier1.modification = real2;
            this.SetStat(statModifier1);
            int num1 = this.amount;
            float real3 = this.megaCritDamageMultiplier;
            this.finalMegacritMultiplier = real3;
            if (!(num1 <= 1))
            {
                int num2 = this.amount;
                float real4 = (float)(num2 - 1) * this.extraDamageMultiplierPerAmount + this.megaCritDamageMultiplier;
                this.finalMegacritMultiplier = real4;
            }
        }
        // RVA: 0x4583B0 VA: 0x1804583B0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc != null)
            {
                if (!dc.crit)
                {
                    return;
                }
                Enemy enemy1 = dc.enemy;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (enemy1 == null)
                {
                    return;
                }
                if (!(ItemUtility.TryProc(this.megaCritChance, dc.procCoefficient)))
                {
                    return;
                }
                dc.damageEffect = EDamageEffect.Megacrit;
                if (itemAttackModifier != null)
                {
                    itemAttackModifier.AddMultiplier(this.finalMegacritMultiplier);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return true;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x458470 VA: 0x180458470
        public ItemGiantFork(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.critChancePerAmount = 0.15f;
            this.megaCritChancePerAmount = 0.14f;
            this.megaCritDamageMultiplier = 4.0f;
            this.extraDamageMultiplierPerAmount = 0.15f;
            this.finalMegacritMultiplier = 4.0f;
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
        // RVA: 0x458070 VA: 0x180458070 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.megaCritChancePerAmount * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("{0}", obj6);
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("value1", text1);
                string text2 = EnumUtility.EnumToReadable(EStat.CritChance);
                string text3 = text2 ?? "";
                dictionary21.Add("stat2", text3);
                float real3 = this.critChancePerAmount * 100.0f;
                object obj10 = (object)(real3);
                string text4 = string.Format("+{0}%", obj10);
                dictionary21.Add("value2", text4);
                float real5 = this.extraDamageMultiplierPerAmount * 100.0f;
                object obj12 = (object)(real5);
                string text5 = string.Format("{0}", obj12);
                dictionary21.Add("value3", text5);
                object[] objectArray1 = new object[1];
                if (objectArray1 != null)
                {
                    var obj15 = dictionary21;
                    if (obj15 == null)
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
                        string text6 = localizedString.GetLocalizedString(objectArray1);
                        return text6;
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
