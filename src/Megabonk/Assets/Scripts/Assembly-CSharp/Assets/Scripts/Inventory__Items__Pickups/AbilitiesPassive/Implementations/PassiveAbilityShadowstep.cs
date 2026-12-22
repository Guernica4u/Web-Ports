// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5713

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityShadowstep : PassiveAbility
    {
        [global::System.NonSerialized] public float evadePerLevel; // 0x18
        public const string damageSource = "Shadowstep";
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x20
        // RVA: 0x47CFB0 VA: 0x18047CFB0 Slot: 4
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
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy> action15 = PlayerHealth.A_Evaded;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEvade);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<Enemy> action17 = delegate2 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action17;
                Action<Enemy> action18 = delegate2 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
        }
        // RVA: 0x47CB00 VA: 0x18047CB00 Slot: 5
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
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy> action15 = PlayerHealth.A_Evaded;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEvade);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<Enemy> action17 = delegate2 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action17;
                Action<Enemy> action18 = delegate2 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x47D370 VA: 0x18047D370
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.evadePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Evasion;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x47D210 VA: 0x18047D210
        public void OnEvade(Enemy enemy)
        {
            float real1;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (enemy == null)
            {
                return;
            }
            if (this.reuseDc != null)
            {
                goto L_18047d360;
            }
            var obj5 = this.reuseDc;
            L_18047d35f:
            throw new NullReferenceException();
            L_18047d360:
            this.reuseDc.Reuse(0.1f, "Shadowstep");
            if (this.reuseDc == null)
            {
                throw new NullReferenceException();
            }
            this.reuseDc.enemy = enemy;
            DamageContainer damageContainer1 = this.reuseDc;
            RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
            if (damageContainer1 == null)
            {
                throw new NullReferenceException();
            }
            damageContainer1.damageEffect = EDamageEffect.Execute;
            damageContainer1.isExecute = true;
            if (damageContainer1.enemy == null)
            {
                throw new NullReferenceException();
            }
            bool flag2 = damageContainer1.enemy.IsBoss();
            if (damageContainer1.enemy == null)
            {
                throw new NullReferenceException();
            }
            if (flag2)
            {
                real1 = damageContainer1.enemy.maxHp * 0.02f;
            }
            else
            {
                EnemyData enemyData1 = damageContainer1.enemy.__field_enemyData;
                if (enemyData1 == null)
                {
                    throw new NullReferenceException();
                }
                real1 = !((damageContainer1.enemy.__field_enemyData).canBeExecuted) ? damageContainer1.enemy.maxHp * 0.02f : damageContainer1.enemy.__field_hp;
            }
            damageContainer1.damage = real1;
            if (enemy == null)
            {
                throw new NullReferenceException();
            }
            enemy.DamageFromPlayerOther(this.reuseDc);
        }
        // RVA: 0x47CFA0 VA: 0x18047CFA0 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(14));
        }
        // RVA: 0x47CD60 VA: 0x18047CD60 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.Evasion);
                string text2 = text1 ?? "";
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("stat1", text2);
                float real1 = this.evadePerLevel * 100.0f;
                object obj8 = (object)(real1);
                string text3 = string.Format("{0}%", obj8);
                dictionary21.Add("value1", text3);
                Type type1 = typeof(EDamageEffect);
                string text4 = (EDamageEffect.Execute).ToString();
                string text5 = LocalizationUtility.GetLocalizedString("DamageSources", text4);
                string text6 = text5 ?? "";
                dictionary21.Add(nameof(EDamageEffect.Execute), text6);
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
                        return localizedString.GetLocalizedString(objectArray1); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x47D400 VA: 0x18047D400
        public PassiveAbilityShadowstep() : base()
        {
            this.evadePerLevel = 0.005f;
            DamageContainer damageContainer1 = new DamageContainer(0.1f, "Shadowstep");
            this.reuseDc = damageContainer1;
        }
    }
}
