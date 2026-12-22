// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5686

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemWrench : ItemBase
    {
        [global::System.NonSerialized] public float chargeSpeedIncrease; // 0x30
        [global::System.NonSerialized] public float chargeRewardIncrease; // 0x34
        // RVA: 0x468F90 VA: 0x180468F90
        public float GetChargeSpeedIncrease()
        {
            return (float)(this.amount) * this.chargeSpeedIncrease;
        }
        // RVA: 0x462D90 VA: 0x180462D90
        public float GetChargeRewardMultiplier()
        {
            return (float)(this.amount) * this.chargeRewardIncrease + 1.0f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
        }
        // RVA: 0x4691D0 VA: 0x1804691D0
        public ItemWrench(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.chargeSpeedIncrease = 0.04f;
            this.chargeRewardIncrease = 0.075f;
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
        // RVA: 0x468FA0 VA: 0x180468FA0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = LocalizationUtility.GetLocalizedString("Game_Interactables", "CHARGE_SHRINE_NAME");
                if (dictionary21 != null)
                {
                    dictionary21.Add("charge_shrine", text1);
                    float real1 = this.chargeSpeedIncrease * 100.0f;
                    object obj7 = (object)(real1);
                    string text2 = string.Format("{0}", obj7);
                    dictionary21.Add("value1", text2);
                    float real3 = this.chargeRewardIncrease * 100.0f;
                    object obj9 = (object)(real3);
                    string text3 = string.Format("{0}%", obj9);
                    dictionary21.Add("value2", text3);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj12 = dictionary21;
                        if (obj12 == null)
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
                            string text4 = localizedString.GetLocalizedString(objectArray1);
                            return text4;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
