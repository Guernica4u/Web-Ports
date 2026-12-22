// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5579

using System;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class StatComponents
    {
        public bool hasModifications; // 0x10
        [global::System.NonSerialized] public float __field_baseValue; // 0x14
        [global::System.NonSerialized] public float __field_additiveValue; // 0x18
        [global::System.NonSerialized] public float __field_multiplicativeValue; // 0x1c
        public float baseValue
        {
            // RVA: 0x3C7480 VA: 0x1803C7480
            get
            {
                return this.__field_baseValue;
            }
            // RVA: 0x3C74E0 VA: 0x1803C74E0
            set
            {
                this.__field_baseValue = value;
            }
        }
        public float additiveValue
        {
            // RVA: 0x3C7470 VA: 0x1803C7470
            get
            {
                return this.__field_additiveValue;
            }
            // RVA: 0x3C74D0 VA: 0x1803C74D0
            set
            {
                this.__field_additiveValue = value;
            }
        }
        public float multiplicativeValue
        {
            // RVA: 0x3C7410 VA: 0x1803C7410
            get
            {
                return this.__field_multiplicativeValue;
            }
            // RVA: 0x3C7490 VA: 0x1803C7490
            set
            {
                this.__field_multiplicativeValue = value;
            }
        }
        // RVA: 0x44C9C0 VA: 0x18044C9C0
        public void Recycle()
        {
            unsafe
            {
                this.__field_multiplicativeValue = 1.0f;
                { this.__field_baseValue = default; this.__field_additiveValue = default; }
                this.hasModifications = false;
                return;
            }
        }
        // RVA: 0x44C9E0 VA: 0x18044C9E0
        public void SetValues(float baseValues, float additiveValues, float multiplicativeValues)
        {
            this.__field_baseValue = baseValues;
            this.__field_additiveValue = additiveValues;
            this.__field_multiplicativeValue = multiplicativeValues;
        }
        // RVA: 0x44C980 VA: 0x18044C980
        public float GetFinalValue(StatComponents other)
        {
            if (other == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (this.__field_additiveValue + other.__field_additiveValue) * (this.__field_baseValue + other.__field_baseValue) * (this.__field_multiplicativeValue * other.__field_multiplicativeValue);
            return real1;
        }
        // RVA: 0x44C970 VA: 0x18044C970
        public void AddMultiplier(float value)
        {
            this.hasModifications = true;
            float real1 = value * this.__field_multiplicativeValue;
            this.__field_multiplicativeValue = real1;
        }
        // RVA: 0x44C950 VA: 0x18044C950
        public void AddAdditive(float value)
        {
            this.hasModifications = true;
            float real1 = value + this.__field_additiveValue;
            this.__field_additiveValue = real1;
        }
        // RVA: 0x44C960 VA: 0x18044C960
        public void AddFlat(float value)
        {
            this.hasModifications = true;
            float real1 = value + this.__field_baseValue;
            this.__field_baseValue = real1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public StatComponents() : base()
        {
        }
    }
}
