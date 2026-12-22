using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Actors.Enemies;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Utility;

// Hand-ported from the recovered bodies; lost constants and branch directions were read from the machine code.
public partial class EffectManager
{

    // Iterator state machine for DoSpawnRockets (compiler-generated; MoveNext drives the inlined original body).
    public sealed partial class _DoSpawnRockets_d__93
    {
    }

    // Iterator state machine for ExploderDeath (compiler-generated; MoveNext drives the inlined original body).
    public sealed partial class _ExploderDeath_d__71
    {

        private bool FxHC_Step()
        {
            if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
            {
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            return this.FxHC_Advance();
        }

        private bool FxHC_Advance()
        {
            this._timer_5__4 = this._timer_5__4 + MyTime.deltaTime / this._inflationTime_5__3;
            this._rotationTimer_5__8 = this._rotationTimer_5__8 + MyTime.deltaTime;
            if (this._rotationTimer_5__8 > 0.1f)
            {
                this.enemy.transform.Rotate(Vector3.up * this._rotationTimer_5__8 * this._rotationSpeed_5__5);
                this._rotationTimer_5__8 = 0f;
            }
            float t = Mathf.Clamp01(this._timer_5__4);
            this.enemy.transform.localScale = new Vector3(
                (this._desiredScale_5__7.x - this._defaultScale_5__6.x) * t + this._defaultScale_5__6.x,
                (this._desiredScale_5__7.y - this._defaultScale_5__6.y) * t + this._defaultScale_5__6.y,
                (this._desiredScale_5__7.z - this._defaultScale_5__6.z) * t + this._defaultScale_5__6.z);
            this.__2__current = null;
            this.__1__state = 2;
            return true;
        }

        private bool FxHC_Explode()
        {
            GameObject explosion = UnityEngine.Object.Instantiate(this.__4__this.americanExplosionEffect, this.enemy.transform.position, Quaternion.identity);
            CombatExplosion combatExplosion = explosion.GetComponent<CombatExplosion>();
            combatExplosion.radius = this._explosionRadius_5__2;
            combatExplosion.playerDamage = this.enemy.__field_enemyData.GetDamage();
            this.enemy.transform.localScale = this._defaultScale_5__6;
            this.enemy.ReleaseToPool();
            this.__4__this.currentlyExplodingEnemy.Remove(this.enemy);
            return false;
        }
    }
}

public partial class DamageNumbers
{
}
