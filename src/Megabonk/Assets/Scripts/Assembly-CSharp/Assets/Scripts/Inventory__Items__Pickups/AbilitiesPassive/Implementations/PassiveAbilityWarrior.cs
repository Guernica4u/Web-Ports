// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5718

using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityWarrior : PassiveAbility
    {
        [global::System.NonSerialized] public float damagePerLevel; // 0x18
        // RVA: 0x47F830 VA: 0x18047F830 Slot: 4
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x47F980 VA: 0x18047F980
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.damagePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.DamageMultiplier;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x47F530 VA: 0x18047F530 Slot: 5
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
        // RVA: 0x47EE40 VA: 0x18047EE40 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(6));
        }
        // RVA: 0x47F680 VA: 0x18047F680 Slot: 8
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
                    float real1 = this.damagePerLevel * 100.0f;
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
        // RVA: 0x47CAF0 VA: 0x18047CAF0
        public PassiveAbilityWarrior() : base()
        {
            this.damagePerLevel = 0.015f;
        }
    }
}
