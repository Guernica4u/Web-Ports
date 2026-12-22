// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5605

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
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

    public partial class ItemBeacon : ItemBase
    {
        [global::System.NonSerialized] public int extraShrinesPerAmount = 2; // 0x30
        [global::System.NonSerialized] public float healingRadiusPerAmount; // 0x34
        [global::System.NonSerialized] public float healingFractionPerInterval; // 0x38
        // RVA: 0x439060 VA: 0x180439060
        public float GetHealingPerInterval()
        {
            int num1 = this.amount;
            float real1 = this.healingFractionPerInterval;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj4;
                if (myPlayer1.inventory == null)
                {
                    obj4 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else
                    {
                        return (float)(num1) * real1 * (float)(playerHealth1.maxHp) + 0.0f;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x439110 VA: 0x180439110
        public float GetRadius()
        {
            return (float)(this.amount) * this.healingRadiusPerAmount + 8.0f;
        }
        // RVA: 0x439050 VA: 0x180439050
        public int GetExtraShrines()
        {
            int num1 = this.extraShrinesPerAmount;
            int num2 = this.amount;
            return num1 * num2;
        }
        // RVA: 0x439130 VA: 0x180439130
        public ItemBeacon(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.healingRadiusPerAmount = 2.0f;
            this.healingFractionPerInterval = 0.025f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void OnInitOrAmountChanged()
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
        // RVA: 0x438EA0 VA: 0x180438EA0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = LocalizationUtility.GetLocalizedString("Game_Interactables", "CHARGE_SHRINE_NAME");
                if (dictionary21 != null)
                {
                    dictionary21.Add("charge_shrine", text1);
                    int num1 = this.extraShrinesPerAmount;
                    object obj7 = (object)(num1);
                    string text2 = string.Format("+{0}", obj7);
                    dictionary21.Add("value", text2);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj10 = dictionary21;
                        if (obj10 == null)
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
                            string text3 = localizedString.GetLocalizedString(objectArray1);
                            return text3;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
