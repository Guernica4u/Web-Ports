// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5699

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

    public partial class PassiveAbilityCritHappens : PassiveAbility
    {
        [global::System.NonSerialized] public float critChancePerLevel; // 0x18
        // RVA: 0x475F20 VA: 0x180475F20 Slot: 4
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
        // RVA: 0x476070 VA: 0x180476070
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.critChancePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.CritChance;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x475C10 VA: 0x180475C10 Slot: 5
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
        // RVA: 0x475F10 VA: 0x180475F10 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(5));
        }
        // RVA: 0x475D60 VA: 0x180475D60 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.CritChance);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.critChancePerLevel * 100.0f;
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
        // RVA: 0x476100 VA: 0x180476100
        public PassiveAbilityCritHappens() : base()
        {
            this.critChancePerLevel = 0.01f;
        }
    }
}
