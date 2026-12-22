// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5621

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

    public partial class ItemCreditCardRed : ItemBase
    {
        [global::System.NonSerialized] public float damagePerChestAmount; // 0x30
        [global::System.NonSerialized] public float damagePerChest; // 0x34
        [global::System.NonSerialized] public float accumulatedDamage; // 0x38
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.damagePerChestAmount;
            this.damagePerChest = real1;
        }
        // RVA: 0x43F420 VA: 0x18043F420 Slot: 4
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
        // RVA: 0x43F050 VA: 0x18043F050 Slot: 5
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
        // RVA: 0x43F640 VA: 0x18043F640
        public void OnChestWindowOpen()
        {
            float real1 = this.accumulatedDamage + this.damagePerChest;
            this.accumulatedDamage = real1;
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
                    string text1 = (EItem.CreditCardRed).ToString();
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 != null)
                    {
                        object obj13;
                        statModifier1.modification = this.accumulatedDamage;
                        statModifier1.stat = EStat.DamageMultiplier;
                        statModifier1.modifyType = EStatModifyType.Addition;
                        if (statInventory1 == null)
                        {
                            obj13 = this.accumulatedDamage;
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
        // RVA: 0x43F7C0 VA: 0x18043F7C0
        public ItemCreditCardRed(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerChestAmount = 0.025f;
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
        // RVA: 0x43F270 VA: 0x18043F270 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.damagePerChestAmount * 100.0f;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("+{0}%", obj8);
                    dictionary21.Add("value1", text3);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj11 = dictionary21;
                        if (obj11 == null)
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
