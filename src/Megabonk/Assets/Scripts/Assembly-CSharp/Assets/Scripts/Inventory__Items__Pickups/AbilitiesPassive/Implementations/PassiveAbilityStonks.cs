// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5715

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityStonks : PassiveAbility
    {
        [global::System.NonSerialized] public float goldIncreasePerLevel; // 0x18
        [global::System.NonSerialized] public float damageIncreasePer1000Gold; // 0x1c
        [global::System.NonSerialized] public float damagePer1000Gold_First10k; // 0x20
        [global::System.NonSerialized] public float damagePer1000Gold_First200k; // 0x24
        [global::System.NonSerialized] public float damagePer1000Gold_First1m; // 0x28
        [global::System.NonSerialized] public float damagePer1000Gold_After1m; // 0x2c
        [global::System.NonSerialized] public float nextUpdateTime; // 0x30
        [global::System.NonSerialized] public float updateCooldown; // 0x34
        [global::System.NonSerialized] public float lastValue; // 0x38
        // RVA: 0x47E700 VA: 0x18047E700 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x47E3A0 VA: 0x18047E3A0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj2 = myPlayer1.inventory;
                }
                else
                {
                    float real7;
                    float real4;
                    float real5;
                    float real2;
                    float real1 = myPlayer1.inventory.__field_gold;
                    float real3;
                    if ((real1 > 1e+06f) != false)
                    {
                        float real6 = 1e+06f;
                        float real8 = (real1 - 1e+06f) / 1000.0f * this.damagePer1000Gold_After1m + 0f;
                        real7 = (real1 - 1e+06f) / 1000.0f * this.damagePer1000Gold_After1m + 0f;
                        real4 = 2e+05f;
                        real5 = real7 + (real6 - 2e+05f) / 1000.0f * this.damagePer1000Gold_First1m;
                        real2 = 10000.0f;
                        real3 = real5 + (real4 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                    }
                    else if (((real1) > (2e+05f)) != false)
                    {
                        real7 = 0f;
                        real4 = 2e+05f;
                        real5 = real7 + (real1 - 2e+05f) / 1000.0f * this.damagePer1000Gold_First1m;
                        real2 = 10000.0f;
                        real3 = real5 + (real4 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                    }
                    else if (((real1) > (10000.0f)) == false)
                    {
                        real2 = real1;
                        real3 = 0f;
                    }
                    else
                    {
                        real5 = 0f;
                        real2 = 10000.0f;
                        real3 = real5 + (real1 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                    }
                    return real2 / 1000.0f * this.damagePer1000Gold_First10k + real3;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x47E8E0 VA: 0x18047E8E0 Slot: 6
        public override void Tick()
        {
            float real7;
            float real8;
            float real5;
            float real6;
            float real3;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextUpdateTime > MyTime.time) == true)
            {
                float real1 = this.nextUpdateTime;
                return;
            }
            this.nextUpdateTime = MyTime.time + this.updateCooldown;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18047eaf8;
            }
            L_18047eaf7:
            throw new NullReferenceException();
            L_18047eaf8:
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            float real2 = myPlayer1.inventory.__field_gold;
            float real4;
            if ((real2 > 1e+06f) != false)
            {
                float real9 = (real2 - 1e+06f) / 1000.0f * this.damagePer1000Gold_After1m + 0f;
                real7 = (real2 - 1e+06f) / 1000.0f * this.damagePer1000Gold_After1m + 0f;
                real8 = 1e+06f;
                real5 = real7 + (real8 - 2e+05f) / 1000.0f * this.damagePer1000Gold_First1m;
                real6 = 2e+05f;
                real3 = real5 + (real6 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                real4 = 10000.0f;
            }
            else if (((real2) > (2e+05f)) != false)
            {
                real7 = 0f;
                real8 = real2;
                real5 = real7 + (real2 - 2e+05f) / 1000.0f * this.damagePer1000Gold_First1m;
                real6 = 2e+05f;
                real3 = real5 + (real6 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                real4 = 10000.0f;
            }
            else if (((real2) > (10000.0f)) == false)
            {
                real3 = 0f;
                real4 = real2;
            }
            else
            {
                real5 = 0f;
                real6 = real2;
                real3 = real5 + (real2 - 10000.0f) / 1000.0f * this.damagePer1000Gold_First200k;
                real4 = 10000.0f;
            }
            float real11;
            float real10;
            if (1 != 0)
            {
                PlayerInventory playerInventory1 = myPlayer1.inventory;
                real10 = real4 / 1000.0f * this.damagePer1000Gold_First10k + real3;
                real11 = this.lastValue;
            }
            else
            {
                float real12 = real4 / 1000.0f * this.damagePer1000Gold_First10k + real3;
                float real13 = this.lastValue;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                real10 = real12;
                real11 = real13;
            }
            if ((0.02f > (global::WebPort.Raw.Abs(real11 - real10))) != true)
            {
                StatModifier statModifier1 = new StatModifier();
                if (statModifier1 == null)
                {
                    throw new NullReferenceException();
                }
                statModifier1.modification = real10;
                statModifier1.stat = EStat.DamageMultiplier;
                statModifier1.modifyType = EStatModifyType.Addition;
                this.SetStat(statModifier1);
                this.lastValue = real10;
            }
        }
        // RVA: 0x47E850 VA: 0x18047E850
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.goldIncreasePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.GoldIncreaseMultiplier;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x47E250 VA: 0x18047E250 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x47E6F0 VA: 0x18047E6F0 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(18));
        }
        // RVA: 0x47E4B0 VA: 0x18047E4B0 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.GoldIncreaseMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.goldIncreasePerLevel * 100.0f;
                    object obj8 = (object)(real1);
                    string text3 = string.Format("{0}%", obj8);
                    dictionary21.Add("value1", text3);
                    string text4 = LocalizationUtility.GetStatName(EStat.DamageMultiplier);
                    dictionary21.Add("damage", text4);
                    string text5 = LocalizationUtility.GetLocalizedString("Other", "GOLD");
                    dictionary21.Add("gold", text5);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj13 = dictionary21;
                        if (obj13 == null)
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
                            string text6 = localizedString.GetLocalizedString(objectArray1);
                            return text6;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x47EB00 VA: 0x18047EB00
        public PassiveAbilityStonks() : base()
        {
            this.goldIncreasePerLevel = 0.01f;
            this.damageIncreasePer1000Gold = 0.1f;
            this.damagePer1000Gold_First10k = 0.2f;
            this.damagePer1000Gold_First200k = 0.085f;
            this.damagePer1000Gold_First1m = 0.06f;
            this.damagePer1000Gold_After1m = 0.035f;
            this.updateCooldown = 1.0f;
            this.lastValue = -1.0f;
        }
    }
}
