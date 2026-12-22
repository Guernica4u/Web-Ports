// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5654

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemKey : ItemBase
    {
        [global::System.NonSerialized] public float chancePerStack; // 0x30
        [global::System.NonSerialized] public float currentChance; // 0x34
        // RVA: 0x45FBB0 VA: 0x18045FBB0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.chancePerStack;
            this.currentChance = real1;
            float real2 = StatScaling.HyperbolicScaling(real1, 1.0f, 1.0f);
            this.currentChance = real2;
        }
        // RVA: 0x38CFF0 VA: 0x18038CFF0
        public float GetChance()
        {
            return this.currentChance;
        }
        // RVA: 0x45FBF0 VA: 0x18045FBF0
        public ItemKey(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.chancePerStack = 0.1f;
            this.currentChance = 0.1f;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x45FA40 VA: 0x18045FA40 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.chancePerStack * 100.0f;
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
