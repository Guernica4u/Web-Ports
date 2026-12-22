using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5719

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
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

    public partial class PassiveAbilityZooma : PassiveAbility
    {
        [global::System.NonSerialized] public float chargePerMeter; // 0x18
        [global::System.NonSerialized] public float checkInterval; // 0x1c
        [global::System.NonSerialized] public float nextCheckTime; // 0x20
        [global::System.NonSerialized] public Vector3 lastPos; // 0x24
        [global::System.NonSerialized] public float accumulatedCharge; // 0x30
        [global::System.NonSerialized] public float attractionAddPerLevel; // 0x34
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x38
        [global::System.NonSerialized] public string damageSource; // 0x40
        // RVA: 0x47FE90 VA: 0x18047FE90 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<int> action13 = delegate2 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate2 as Action<int>;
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
        // RVA: 0x47FA10 VA: 0x18047FA10 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamage);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelup);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<int> action13 = delegate2 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate2 as Action<int>;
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
        // RVA: 0x4804E0 VA: 0x1804804E0
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.attractionAddPerLevel;
            statModifier1.stat = EStat.PickupRange;
            statModifier1.modifyType = EStatModifyType.Addition;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x4800F0 VA: 0x1804800F0
        public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
        {
            if (this.accumulatedCharge < 1f) return;
            this.accumulatedCharge = 0f;
            Vector3 center = enemy.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, 6f, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                float damage = this.GetDamage();
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, damage, 0.5f, this.damageSource, direction, enemy);
                this.reuseDc.element = EElement.Lightning;
                target.DamageFromPlayerOther(this.reuseDc);
            }
            EffectManager.Instance.ZapEffect(enemy.GetCenterPosition());
        }
        // RVA: 0x47FC70 VA: 0x18047FC70
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage * 3.0f;
        }
        // RVA: 0x480570 VA: 0x180480570 Slot: 6
        public override void Tick()
        {
            float real1;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextCheckTime > MyTime.time) == true)
            {
                real1 = this.nextCheckTime;
                return;
            }
            if ((this.accumulatedCharge >= 1.0f) == true)
            {
                real1 = this.accumulatedCharge;
                return;
            }
            this.nextCheckTime = MyTime.time + this.checkInterval;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real2 = vector31.y - this.lastPos.y;
                    float real3 = vector31.x - this.lastPos.x;
                    float real4 = vector31.z - this.lastPos.z;
                    float real7 = vector31.x;
                    float real8 = vector31.y;
                    float real9 = vector31.z;
                    Vector3 vector32 = new Vector3 { x = real3, y = real2, z = real4 };
                    float real10 = vector32.magnitude;
                    float real11 = real10 * this.chargePerMeter + this.accumulatedCharge;
                    this.accumulatedCharge = real11;
                    if ((real11 >= 1.0f) != false)
                    {
                        this.accumulatedCharge = 1.0f;
                    }
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        Transform transform2 = myPlayer2.transform;
                        if (transform2 != null)
                        {
                            vector31 = transform2.position;
                            float real12 = vector31.x;
                            float real13 = vector31.x;
                            float real14 = vector31.y;
                            float real15 = vector31.y;
                            this.lastPos.x = real13;
                            this.lastPos.y = real15;
                            float real16 = vector31.z;
                            this.lastPos.z = real16;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x381500 VA: 0x180381500
        public float GetProgress()
        {
            return this.accumulatedCharge;
        }
        // RVA: 0x43BB80 VA: 0x18043BB80 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(20));
        }
        // RVA: 0x47FCE0 VA: 0x18047FCE0 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.PickupRange);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.attractionAddPerLevel * 100.0f;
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
        // RVA: 0x480730 VA: 0x180480730
        public PassiveAbilityZooma() : base()
        {
            this.chargePerMeter = 0.006f;
            this.checkInterval = 0.5f;
            this.attractionAddPerLevel = 0.02f;
            DamageContainer damageContainer1 = new DamageContainer(1.0f, "Zap");
            this.reuseDc = damageContainer1;
            this.damageSource = "Zap";
        }
    }
}
