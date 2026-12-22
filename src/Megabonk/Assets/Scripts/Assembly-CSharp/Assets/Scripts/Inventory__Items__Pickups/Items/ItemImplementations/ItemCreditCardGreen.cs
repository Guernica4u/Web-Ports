// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5620

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemCreditCardGreen : ItemBase
    {
        [global::System.NonSerialized] public float luckPerChestPerAmount; // 0x30
        [global::System.NonSerialized] public float luckPerChest; // 0x34
        [global::System.NonSerialized] public float chestPriceIncreasePerAmount; // 0x38
        [global::System.NonSerialized] public float accumulatedLuck; // 0x3c
        // RVA: 0x43EF80 VA: 0x18043EF80 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.luckPerChestPerAmount;
            this.luckPerChest = real1;
            float real2 = this.chestPriceIncreasePerAmount;
            float real3 = (float)(this.amount);
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.ChestPriceMultiplier;
            statModifier1.modification = real2 * real3;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x43EBE0 VA: 0x18043EBE0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action1 = InteractableChest.A_ChestOpened;
            Action action2 = new Action(this.OnChestWindowOpen);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestOpened = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestOpened = null;
            }
            Action action4 = OpenChest.A_Open;
            Action action5 = new Action(this.OnChestWindowOpen);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                OpenChest.A_Open = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                OpenChest.A_Open = null;
            }
        }
        // RVA: 0x43E770 VA: 0x18043E770 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action1 = InteractableChest.A_ChestOpened;
            Action action2 = new Action(this.OnChestWindowOpen);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestOpened = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestOpened = null;
            }
            Action action4 = OpenChest.A_Open;
            Action action5 = new Action(this.OnChestWindowOpen);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                OpenChest.A_Open = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                OpenChest.A_Open = null;
            }
        }
        // RVA: 0x43EE00 VA: 0x18043EE00
        public void OnChestWindowOpen()
        {
            float real1 = this.accumulatedLuck + this.luckPerChest;
            this.accumulatedLuck = real1;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj8 = myPlayer1.inventory;
                }
                else
                {
                    Type type1 = typeof(EItem);
                    StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                    string text1 = (EItem.CreditCardGreen).ToString();
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 != null)
                    {
                        object obj13;
                        statModifier1.modification = this.accumulatedLuck;
                        statModifier1.modifyType = EStatModifyType.Flat;
                        statModifier1.stat = EStat.Luck;
                        if (statInventory1 == null)
                        {
                            obj13 = this.accumulatedLuck;
                        }
                        else if (statInventory1.movingStats == null)
                        {
                            obj13 = statInventory1.movingStats;
                        }
                        else
                        {
                            statInventory1.movingStats[text1] = statModifier1;
                            if (statInventory1.refreshStats == null)
                            {
                                obj13 = statInventory1.refreshStats;
                            }
                            else
                            {
                                var obj14 = (statInventory1.refreshStats.Add(statModifier1.stat));
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x43F030 VA: 0x18043F030
        public ItemCreditCardGreen(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.luckPerChestPerAmount = 0.02f;
            this.chestPriceIncreasePerAmount = 0.1f;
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
        // RVA: 0x43E990 VA: 0x18043E990 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.Luck);
                string text2 = text1 ?? "";
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("stat1", text2);
                float real1 = this.luckPerChestPerAmount * 100.0f;
                object obj8 = (object)(real1);
                string text3 = string.Format("+{0}%", obj8);
                dictionary21.Add("value1", text3);
                string text4 = EnumUtility.EnumToReadable(EStat.ChestPriceMultiplier);
                string text5 = text4 ?? "";
                dictionary21.Add("stat2", text5);
                float real3 = this.chestPriceIncreasePerAmount * 100.0f;
                object obj12 = (object)(real3);
                string text6 = string.Format("+{0}%", obj12);
                dictionary21.Add("value2", text6);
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
                        string text7 = localizedString.GetLocalizedString(objectArray1);
                        return text7;
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
