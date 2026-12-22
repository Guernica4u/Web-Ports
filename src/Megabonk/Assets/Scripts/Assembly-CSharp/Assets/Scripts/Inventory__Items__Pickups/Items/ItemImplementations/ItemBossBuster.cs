// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5613

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBossBuster : ItemBase
    {
        [global::System.NonSerialized] public float damagePerAmount; // 0x30
        [global::System.NonSerialized] public float additiveDamage; // 0x34
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.additiveDamage = (float)(this.amount) * this.damagePerAmount;
        }
        // RVA: 0x43C1C0 VA: 0x18043C1C0
        public ItemBossBuster(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerAmount = 0.15f;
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
        // RVA: 0x43C0F0 VA: 0x18043C0F0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            object obj8;
            if (dc != null)
            {
                goto L_18043c1b2;
            }
            L_18043c1b1:
            throw new NullReferenceException();
            L_18043c1b2:
            Enemy enemy1 = dc.enemy;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(enemy1 != null))
            {
                return;
            }
            if (dc.enemy == null)
            {
                throw new NullReferenceException();
            }
            if (!(dc.enemy.IsBoss()))
            {
                if (dc.enemy == null)
                {
                    throw new NullReferenceException();
                }
                if (!(dc.enemy.IsElite()))
                {
                    return;
                }
            }
            if (itemAttackModifier == null)
            {
                throw new NullReferenceException();
            }
            itemAttackModifier.hasModifications = true;
            float real1 = this.additiveDamage + itemAttackModifier.__field_additiveValue;
            itemAttackModifier.__field_additiveValue = real1;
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
        // RVA: 0x43BF60 VA: 0x18043BF60 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.damagePerAmount * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}%", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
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
                            string text2 = localizedString.GetLocalizedString(objectArray1);
                            return text2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
