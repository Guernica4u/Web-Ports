using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5756

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    public partial class EnemyProjectileMud : EnemySpecialAttackPrefab
    {
        public GameObject hitEffect; // 0x50
        public ParticleSystem mudParticles; // 0x58
        public Transform slamParticles; // 0x60
        public Transform preParticles; // 0x68
        public bool grounded; // 0x70
        public bool predictive; // 0x71
        // RVA: 0x470D00 VA: 0x180470D00 Slot: 4
        public override void Init()
        {
            this.hitEffect.SetActive(false);
            this.preParticles.gameObject.SetActive(true);
            Vector3 position = MyPlayer.Instance.transform.position;
            if (this.predictive) position += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
            if (this.grounded)
            {
                RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                if (hits.Length != 0)
                    position = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
            }
            this.CreateWarningSphere(position, new Action(this.SpawnHitEffect));
            this.transform.position = position;
            this.slamParticles.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            this.preParticles.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            ParticleSystem.ShapeModule shape = this.mudParticles.shape;
            shape.radius = this.__field_specialAttack.attackRadius;
        }
        // RVA: 0x4712E0 VA: 0x1804712E0
        public void SpawnHitEffect()
        {
            this.preParticles.gameObject.SetActive(false);
            this.hitEffect.SetActive(true);
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                PlayerHealth health = MyPlayer.Instance.inventory.playerHealth;
                Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
                health.DamagePlayerExternal(damage, 8f, direction, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
                MyPlayer.Instance.inventory.statusEffects.SlowPlayer(3f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
        // RVA: 0x352DB0 VA: 0x180352DB0
        public EnemyProjectileMud() : base()
        {
        }
    }
}
