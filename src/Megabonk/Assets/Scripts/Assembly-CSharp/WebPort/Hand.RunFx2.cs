using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Actors.Enemies
{
    public partial class Enemy
    {
        // iterator state machine for Despawn: the enemy drops below the floor (meshHeight * 1.25),
        // waits one frame, then restores its transform and releases itself back to the pool.
        public sealed partial class _Despawn_d__111
        {

            private bool StepDespawn(Enemy enemy)
            {
                if (this._time_5__2 >= 1f)
                {
                    enemy.state = EEnemyState.Default;
                    enemy.renderer.transform.localPosition = new Vector3(this._localPos_5__4.x, this._localPos_5__4.y, this._localPos_5__4.z);
                    enemy.collider.enabled = true;
                    enemy.enemyMovement.StartMovement();
                    enemy.ReleaseToPool();
                    return false;
                }

                this._time_5__2 += MyTime.deltaTime / enemy.teleportTime;
                float height = this._desiredHeight_5__3 * Mathf.Clamp01(Easing.InOutQuad(this._time_5__2));
                enemy.renderer.transform.localPosition = this._localPos_5__4 + Vector3.up * height;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
        }

        // iterator state machine for StartTeleporting: sink into the floor (phase 1), jump to toPosition
        // and spawn the arrival fx, then rise back out of the floor (phase 2).
        public sealed partial class _StartTeleporting_d__110
        {

            private bool SinkStep(Enemy enemy)
            {
                if (this._time_5__2 >= 1f)
                {
                    this.Arrive(enemy);
                    return this.RiseStep(enemy);
                }
                this._time_5__2 += MyTime.deltaTime / enemy.teleportTime;
                float height = this._desiredHeight_5__3 * Mathf.Clamp01(Easing.InOutQuad(this._time_5__2));
                enemy.renderer.transform.localPosition = this._localPos_5__4 + Vector3.up * height;
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }

            private void Arrive(Enemy enemy)
            {
                enemy.transform.position = this.toPosition;
                enemy.renderer.transform.localPosition = this._localPos_5__4 + Vector3.up * this._desiredHeight_5__3;
                Vector3 dir = enemy.__field_target.transform.position - enemy.transform.position;
                enemy.transform.rotation = Quaternion.LookRotation(VectorExtensions.XZVector(dir));
                enemy.enemyMovement.SetDesiredRotation(enemy.__field_target.transform.position);
                GameObject fx = PoolManager.Instance.enemySpawnFxPool.Get();
                if (fx != null) fx.GetComponent<EnemySpawnParticles>().Set(enemy);
                this._time_5__2 = 0f;
            }

            private bool RiseStep(Enemy enemy)
            {
                if (this._time_5__2 >= 1f)
                {
                    enemy.state = EEnemyState.Default;
                    enemy.renderer.transform.localPosition = new Vector3(this._localPos_5__4.x, this._localPos_5__4.y, this._localPos_5__4.z);
                    enemy.collider.enabled = true;
                    if (!MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
                        enemy.enemyMovement.StartMovement();
                    return false;
                }
                this._time_5__2 += MyTime.deltaTime / enemy.teleportTime;
                float t = Mathf.Clamp01(Easing.InOutQuad(this._time_5__2));
                float height = this._desiredHeight_5__3 * (1f - t);
                enemy.renderer.transform.localPosition = this._localPos_5__4 + Vector3.up * height;
                this.__2__current = null;
                this.__1__state = 2;
                return true;
            }
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{
    public partial class PowerupConstants
    {
    }
}

namespace Inventory__Items__Pickups.Pickups
{
    public partial class XpVisuals
    {
    }
}

namespace Assets.Scripts.Game.Combat
{
    public partial class DamageUtility
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public static partial class ItemUtility
    {
    }
}
