using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5552

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public static partial class EnemyTargeting
    {
        public static int currentBufferCount; // static @0x0
        public static Collider[] enemyBuffer; // static @0x8
        public static RaycastHit[] losBuf; // static @0x10
        public static EnemyScanContainer currentBufferContainer; // static @0x18
        public static Dictionary<Type, Collider[]> buffers; // static @0x20
        public static object nullType; // static @0x28
        public static RaycastHit[] raycastBuffer; // static @0x30
        // RVA: 0x41D9C0 VA: 0x18041D9C0
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(EnemyTargeting.Reset);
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
        }
        // RVA: 0x41C0C0 VA: 0x18041C0C0
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(EnemyTargeting.Reset);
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
        }
        // RVA: 0x41DAE0 VA: 0x18041DAE0
        public static void Reset()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
            Dictionary<Type, Collider[]> dictionary21 = EnemyTargeting.buffers;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Clear(); return;
        }
        // RVA: 0x41C560 VA: 0x18041C560
        public static int GetEnemiesInRadiusSafe(object owner, Vector3 pos, float range, out Collider[] buffer)
        {
            int n = GetEnemiesInRadius(pos, range, out Collider[] found);
            Type type = owner != null ? owner.GetType() : (Type)nullType;
            if (!buffers.TryGetValue(type, out buffer)) buffers[type] = buffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
            if (n > 0) Array.Copy(found, buffer, n);
            return n;
        }
        // RVA: 0x41CA60 VA: 0x18041CA60
        public static Enemy GetEnemy(Vector3 position, float range, int projectileIndex, bool useVision, GameObject exceptObject)
        {
            unsafe
            {
                UnityEngine.Collider[] num1 = default;
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    object obj12;
                    if (saveManager1.config == null)
                    {
                        obj12 = saveManager1.config;
                    }
                    else
                    {
                        CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                        if (cfGameSettings1 == null)
                        {
                            obj12 = saveManager1.config;
                        }
                        else
                        {
                            float real1;
                            if (1 != 0)
                            {
                                ConfigSaveFile configSaveFile1 = saveManager1.config;
                                real1 = cfGameSettings1.random_enemy_targeting;
                            }
                            else
                            {
                                float real2 = cfGameSettings1.random_enemy_targeting;
                                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                real1 = real2;
                            }
                            float real3 = (0f > real1) == true ? 0.0f : ((real1) > (1.0f)) == false ? real1 : 1.0f;
                            float real4 = position.z;
                            if (!(projectileIndex > 0))
                            {
                                goto L_18041cd4b;
                            }
                            object obj15 = position.x;
                            if ((real3 >= 1.0f) != false)
                            {
                                goto L_18041cd4d;
                            }
                            if ((real3 > 0f) != false)
                            {
                                goto L_18041cd4f;
                            }
                            object obj16 = position.x;
                            L_18041cb9b:
                            float real5 = position.y;
                            float real6 = position.x;
                            int num2 = EnemyTargeting.GetEnemiesInRadius(new Vector3 { x = real6, y = real5, z = real4 }, range, out num1);
                            goto L_18041cd50;
                            L_18041cd4f:
                            float real7 = position.y;
                            float real8 = position.x;
                            float real9 = position.x;
                            float real10 = position.y;
                            int num3 = EnemyTargeting.GetEnemiesInRadius(new Vector3 { x = real8, y = real7, z = real4 }, range, out num1);
                            float real11 = Mathf.Floor((float)((projectileIndex + 0x1)) * real3);
                            float real12 = Mathf.Floor((float)(projectileIndex) * real3);
                            if (((real11) > (real12)) != false)
                            {
                                goto L_18041cd51;
                            }
                            goto L_18041cd52;
                            L_18041cd51:
                            L_18041cd4a:
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                            real4 = position.z;
                            obj15 = position.x;
                            float real13 = position.x;
                            float real14 = position.y;
                            float real15 = position.x;
                            float real16 = position.y;
                            Enemy enemy1 = EnemyTargeting.GetRandomEnemy(EnemyTargeting.enemyBuffer, EnemyTargeting.currentBufferCount, new Vector3 { x = real13, y = real14, z = real4 }, useVision, exceptObject);
                            Enemy enemy2 = enemy1;
                            return enemy1;
                            L_18041cd52:
                            L_18041cd50:
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                            int num5;
                            Collider[] obj20;
                            if (1 != 0)
                            {
                                obj20 = EnemyTargeting.enemyBuffer;
                                num5 = EnemyTargeting.currentBufferCount;
                            }
                            else
                            {
                                Collider[] colliderArray1 = EnemyTargeting.enemyBuffer;
                                int num6 = EnemyTargeting.currentBufferCount;
                                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                obj20 = colliderArray1;
                                num5 = num6;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                            SaveManager saveManager2 = SaveManager.__field_Instance;
                            if (saveManager2 != null)
                            {
                                if (saveManager2.config == null)
                                {
                                    obj12 = saveManager2.config;
                                }
                                else
                                {
                                    CFGameSettings cfGameSettings2 = saveManager2.config.cfGameSettings;
                                    if (cfGameSettings2 != null)
                                    {
                                        if (saveManager2.config.cfGameSettings.enemy_targeting_mode == 0)
                                        {
                                            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                            real4 = position.z;
                                            obj15 = position.x;
                                            float real17 = position.x;
                                            float real18 = position.y;
                                            float real19 = position.x;
                                            float real20 = position.y;
                                            Enemy enemy3 = EnemyTargeting.GetSmartEnemy(obj20, num5, new Vector3 { x = real17, y = real18, z = real4 }, useVision, exceptObject);
                                            enemy2 = enemy3;
                                        }
                                        else
                                        {
                                            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                            real4 = position.z;
                                            obj15 = position.x;
                                            float real21 = position.x;
                                            float real22 = position.y;
                                            float real23 = position.x;
                                            float real24 = position.y;
                                            Enemy enemy4 = EnemyTargeting.GetClosestEnemy(obj20, num5, new Vector3 { x = real21, y = real22, z = real4 }, useVision, exceptObject);
                                            enemy2 = enemy4;
                                        }
                                        return enemy2;
                                    }
                                }
                            }
                            goto L_18041cd4e;
                            L_18041cd4d:
                            float real25 = position.y;
                            float real26 = position.x;
                            float real27 = position.x;
                            float real28 = position.y;
                            int num7 = EnemyTargeting.GetEnemiesInRadius(new Vector3 { x = real26, y = real25, z = real4 }, range, out num1);
                            goto L_18041cd4a;
                            L_18041cd4e:
                            goto L_18041cd4c;
                            L_18041cd4b:
                            obj15 = position.x;
                            obj16 = position.x;
                            goto L_18041cb9b;
                            L_18041cd4c: ;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x41CDE0 VA: 0x18041CDE0
        public static Enemy GetRandomEnemyInRadius(Vector3 position, float range, bool useVision, GameObject exceptObject)
        {
            unsafe
            {
                UnityEngine.Collider[] num1 = default;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                object obj7 = position.x;
                float real1 = position.z;
                float real2 = position.x;
                float real3 = position.y;
                float real4 = position.x;
                float real5 = position.y;
                int num2 = EnemyTargeting.GetEnemiesInRadius(new Vector3 { x = real2, y = real3, z = real1 }, range, out num1);
                real1 = position.z;
                obj7 = position.x;
                float real6 = position.x;
                float real7 = position.y;
                float real8 = position.x;
                float real9 = position.y;
                Enemy enemy1 = EnemyTargeting.GetRandomEnemy(EnemyTargeting.enemyBuffer, EnemyTargeting.currentBufferCount, new Vector3 { x = real6, y = real7, z = real1 }, useVision, exceptObject);
                return enemy1;
            }
        }
        // RVA: 0x41C7D0 VA: 0x18041C7D0
        public static int GetEnemiesInRadius(Vector3 position, float range, out Collider[] enemies)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                EnemyScanContainer enemyScanContainer1 = EnemyTargeting.currentBufferContainer;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                if (enemyScanContainer1 != null)
                {
                    goto L_18041ca4d;
                }
                L_18041ca4c:
                throw new NullReferenceException();
                L_18041ca4d:
                float real1 = position.z;
                object obj8 = position.x;
                long num1 = 0;
                float real2 = position.x;
                float real3 = position.y;
                float real4 = position.x;
                float real5 = position.y;
                if (!(enemyScanContainer1.IsEqual(new Vector3 { x = real2, y = real3, z = real1 }, MyTime.time, range)))
                {
                    if (GameManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    Collider[] colliderArray1 = EnemyTargeting.enemyBuffer;
                    int num2 = ((int)(GameManager.Instance.whatIsEnemy));
                    RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                    real1 = position.z;
                    obj8 = position.x;
                    num1 = unchecked((long)(((ulong)num1 & 0xffffffff00000000) | (ulong)(uint)(1)));
                    float real6 = position.x;
                    float real7 = position.y;
                    float real8 = position.x;
                    float real9 = position.y;
                    int num4 = Physics.OverlapSphereNonAlloc(new Vector3 { x = real6, y = real7, z = real1 }, range, colliderArray1, num2, (QueryTriggerInteraction)(num1));
                    EnemyTargeting.currentBufferCount = num4;
                    EnemyScanContainer enemyScanContainer2 = EnemyTargeting.currentBufferContainer;
                    if (enemyScanContainer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real10 = position.x;
                    float real11 = position.y;
                    enemyScanContainer2.position.x = real10;
                    enemyScanContainer2.position.y = real11;
                    float real12 = MyTime.time;
                    enemyScanContainer2.time = real12;
                    float real13 = position.z;
                    enemyScanContainer2.position.z = real13;
                    enemyScanContainer2.range = range;
                    var obj14 = position.x;
                }
                Collider[] colliderArray2 = EnemyTargeting.enemyBuffer;
                enemies = colliderArray2;
                int num5 = EnemyTargeting.currentBufferCount == 0 ? 0 : EnemyTargeting.currentBufferCount;
                return num5;
            }
        }
        // RVA: 0x41D850 VA: 0x18041D850
        public static Enemy GetTargetedEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    if (saveManager1.config == null)
                    {
                        var obj2 = saveManager1.config;
                    }
                    else
                    {
                        CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                        if (cfGameSettings1 != null)
                        {
                            float real1;
                            object obj5;
                            int num1 = saveManager1.config.cfGameSettings.enemy_targeting_mode;
                            if (num1 == 0)
                            {
                                RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                                real1 = pos.z;
                                obj5 = pos.x;
                                float real2 = pos.x;
                                float real3 = pos.y;
                                float real4 = pos.x;
                                float real5 = pos.y;
                                Enemy enemy1 = EnemyTargeting.GetSmartEnemy(colliders, count, new Vector3 { x = real2, y = real3, z = real1 }, useVision, exceptObject);
                                return enemy1;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                            real1 = pos.z;
                            obj5 = pos.x;
                            float real6 = pos.x;
                            float real7 = pos.y;
                            float real8 = pos.x;
                            float real9 = pos.y;
                            Enemy enemy2 = EnemyTargeting.GetClosestEnemy(colliders, count, new Vector3 { x = real6, y = real7, z = real1 }, useVision, exceptObject);
                            return enemy2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x41D200 VA: 0x18041D200
        public static Enemy GetSmartEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (count <= 0) return null;
            Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward.normalized;
            Enemy best = null;
            float bestScore = float.NegativeInfinity;
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[i], exceptObject, out Enemy e)) continue;
                Vector3 d = e.GetCenterPosition() - pos;
                if (d.sqrMagnitude < 0.001f) continue;
                float dist = d.magnitude;
                float dot = Mathf.Max(0f, Vector3.Dot(forward, d / dist));
                float score = dot * 0.2f + 1f / (dist + 1f) + (dot < 0.2f && dist < 6f ? 2f : 0f) + (e.IsBoss() ? 0.5f : 0f);
                if (score <= bestScore || useVision && Blocked(pos, d, dist)) continue;
                best = e;
                bestScore = score;
            }
            return best;
        }
        // RVA: 0x41C1E0 VA: 0x18041C1E0
        public static Enemy GetClosestEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            Enemy best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[i], exceptObject, out Enemy e)) continue;
                Vector3 d = e.GetCenterPosition() - pos;
                float sqr = d.sqrMagnitude;
                if (sqr >= bestSqr) continue;
                if (useVision)
                {
                    float dist = Mathf.Sqrt(sqr);
                    if (dist < 0.001f || Blocked(pos, d, dist)) continue;
                }
                best = e;
                bestSqr = sqr;
            }
            return best;
        }
        // RVA: 0x41CEC0 VA: 0x18041CEC0
        public static Enemy GetRandomEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (count <= 0) return null;
            int start = UnityEngine.Random.Range(0, count);
            for (int i = 0; i < count; i++)
            {
                if (!Usable(colliders[(i + start) % count], exceptObject, out Enemy e)) continue;
                if (!useVision) return e;
                Vector3 d = e.GetCenterPosition() - pos;
                float dist = d.magnitude;
                if (dist >= 0.001f && !Blocked(pos, d, dist)) return e;
            }
            return null;
        }
        // RVA: 0x41DB60 VA: 0x18041DB60
        public static bool ShouldPickRandom(int idx, float ratio)
        {
            float real1 = (0f > ratio) == true ? 0f : ((ratio) > (1.0f)) == false ? ratio : 1.0f;
            if (idx <= 0)
            {
                return false;
            }
            if (((real1) >= (1.0f)) == false)
            {
                if ((real1 > 0f) == true)
                {
                    float real2 = Mathf.Floor((float)((idx + 0x1)) * real1);
                    float real3 = Mathf.Floor((float)(idx) * real1);
                    return (real2 > real3) == true;
                }
                return false;
            }
            return true;
        }
        // RVA: 0x41DC00 VA: 0x18041DC00
        static EnemyTargeting()
        {
            enemyBuffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
            losBuf = new RaycastHit[1];
            currentBufferContainer = (EnemyScanContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(EnemyScanContainer));
            currentBufferContainer.position = Vector3.one * -9999f;
            currentBufferContainer.time = -9999f;
            currentBufferContainer.range = -1f;
            buffers = new Dictionary<Type, Collider[]>();
            nullType = typeof(int);
            raycastBuffer = new RaycastHit[1];
        }
    }
}
