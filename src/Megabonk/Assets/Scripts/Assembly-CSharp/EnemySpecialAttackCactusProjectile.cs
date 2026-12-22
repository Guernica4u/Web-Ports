using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4698

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemySpecialAttackCactusProjectile : EnemySpecialAttackPrefab
{
    public bool grounded; // 0x50
    public bool predictive; // 0x51
    [global::System.NonSerialized] public float timer; // 0x54
    [global::System.NonSerialized] public Vector3 impactPos; // 0x58
    [global::System.NonSerialized] public Vector3 startPos; // 0x64
    public TrailRenderer trailRenderer; // 0x70
    [global::System.NonSerialized] public float arcHeight; // 0x78
    // RVA: 0x48D8A0 VA: 0x18048D8A0 Slot: 4
    public override void Init()
    {
        this.transform.position = this.enemy.GetCenterPosition();
        this.startPos = this.transform.position;
        this.timer = 0f;
        this.trailRenderer.Clear();
        this.impactPos = MyPlayer.Instance.transform.position;
        if (this.predictive) this.impactPos += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
        if (this.grounded)
        {
            RaycastHit[] hits = Physics.RaycastAll(this.impactPos + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGround);
            RaycastHit hit = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true);
            this.impactPos = hit.point;
        }
        this.CreateWarningSphere(this.impactPos, new Action(this.SpawnHitEffect));
        this.transform.position = this.impactPos;
    }
    // RVA: 0x48DF50 VA: 0x18048DF50
    public void Update()
    {
        if ((this.timer >= 1.0f) == true)
        {
            float real1 = this.timer;
            return;
        }
        float real2 = this.timer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = real2 + MyTime.deltaTime;
        EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
        this.timer = real3;
        if (enemySpecialAttack1 != null)
        {
            float real4 = real3 / enemySpecialAttack1.attackChargeTime;
            float real5 = (0f > real4) == true ? 0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
            float real6 = (0f > real5) == true ? 0f : (real5 > 1.0f) == true ? 1.0f : real5;
            float real7 = (1.0f - real5) * (real5 * 4.0f) * this.arcHeight;
            float real8 = (this.impactPos.z - this.startPos.z) * real6 + this.startPos.z;
            float real9 = ((1.0f - real5) * (real5 * 4.0f) * this.arcHeight * Vector3.up).x + ((this.impactPos.x - this.startPos.x) * real6 + this.startPos.x);
            float real10 = real7 * Vector3.up.z + ((this.impactPos.z - this.startPos.z) * real6 + this.startPos.z);
            float real11 = real7 * Vector3.up.y + ((this.impactPos.y - this.startPos.y) * real6 + this.startPos.y);
            float real12 = (this.impactPos.y - this.startPos.y) * real6 + this.startPos.y;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                transform1.position = new Vector3 { x = real9, y = real11, z = real10 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48DD30 VA: 0x18048DD30
    public void SpawnHitEffect()
    {
        EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
        if (enemySpecialAttack1 != null)
        {
            goto L_18048df43;
        }
        L_18048df42:
        throw new NullReferenceException();
        L_18048df43:
        float real1 = enemySpecialAttack1.attackRadius;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        if (GameManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        float real5 = vector31.z;
        float real6 = vector31.y;
        float real7 = vector31.x;
        float real8 = vector31.x;
        float real9 = vector31.y;
        int num1 = ((int)(GameManager.Instance.whatIsPlayer));
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        float real10 = real5;
        if (Physics.CheckSphere(new Vector3 { x = real8, y = real9, z = real5 }, real1, num1))
        {
            object obj16;
            EnemySpecialAttack enemySpecialAttack2 = this.__field_specialAttack;
            if (enemySpecialAttack2 == null)
            {
                throw new NullReferenceException();
            }
            float real11 = enemySpecialAttack2.GetDamage(this.enemy);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
            if (playerHealth1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = Vector3.up;
            real10 = vector32.z;
            Enemy enemy1 = this.enemy;
            float real12 = Vector3.up.x;
            float real13 = Vector3.up.y;
            Vector3 vector33 = Vector3.up;
            (playerHealth1).DamagePlayerExternal(real11, 4.0f, new Vector3 { x = real12, y = real13, z = real10 }, false, "Enemy", DcFlags.None, EDamageEffect.None, enemy1);
        }
        this.ReturnToPool(); return;
    }
    // RVA: 0x48E130 VA: 0x18048E130
    public EnemySpecialAttackCactusProjectile() : base()
    {
        this.arcHeight = 20.0f;
    }
}
