// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5593

using Assets.Scripts.Actors;
using System;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public partial class ItemAttackModifier
    {
        public float flatValues; // 0x10
        public float additiveValues; // 0x14
        public float multiplicativeValues; // 0x18
        [global::System.NonSerialized] public float __field_damageMultiplier; // 0x1c
        public float damageMultiplier
        {
            // RVA: 0x3C7410 VA: 0x1803C7410
            get
            {
                return this.__field_damageMultiplier;
            }
            // RVA: 0x3C7490 VA: 0x1803C7490
            set
            {
                this.__field_damageMultiplier = value;
            }
        }
        // RVA: 0x4385E0 VA: 0x1804385E0
        public void Recycle()
        {
            unsafe
            {
                this.multiplicativeValues = 1.0f;
                { this.flatValues = default; this.additiveValues = default; }
                return;
            }
        }
        // RVA: 0x4385B0 VA: 0x1804385B0
        public void Apply(DamageContainer dc)
        {
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.__field_damageMultiplier * dc.damage;
            dc.damage = real1;
        }
        // RVA: 0x4385A0 VA: 0x1804385A0
        public void AddMultiplier(float multiplier)
        {
            float real1 = multiplier * this.__field_damageMultiplier;
            this.__field_damageMultiplier = real1;
        }
        // RVA: 0x4385F0 VA: 0x1804385F0
        public ItemAttackModifier() : base()
        {
            this.multiplicativeValues = 1.0f;
            this.__field_damageMultiplier = 1.0f;
        }
    }
}
