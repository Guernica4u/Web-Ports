using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5709

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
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

    public partial class PassiveAbilityPlague : PassiveAbility
    {
        [global::System.NonSerialized] public int levelsPerStack = 5; // 0x18
        [global::System.NonSerialized] public float radius; // 0x1c
        [global::System.NonSerialized] public float maxRadius; // 0x20
        [global::System.NonSerialized] public float radiusPerLevel; // 0x24
        [global::System.NonSerialized] public float duration; // 0x28
        [global::System.NonSerialized] public float poisonDamagePerLevel; // 0x2c
        // RVA: 0x47B4D0 VA: 0x18047B4D0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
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
        // RVA: 0x47B0B0 VA: 0x18047B0B0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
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
        // RVA: 0x47B730 VA: 0x18047B730
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (enemy == null) throw new NullReferenceException();
            if (enemy.debuffs == null) throw new NullReferenceException();
            if (!enemy.debuffs.ContainsKey(EDebuff.Poison)) return;
            int level = MyPlayer.Instance.inventory.GetCharacterLevel();
            int stacks = (int)Math.Floor((float)level / (float)this.levelsPerStack) + 1;
            Vector3 center = enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius * PlayerStats.GetStat(EStat.SizeMultiplier), out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                if (target == null) throw new NullReferenceException();
                target.AddDebuff(EDebuff.Poison, null, this.duration, stacks);
            }
            GameObject fx = PoolManager.Instance.poisonPool.Get();
            if (fx != null)
            {
                fx.transform.position = enemy.GetCenterPosition();
                fx.transform.localScale = Vector3.one * 2f * PlayerStats.GetStat(EStat.SizeMultiplier);
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Tick()
        {
        }
        // RVA: 0x47BB70 VA: 0x18047BB70
        public void OnLevelup(int level)
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(level) * this.poisonDamagePerLevel;
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.PoisonDamageMultiplier;
            statModifier1.modification = real1;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x47B4C0 VA: 0x18047B4C0 Slot: 7
        public override EPassive GetPassiveType()
        {
            return unchecked((EPassive)(12));
        }
        // RVA: 0x47B310 VA: 0x18047B310 Slot: 8
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                string text1 = EnumUtility.EnumToReadable(EStat.PoisonDamageMultiplier);
                string text2 = text1 ?? "";
                if (dictionary21 != null)
                {
                    dictionary21.Add("stat1", text2);
                    float real1 = this.poisonDamagePerLevel * 100.0f;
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
        // RVA: 0x47BC00 VA: 0x18047BC00
        public PassiveAbilityPlague() : base()
        {
            this.radius = 4.0f;
            this.maxRadius = 12.0f;
            this.radiusPerLevel = 0.05f;
            this.duration = 4.0f;
            this.poisonDamagePerLevel = 0.01f;
        }
    }
}
