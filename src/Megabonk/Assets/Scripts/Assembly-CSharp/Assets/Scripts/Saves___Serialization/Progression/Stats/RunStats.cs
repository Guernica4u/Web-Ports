using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5497

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    public static partial class RunStats
    {
        public static Dictionary<string, float> stats; // static @0x0
        public static Dictionary<string, DamageSource> damageSources; // static @0x8
        public static List<MyAchievement> achievements; // static @0x10
        public static Action<string, float> A_StatChange; // static @0x18
        // RVA: 0x4116F0 VA: 0x1804116F0
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(RunStats.OnNewRun);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(RunStats.OnEnemyDamaged);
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
        }
        // RVA: 0x411350 VA: 0x180411350
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(RunStats.OnNewRun);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(RunStats.OnEnemyDamaged);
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
        }
        // RVA: 0x411AE0 VA: 0x180411AE0
        public static void OnNewRun()
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            Dictionary<string, float> dictionary21 = new Dictionary<string, float>();
            RunStats.stats = dictionary21;
            Dictionary<string, DamageSource> dictionary22 = new Dictionary<string, DamageSource>(64);
            RunStats.damageSources = dictionary22;
            List<MyAchievement> list11 = new List<MyAchievement>();
            RunStats.achievements = list11;
            if (1 != 0)
            {
                Enemy.deaths = 0;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Enemy.deaths = 0;
        }
        // RVA: 0x411CC0 VA: 0x180411CC0
        public static void Reset()
        {
            Dictionary<string, float> dictionary21 = new Dictionary<string, float>();
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            RunStats.stats = dictionary21;
            Dictionary<string, DamageSource> dictionary22 = new Dictionary<string, DamageSource>(64);
            RunStats.damageSources = dictionary22;
            List<MyAchievement> list11 = new List<MyAchievement>();
            RunStats.achievements = list11;
            if (1 != 0)
            {
                Enemy.deaths = 0;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Enemy.deaths = 0;
        }
        // RVA: 0x411120 VA: 0x180411120
        public static void AddValue(EMyStat stat, int value)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            string text1 = TrackStats.GetStatString(stat);
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            RunStats.AddValue(text1, value); return;
        }
        // RVA: 0x411590 VA: 0x180411590
        public static int GetStat(EMyStat stat)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            string text1 = TrackStats.GetStatString(stat);
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            return RunStats.GetStat(text1); /* tail */
        }
        // RVA: 0x4111B0 VA: 0x1804111B0
        public static void AddValue(string stat, int value)
        {
            if (!RunStats.stats.TryGetValue(stat, out float num))
            {
                num = 0f;
                RunStats.stats.Add(stat, num);
            }
            num += value;
            RunStats.stats[stat] = num;
            Action<string, float> action = RunStats.A_StatChange;
            if (action != null) action(stat, num);
        }
        // RVA: 0x411610 VA: 0x180411610
        public static int GetStat(string stat)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            Dictionary<string, float> dictionary21 = RunStats.stats;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(stat)))
                {
                    return 0;
                }
                Dictionary<string, float> dictionary22 = RunStats.stats;
                if (dictionary22 != null)
                {
                    float real1 = dictionary22[stat];
                    return Mathf.RoundToInt(real1); /* tail */
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x411050 VA: 0x180411050
        public static void AddAchievement(MyAchievement achievement)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            List<MyAchievement> list11 = RunStats.achievements;
            if (list11 != null)
            {
                object obj2 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    object[] objectArray1 = global::WebPort.Raw.L(list11)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num2] = achievement;
                        return;
                    }
                    list11.Add(achievement); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x411930 VA: 0x180411930
        public static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            if (!RunStats.damageSources.TryGetValue(dc.damageSource, out DamageSource damageSource))
            {
                damageSource = new DamageSource(dc.damageSource, MyTime.time);
                RunStats.damageSources.Add(dc.damageSource, damageSource);
            }
            damageSource.damage += dc.damage;
        }
        // RVA: 0x411E70 VA: 0x180411E70
        static RunStats()
        {
            Dictionary<string, float> dictionary21 = new Dictionary<string, float>();
            RunStats.stats = dictionary21;
            Dictionary<string, DamageSource> dictionary22 = new Dictionary<string, DamageSource>(64);
            RunStats.damageSources = dictionary22;
            List<MyAchievement> list11 = new List<MyAchievement>();
            RunStats.achievements = list11;
        }
    }
}
