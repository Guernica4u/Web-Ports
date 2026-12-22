// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5703

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityFloating : PassiveAbility
    {
        [global::System.NonSerialized] public float floatingDamagePerLevel; // 0x18
        [global::System.NonSerialized] public float lastSetDamage; // 0x1c
        [global::System.NonSerialized] public float updateDamageAtTime; // 0x20
        [global::System.NonSerialized] public float updateDamageCooldown; // 0x24
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x478C60 VA: 0x180478C60 Slot: 6
        public override void Tick()
        {
            object obj7;
            float real7;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                goto L_180478ff4;
            }
            L_180478ff3:
            throw new NullReferenceException();
            L_180478ff4:
            if (myPlayer2.playerInput == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerInput.IsHoldingJump())
            {
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer3.playerMovement == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer3.playerMovement.CanFloat())
                {
                    object obj10;
                    object obj11;
                    float real1;
                    object obj14;
                    float real2;
                    MyPlayer myPlayer4 = MyPlayer.Instance;
                    if (myPlayer4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer4.playerMovement == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer4.playerMovement.rb == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = myPlayer4.playerMovement.rb.velocity;
                    MyPlayer myPlayer5 = MyPlayer.Instance;
                    if (myPlayer5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer5.playerMovement == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer5.playerMovement.rb == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real3 = vector31.x;
                    float real4 = vector31.z;
                    float real5 = vector31.x;
                    float real6 = vector31.z;
                    myPlayer5.playerMovement.rb.velocity = new Vector3 { x = real5, y = -2.0f, z = real6 };
                }
            }
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.playerMovement.IsTouchingGround())
            {
                real7 = 0f;
            }
            else
            {
                MyPlayer myPlayer7 = MyPlayer.Instance;
                if (myPlayer7 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer7.inventory == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = myPlayer7.inventory.GetCharacterLevel();
                real7 = (float)(num2) * this.floatingDamagePerLevel;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real8 = MyTime.time;
            if (((real8) >= (this.updateDamageAtTime)) != false)
            {
                this.updateDamageAtTime = MyTime.time + this.updateDamageCooldown;
                float real9 = this.lastSetDamage;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                float real10 = global::WebPort.Raw.Abs(real7 - real9);
                if (((real10) > (0.005f)) != false)
                {
                    StatModifier statModifier1 = new StatModifier();
                    if (statModifier1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    statModifier1.modification = real7;
                    statModifier1.modifyType = EStatModifyType.Flat;
                    statModifier1.stat = EStat.DamageMultiplier;
                    this.SetStat(statModifier1);
                    this.lastSetDamage = real7;
                    return;
                }
            }
        }
        // RVA: 0x435750 VA: 0x180435750 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(10));
        }
        // RVA: 0x478AB0 VA: 0x180478AB0 Slot: 8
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
                    float real1 = this.floatingDamagePerLevel * 100.0f;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("{0}%", obj8);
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
        // RVA: 0x479000 VA: 0x180479000
        public PassiveAbilityFloating() : base()
        {
            this.floatingDamagePerLevel = 0.01f;
            this.updateDamageCooldown = 0.5f;
        }
    }
}
