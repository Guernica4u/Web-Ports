// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5680

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemTimeBracelet : ItemBase
    {
        [global::System.NonSerialized] public float damagePerAmount; // 0x30
        // RVA: 0x467FF0 VA: 0x180467FF0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.XpIncreaseMultiplier;
            float real1 = (float)(this.amount) * this.damagePerAmount;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x438E90 VA: 0x180438E90
        public ItemTimeBracelet(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerAmount = 0.08f;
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
        // RVA: 0x467DE0 VA: 0x180467DE0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.XpIncreaseMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.damagePerAmount * 100.0f;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("+{0}%", obj8);
                    dictionary21.Add("value1", text3);
                    string text4 = LocalizationUtility.GetLocalizedString("ItemsGray", "TimeBracelet_NAME");
                    dictionary21.Add("time_bracelet", text4);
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
                            string text5 = localizedString.GetLocalizedString(objectArray1);
                            return text5;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
