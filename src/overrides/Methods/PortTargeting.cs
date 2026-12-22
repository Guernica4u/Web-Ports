using System;
using System.Collections.Generic;
using Actors.Enemies;
using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost constants and branches were read from the machine code.
// GetClosestEnemy / GetSmartEnemy / GetRandomEnemy / GetEnemiesInRadiusSafe / the static ctor already
// live in Core4.cs, so they are not repeated here.
namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public static partial class EnemyTargeting
    {
        public static void Init()
        {
            GameManager.A_RunStarted += Reset;
        }

        public static void Cleanup()
        {
            GameManager.A_RunStarted -= Reset;
        }

        public static void Reset()
        {
            buffers.Clear();
        }

        // The native code clamps the configured ratio to [0,1], then for projectiles decides between the
        // random pick and the normal (smart/closest) pick. With projectileIndex > 0 and a ratio strictly
        // between 0 and 1 it picks randomly only when floor((idx+1)*ratio) > floor(idx*ratio); at ratio >= 1
        // it always picks randomly, and at ratio <= 0 it never does.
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

        public static Enemy GetRandomEnemyInRadius(Vector3 position, float range, bool useVision, GameObject exceptObject)
        {
            GetEnemiesInRadius(position, range, out Collider[] _);
            return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
        }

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

        public static Enemy GetTargetedEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
        {
            if (SaveManager.__field_Instance.config.cfGameSettings.enemy_targeting_mode == 0)
            {
                return GetSmartEnemy(colliders, count, pos, useVision, exceptObject);
            }
            return GetClosestEnemy(colliders, count, pos, useVision, exceptObject);
        }
    }
}
