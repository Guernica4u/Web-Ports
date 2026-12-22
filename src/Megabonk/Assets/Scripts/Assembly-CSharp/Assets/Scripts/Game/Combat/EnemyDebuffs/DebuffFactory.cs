using UnityEngine;
using Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5768

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public static partial class DebuffFactory
    {
        public static Dictionary<EDebuff, ObjectPool<EnemyDebuff>> debuffPools; // static @0x0
        public static int created; // static @0x8
        public static int returned; // static @0xc
        public static int getted; // static @0x10
        // RVA: 0x4A79C0 VA: 0x1804A79C0
        public static void Init()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(DebuffFactory.Reset);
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
        }
        // RVA: 0x4A6E30 VA: 0x1804A6E30
        public static void Cleanup()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(DebuffFactory.Reset);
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
        }
        // RVA: 0x4A7B00 VA: 0x1804A7B00
        public static void Reset()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
            Dictionary<EDebuff, ObjectPool<EnemyDebuff>> dictionary21 = DebuffFactory.debuffPools;
            if (dictionary21 != null)
            {
                var obj2 = (dictionary21.Values);
                if (obj2 != null)
                {
                    long num1;
                    var __e3478_0 = dictionary21.Values.GetEnumerator();
                    ;
                    ;
                    num1 = 0;
                    object obj7 = null;
                    try
                    {
                        while (true)
                        {
                            if (!((bool)__e3478_0.MoveNext()))
                            {
                                break;
                            }
                            if (__e3478_0.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            __e3478_0.Current.Clear();
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        object obj8 = null;
                        throw;
                    }
                    object obj9 = null;
                    RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
                    Dictionary<EDebuff, ObjectPool<EnemyDebuff>> dictionary22 = DebuffFactory.debuffPools;
                    if (dictionary22 != null)
                    {
                        dictionary22.Clear();
                        return;
                    }
                }
            }
            throw new NullReferenceException();
            L_1804a7ca3:
            throw new NullReferenceException();
        }
        // RVA: 0x4A7530 VA: 0x1804A7530
        public static EnemyDebuff GetDebuff(EDebuff eDebuff, Enemy enemy, DamageContainer dc, float duration, int stacks)
        {
            if (!DebuffFactory.debuffPools.ContainsKey(eDebuff))
            {
                DebuffFactory.debuffPools.Add(eDebuff, DebuffFactory.CreatePool(eDebuff, EnemyManager.maxNumEnemiesPooled * 2));
            }
            EnemyDebuff enemyDebuff = DebuffFactory.debuffPools[eDebuff].Get();
            if (enemyDebuff == null)
            {
                MyLogger.LogError("Failed to get debuff, maybe pool limit reached: " + eDebuff.ToString());
                return null;
            }
            enemyDebuff.Set(enemy, dc, duration, stacks);
            return enemyDebuff;
        }
        // RVA: 0x4A72A0 VA: 0x1804A72A0
        public static ObjectPool<EnemyDebuff> CreatePool(EDebuff eDebuff, int maxObjects)
        {
            DebuffFactory.__c__DisplayClass5_0 obj1 = new DebuffFactory.__c__DisplayClass5_0();
            if (obj1 == null)
            {
                throw new NullReferenceException();
            }
            obj1.eDebuff = eDebuff;
            obj1.maxObjects = maxObjects;
            obj1.newPool = null;
            Func<EnemyDebuff> func11 = new Func<EnemyDebuff>(obj1._CreatePool_b__0);
            Action<EnemyDebuff> action11 = new Action<EnemyDebuff>(DebuffFactory.OnTakeFromPool);
            Action<EnemyDebuff> action12 = new Action<EnemyDebuff>(DebuffFactory.OnReturnedToPool);
            Action<EnemyDebuff> action13 = new Action<EnemyDebuff>(DebuffFactory.OnDestroyPoolObject);
            int num1 = obj1.maxObjects;
            ObjectPool<EnemyDebuff> objectPool11 = new ObjectPool<EnemyDebuff>(func11, action11, action12, action13, true, num1, num1);
            obj1.newPool = objectPool11;
            return obj1.newPool;
        }
        // RVA: 0x4A74A0 VA: 0x1804A74A0
        public static EnemyDebuff CreatePooledItem(EDebuff eDebuff, ObjectPool<EnemyDebuff> pool, int maxSize)
        {
            unsafe
            {
                if (pool == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = pool.CountAll;
                if (num1 >= maxSize)
                {
                    return null;
                }
                RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
                return DebuffFactory.CreateDebuff(eDebuff); /* tail */
            }
        }
        // RVA: 0x4A7CB0 VA: 0x1804A7CB0
        public static void ReturnDebuff(EDebuff eDebuff, EnemyDebuff enemyDebuff)
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
            Dictionary<EDebuff, ObjectPool<EnemyDebuff>> dictionary21 = DebuffFactory.debuffPools;
            if (dictionary21 != null)
            {
                var obj4 = dictionary21[eDebuff];
                if (obj4 != null)
                {
                    obj4.Release(enemyDebuff); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A6F50 VA: 0x1804A6F50
        public static EnemyDebuff CreateDebuff(EDebuff eDebuff)
        {
            switch (eDebuff)
            {
                case EDebuff.Poison: return new DebuffPoison();
                case EDebuff.Freeze: return new DebuffIce();
                case EDebuff.Burn: return new DebuffFire();
                case EDebuff.Stun: return new DebuffStun();
                case EDebuff.Echo: return new DebuffEcho();
                case EDebuff.Bloodmark: return new DebuffBloodmark();
                default:
                    throw new Exception("Debuff factory not implemented for: " + eDebuff.ToString());
            }
        }
        // RVA: 0x4A7AE0 VA: 0x1804A7AE0
        public static void OnTakeFromPool(EnemyDebuff obj)
        {
            if (obj == null)
            {
                return;
            }
            obj.__field_ticksLeft = 0;
            obj.OnResetState();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnReturnedToPool(EnemyDebuff obj)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnDestroyPoolObject(EnemyDebuff obj)
        {
        }
        // RVA: 0x4A7D60 VA: 0x1804A7D60
        static DebuffFactory()
        {
            Dictionary<EDebuff, ObjectPool<EnemyDebuff>> dictionary21 = new Dictionary<EDebuff, ObjectPool<EnemyDebuff>>();
            DebuffFactory.debuffPools = dictionary21;
        }

        public sealed partial class __c__DisplayClass5_0
        {
            public EDebuff eDebuff; // 0x10
            public ObjectPool<EnemyDebuff> newPool; // 0x18
            public int maxObjects; // 0x20
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass5_0() : base()
            {
            }
            // RVA: 0x4BE730 VA: 0x1804BE730
            public EnemyDebuff _CreatePool_b__0()
            {
                unsafe
                {
                    int num1 = this.maxObjects;
                    ObjectPool<EnemyDebuff> objectPool11 = this.newPool;
                    EDebuff eDebuff1 = this.eDebuff;
                    RuntimeHelpers.RunClassConstructor(typeof(DebuffFactory).TypeHandle);
                    if (objectPool11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num2 = objectPool11.CountAll;
                    if (num2 >= num1)
                    {
                        return null;
                    }
                    return DebuffFactory.CreateDebuff(eDebuff1); /* tail */
                }
            }
        }
    }
}
