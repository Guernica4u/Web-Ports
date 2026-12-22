using Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System.Linq;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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
            GameManager.A_RunStarted += Reset;
        }
        // RVA: 0x41C0C0 VA: 0x18041C0C0
        public static void Cleanup()
        {
            GameManager.A_RunStarted -= Reset;
        }
        // RVA: 0x41DAE0 VA: 0x18041DAE0
        public static void Reset()
        {
            buffers.Clear();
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
            float ratio = Mathf.Clamp01(SaveManager.__field_Instance.config.cfGameSettings.random_enemy_targeting);

            if (projectileIndex > 0)
            {
                if (ratio >= 1f)
                {
                    GetEnemiesInRadius(position, range, out Collider[] _);
                    return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
                }
                if (ratio > 0f)
                {
                    GetEnemiesInRadius(position, range, out Collider[] _);
                    if (Mathf.Floor((projectileIndex + 1) * ratio) > Mathf.Floor(projectileIndex * ratio))
                    {
                        return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
                    }
                }
                else
                {
                    GetEnemiesInRadius(position, range, out Collider[] _);
                }
            }
            else
            {
                GetEnemiesInRadius(position, range, out Collider[] _);
            }

            if (SaveManager.__field_Instance.config.cfGameSettings.enemy_targeting_mode == 0)
            {
                return GetSmartEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
            }
            return GetClosestEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
        }
        // RVA: 0x41CDE0 VA: 0x18041CDE0
        public static Enemy GetRandomEnemyInRadius(Vector3 position, float range, bool useVision, GameObject exceptObject)
        {
            GetEnemiesInRadius(position, range, out Collider[] _);
            return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
        }
        // RVA: 0x41C7D0 VA: 0x18041C7D0
        public static int GetEnemiesInRadius(Vector3 position, float range, out Collider[] enemies)
        {
            EnemyScanContainer container = currentBufferContainer;
            if (!container.IsEqual(position, MyTime.time, range))
            {
                currentBufferCount = Physics.OverlapSphereNonAlloc(position, range, enemyBuffer,
                    GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
                container.position = position;
                container.time = MyTime.time;
                container.range = range;
            }
            enemies = enemyBuffer;
            return currentBufferCount;
        }
        // RVA: 0x41D850 VA: 0x18041D850
        public static Enemy GetTargetedEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (SaveManager.__field_Instance.config.cfGameSettings.enemy_targeting_mode == 0)
            {
                return GetSmartEnemy(colliders, count, pos, useVision, exceptObject);
            }
            return GetClosestEnemy(colliders, count, pos, useVision, exceptObject);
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
