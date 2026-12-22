using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5765

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{

    public partial class EnemySpecialAttackPrefabSingle : EnemySpecialAttackPrefab
    {
        public bool grounded; // 0x50
        public bool predictive; // 0x51
        // RVA: 0x4A9E50 VA: 0x1804A9E50 Slot: 4
        public override void Init()
        {
            Vector3 position = MyPlayer.Instance.transform.position;
            if (this.predictive) position += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
            if (this.grounded)
            {
                RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                if (hits.Length != 0)
                    position = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
            }
            this.circleWarning = EffectManager.Instance.WarningSphere(position, this.__field_specialAttack.attackRadius, this.__field_specialAttack.attackChargeTime, new Action(this.SpawnHitEffect));
            this.transform.position = position;
        }
        // RVA: 0x4AA320 VA: 0x1804AA320
        public void SpawnHitEffect()
        {
            GameObject effect = PoolManager.Instance.GetEnemyAttackFx(this);
            if (effect != null)
            {
                effect.transform.position = this.transform.position;
                effect.SetActive(true);
                effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            }
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = this.__field_specialAttack.GetDamage(this.enemy);
                DcFlags flags = (this.enemy.enemyFlag & EEnemyFlag.FinalBoss) != 0 ? (DcFlags)11
                    : this.enemy.__field_enemyData.enemyName != EEnemy.GhostKing ? (DcFlags)3 : (DcFlags)11;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", flags, EDamageEffect.None, null);
                if (this.eAttack == EEnemyAttack.PoisonSpikes)
                    MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public EnemySpecialAttackPrefabSingle() : base()
        {
            {} return;
        }
    }
}
