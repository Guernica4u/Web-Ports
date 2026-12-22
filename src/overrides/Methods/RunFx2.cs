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
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 1)
                {
                    this.__1__state = -1;
                    return this.StepDespawn(this.__4__this);
                }
                if (state != 0) return false;

                this.__1__state = -1;
                Enemy enemy = this.__4__this;
                if (enemy.state == EEnemyState.Teleporting || enemy.__field_hp <= 0f) return false;

                enemy.collider.enabled = false;
                enemy.enemyMovement.StopMovement();
                enemy.state = EEnemyState.Teleporting;
                this._time_5__2 = 0f;
                this._desiredHeight_5__3 = -(enemy.__field_meshHeight * 1.25f);
                Vector3 lp = enemy.renderer.transform.localPosition;
                this._localPos_5__4 = new Vector3(lp.x, lp.y, lp.z);
                GameObject fx = PoolManager.Instance.enemySpawnFxPool.Get();
                if (fx != null) fx.GetComponent<EnemySpawnParticles>().Set(enemy);

                return this.StepDespawn(enemy);
            }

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
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    Enemy enemy = this.__4__this;
                    if (enemy.state == EEnemyState.Teleporting) return false;

                    enemy.collider.enabled = false;
                    enemy.enemyMovement.StopMovement();
                    enemy.state = EEnemyState.Teleporting;
                    this._time_5__2 = 0f;
                    this._desiredHeight_5__3 = -(enemy.__field_meshHeight * 1.25f);
                    Vector3 lp = enemy.renderer.transform.localPosition;
                    this._localPos_5__4 = new Vector3(lp.x, lp.y, lp.z);

                    if (!this.skipStart) return this.SinkStep(enemy);

                    this.Arrive(enemy);
                    return this.RiseStep(enemy);
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    return this.SinkStep(this.__4__this);
                }
                if (state == 2)
                {
                    this.__1__state = -1;
                    return this.RiseStep(this.__4__this);
                }
                return false;
            }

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
        public static float GetTime(EStatusEffect statusEffect)
        {
            if (statusEffect == EStatusEffect.Haste)
                return PlayerStats.GetStat(EStat.PowerupBoostMultiplier) * 20f;
            if (statusEffect == EStatusEffect.Rage || statusEffect == EStatusEffect.Shield)
                return PlayerStats.GetStat(EStat.PowerupBoostMultiplier) * 15f;
            throw new Exception("No time defined for status effect: " + statusEffect.ToString());
        }
    }
}

namespace Inventory__Items__Pickups.Pickups
{
    public partial class XpVisuals
    {
        public void OnValueUpdated(int newValue)
        {
            int tier = newValue < 10 ? (int)XpVisuals.XpTier.Low : (newValue >= 50 ? (int)XpVisuals.XpTier.High : (int)XpVisuals.XpTier.Medium);
            if ((int)this.currentXpTier == tier) return;

            Color color;
            float scale;
            if (newValue < 10)
            {
                this.currentXpTier = XpVisuals.XpTier.Low;
                color = this.c_low;
                scale = 1f;
            }
            else if (newValue < 50)
            {
                this.currentXpTier = XpVisuals.XpTier.Medium;
                color = this.c_mid;
                scale = 1.25f;
            }
            else
            {
                this.currentXpTier = XpVisuals.XpTier.High;
                color = this.c_high;
                scale = 1.5f;
            }
            this.psMain.startColor = new ParticleSystem.MinMaxGradient(color);
            this.transform.localScale = Vector3.one * scale;
        }

        public void SetEchoXp()
        {
            this.psMain.startColor = new ParticleSystem.MinMaxGradient(this.c_echo);
        }
    }
}

namespace Assets.Scripts.Game.Combat
{
    public partial class DamageUtility
    {
        public static bool CheckEvade(Enemy enemy)
        {
            float evasion = PlayerStats.GetStat(EStat.Evasion);
            double roll = MyRandom.random.NextDouble();
            return Math.Max(0f, evasion) >= roll;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
    public static partial class ItemUtility
    {
        public static ItemData GetRandomChestItem(EChest chestType, float luck)
        {
            // Early-run chest rarity follows the number of runs played (1, 3 and 6 runs unlock higher rarities).
            SaveManager save = SaveManager.__field_Instance;
            if (save != null && save.stats != null && save.stats.stats != null &&
                save.stats.stats.ContainsKey(EMyStat.runs.ToString()))
            {
                int runs = (int)save.stats.stats[EMyStat.runs.ToString()].value;
                if (runs <= 6)
                {
                    EItemRarity early = runs == 1 ? EItemRarity.Rare : runs == 3 ? EItemRarity.Epic : runs == 6 ? EItemRarity.Legendary : EItemRarity.Common;
                    return ItemUtility.GetRandomItemFromRarity(early);
                }
            }

            EItemRarity rarity;
            if (chestType == EChest.Corrupt) rarity = EItemRarity.Corrupted;
            else if (chestType == EChest.Ghost || chestType == EChest.Normal || chestType == EChest.Free || chestType == EChest.FreeCrypt)
                rarity = Rarity.GetItemRarity(luck);
            else
                throw new Exception("Chest not implemented: " + chestType.ToString());
            return ItemUtility.GetRandomItemFromRarity(rarity);
        }
    }
}
