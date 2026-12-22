using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5698

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{

    public partial class PassiveAbilityBullseye : PassiveAbility
    {
        [global::System.NonSerialized] public float critDamagePerLevel; // 0x18
        public const int MAX_MARKERS = 20;
        [global::System.NonSerialized] public float markDuration; // 0x1c
        [global::System.NonSerialized] public float markCooldown; // 0x20
        [global::System.NonSerialized] public float markReadyAtTime; // 0x24
        [global::System.NonSerialized] public float explosionRadius; // 0x28
        [global::System.NonSerialized] public float maxExplosionRadius; // 0x2c
        [global::System.NonSerialized] public float explosionDamage; // 0x30
        public static float minCooldown; // static @0x0
        public static float maxCooldown; // static @0x4
        [global::System.NonSerialized] public float cooldownReductionPerLevel; // 0x34
        public static Dictionary<Enemy, float> markedEnemies; // static @0x8
        public static string damageSource; // static @0x10
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x38
        [global::System.NonSerialized] public bool isExplosionDamage; // 0x40
        // RVA: 0x4747B0 VA: 0x1804747B0 Slot: 4
        public override void Init()
        {
            this.Reset();
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate2 = Delegate.Combine(action21, action22);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action<Enemy> action11 = Enemy.A_EnemySpawned;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemySpawned);
            Delegate delegate3 = Delegate.Combine(action11, action12);
            if (delegate3 != null)
            {
                Action<Enemy> action13 = delegate3 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemySpawned = action13;
                Action<Enemy> action14 = delegate3 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemySpawned = null;
            }
            Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
            Delegate delegate4 = Delegate.Combine(action15, action16);
            if (delegate4 != null)
            {
                Action<Enemy> action17 = delegate4 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action17;
                Action<Enemy> action18 = delegate4 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action19 = PlayerXp.A_LevelUp;
            Action<int> action110 = new Action<int>(this.OnLevelup);
            Delegate delegate5 = Delegate.Combine(action19, action110);
            if (delegate5 != null)
            {
                Action<int> action111 = delegate5 as Action<int>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action111;
                Action<int> action112 = delegate5 as Action<int>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x4740B0 VA: 0x1804740B0 Slot: 5
        public override void Cleanup()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(this.OnStageStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate2 = Delegate.Remove(action21, action22);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate2 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate2 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action<Enemy> action11 = Enemy.A_EnemySpawned;
            Action<Enemy> action12 = new Action<Enemy>(this.OnEnemySpawned);
            Delegate delegate3 = Delegate.Remove(action11, action12);
            if (delegate3 != null)
            {
                Action<Enemy> action13 = delegate3 as Action<Enemy>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemySpawned = action13;
                Action<Enemy> action14 = delegate3 as Action<Enemy>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemySpawned = null;
            }
            Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
            Delegate delegate4 = Delegate.Remove(action15, action16);
            if (delegate4 != null)
            {
                Action<Enemy> action17 = delegate4 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action17;
                Action<Enemy> action18 = delegate4 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action19 = PlayerXp.A_LevelUp;
            Action<int> action110 = new Action<int>(this.OnLevelup);
            Delegate delegate5 = Delegate.Remove(action19, action110);
            if (delegate5 != null)
            {
                Action<int> action111 = delegate5 as Action<int>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action111;
                Action<int> action112 = delegate5 as Action<int>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
        }
        // RVA: 0x475890 VA: 0x180475890
        public void OnLevelup(int level)
        {
            float real4;
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityBullseye).TypeHandle);
            float real1 = (float)(level) * this.cooldownReductionPerLevel;
            float real2 = PassiveAbilityBullseye.maxCooldown - real1;
            float real3 = PassiveAbilityBullseye.minCooldown;
            if ((real3 > real2) == true)
            {
                real4 = real3;
            }
            else
            {
                float real5 = PassiveAbilityBullseye.maxCooldown;
                real4 = ((real2) > (real5)) == false ? real2 : real5;
            }
            this.markCooldown = real4;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real6 = (float)(level) * this.critDamagePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.CritDamage;
            statModifier1.modification = real6;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x475990 VA: 0x180475990
        public void OnStageStarted()
        {
            this.Reset(); return;
        }
        // RVA: 0x4755D0 VA: 0x1804755D0
        public void OnEnemySpawned(Enemy enemy)
        {
            if (PassiveAbilityBullseye.markedEnemies == null) return;
            if (MyTime.time < this.markReadyAtTime) return;
            GameObject markerObject = PoolManager.Instance.bullseyePool.Get();
            if (markerObject == null) return;
            PassiveAbilityBullseye.markedEnemies.Add(enemy, MyTime.time + this.markDuration);
            this.markReadyAtTime = MyTime.time + this.markCooldown;
            BullseyeMarker marker = markerObject.GetComponent<BullseyeMarker>();
            marker.gameObject.SetActive(true);
            marker.markedEnemy = enemy;
            marker.doneAtTime = this.markDuration + MyTime.time;
        }
        // RVA: 0x474EA0 VA: 0x180474EA0
        public void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            if (enemy == null) return;
            if (dc == null) return;
            if (dc.enemy == null) return;
            if (this.isExplosionDamage) return;
            if (PassiveAbilityBullseye.markedEnemies == null) throw new NullReferenceException();
            if (!PassiveAbilityBullseye.markedEnemies.ContainsKey(enemy)) return;
            if (PassiveAbilityBullseye.markedEnemies[enemy] <= MyTime.time) return;
            PassiveAbilityBullseye.markedEnemies.Remove(enemy);
            float radius = ((PlayerStats.GetStat(EStat.SizeMultiplier) - 1f) * 0.5f + 1f) * this.explosionRadius;
            float finalRadius = this.maxExplosionRadius > radius ? radius : this.maxExplosionRadius;
            this.isExplosionDamage = true;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, finalRadius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                this.reuseDc.Reuse(0f, PassiveAbilityBullseye.damageSource);
                this.reuseDc.damage = this.explosionDamage * dc.damage;
                this.reuseDc.enemy = target;
                target.DamageFromPlayerOther(this.reuseDc);
            }
            this.isExplosionDamage = false;
            GameObject explosion = PoolManager.Instance.explosionPool.Get();
            if (explosion != null)
            {
                explosion.SetActive(true);
                explosion.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
                explosion.transform.localScale = Vector3.one * finalRadius;
            }
            AudioManager.Instance.Bullseye();
        }
        // RVA: 0x4754E0 VA: 0x1804754E0
        public void OnEnemyReleasedFromPool(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityBullseye).TypeHandle);
            if (PassiveAbilityBullseye.markedEnemies == null)
            {
                return;
            }
            Dictionary<Enemy, float> dictionary21 = PassiveAbilityBullseye.markedEnemies;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(enemy)))
                {
                    return;
                }
                Dictionary<Enemy, float> dictionary22 = PassiveAbilityBullseye.markedEnemies;
                if (dictionary22 != null)
                {
                    dictionary22.Remove(enemy); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4759A0 VA: 0x1804759A0
        public void Reset()
        {
            PassiveAbilityBullseye.markedEnemies = new Dictionary<Enemy, float>();
            this.markReadyAtTime = MyTime.time + this.markCooldown;
        }
        // RVA: 0x474D00 VA: 0x180474D00
        public static bool IsMarkedEnemy(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityBullseye).TypeHandle);
            if (PassiveAbilityBullseye.markedEnemies == null)
            {
                return false;
            }
            Dictionary<Enemy, float> dictionary21 = PassiveAbilityBullseye.markedEnemies;
            if (dictionary21 != null)
            {
                int num1 = dictionary21.Count;
                if (num1 <= 0)
                {
                    return false;
                }
                Dictionary<Enemy, float> dictionary22 = PassiveAbilityBullseye.markedEnemies;
                if (dictionary22 != null)
                {
                    if (!(dictionary22.ContainsKey(enemy)))
                    {
                        return false;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real1 = MyTime.time;
                    Dictionary<Enemy, float> dictionary23 = PassiveAbilityBullseye.markedEnemies;
                    if (dictionary23 != null)
                    {
                        float real2 = dictionary23[enemy];
                        return (real2 > real1) == true;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 7
        public override EPassive GetPassiveType()
        {
            return 0;
        }
        // RVA: 0x474600 VA: 0x180474600 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.CritDamage);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.critDamagePerLevel * 100.0f;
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
        // RVA: 0x475B20 VA: 0x180475B20
        public PassiveAbilityBullseye() : base()
        {
            this.critDamagePerLevel = 0.01f;
            this.markDuration = 30.0f;
            this.markCooldown = 5.0f;
            this.explosionRadius = 10.0f;
            this.maxExplosionRadius = 40.0f;
            this.explosionDamage = 1.0f;
            this.cooldownReductionPerLevel = 0.04f;
            Type type1 = typeof(EWeapon);
            string text1 = (EWeapon.Sniper).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.reuseDc = damageContainer1;
        }
        // RVA: 0x475A90 VA: 0x180475A90
        static PassiveAbilityBullseye()
        {
            PassiveAbilityBullseye.minCooldown = 0.75f;
            PassiveAbilityBullseye.maxCooldown = 5.0f;
            PassiveAbilityBullseye.damageSource = "Bullseye";
        }
    }
}
