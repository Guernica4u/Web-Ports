using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Utility;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4829

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileScythe : ProjectileBase
{
    public Vector3 colliderOffset; // 0x68
    public float testMultiplier; // 0x74
    [global::System.NonSerialized] public float upOffset; // 0x78
    [global::System.NonSerialized] public float bigHitMultiplierSize; // 0x7c
    [global::System.NonSerialized] public float bigHitMultiplierDamage; // 0x80
    [global::System.NonSerialized] public bool isThisHitBig; // 0x84
    public ParticleSystem ps; // 0x88
    [global::System.NonSerialized] public ParticleSystem.MainModule main; // 0x90
    public Color defaultColor; // 0x98
    public Color bigHitColor; // 0xa8
    public static bool nextHitIsBig; // static @0x0
    public static float nextBigHitReadyTime; // static @0x4
    [global::System.NonSerialized] public float bigHitCooldown; // 0xb8
    [global::System.NonSerialized] public List<ProjectileScythe.MeleeHit> effectHits; // 0xc0
    [global::System.NonSerialized] public bool useAudio; // 0xc8
    // RVA: 0x4F18B0 VA: 0x1804F18B0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        this.main = this.ps.main;
        this.isThisHitBig = false;
        if (ProjectileScythe.nextHitIsBig)
        {
            ProjectileScythe.nextHitIsBig = false;
            this.isThisHitBig = true;
            this.projectileRadius = this.bigHitMultiplierSize * this.projectileRadius;
            this.transform.localScale = this.bigHitMultiplierSize * this.transform.localScale;
            this.bigHitColor.a = this.main.startColor.colorMax.a;
            this.main.startColor = this.bigHitColor;
        }
        else
        {
            this.defaultColor.a = this.main.startColor.colorMax.a;
            this.main.startColor = this.defaultColor;
        }

        this.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
        this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
        this.useAudio = true;
        return true;
    }
    // RVA: 0x4E0BB0 VA: 0x1804E0BB0 Slot: 6
    public override Vector3 GetMovementDirection()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.forward;
        return vector31;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
    public override void MyFixedUpdate()
    {
    }
    // RVA: 0x4F1510 VA: 0x1804F1510 Slot: 9
    public override void MyUpdate()
    {
        Transform transform1 = this.transform;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform2 = myPlayer1.transform;
            if (transform2 != null)
            {
                float real1;
                float real2;
                float real3;
                object obj14;
                Vector3 vector31 = transform2.position;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                }
                else if (myPlayer2.playerRenderer == null)
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    obj14 = myPlayer2.playerRenderer;
                }
                else
                {
                    float real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    Transform transform3 = myPlayer2.playerRenderer.transform;
                    if (transform3 != null)
                    {
                        object obj16;
                        float real7;
                        float real8;
                        float real9;
                        vector31 = transform3.forward;
                        if (this.weaponBase == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                            obj16 = this.weaponBase;
                            real7 = real6 + vector31.x;
                            real8 = real5 + vector31.y;
                            real9 = real4 + vector31.z;
                        }
                        else
                        {
                            WeaponData weaponData1 = this.weaponBase.weaponData;
                            if (weaponData1 == null)
                            {
                                real1 = vector31.z;
                                real2 = vector31.y;
                                real3 = vector31.x;
                                obj16 = this.weaponBase;
                                real7 = real6 + vector31.x;
                                real8 = real5 + vector31.y;
                                real9 = real4 + vector31.z;
                            }
                            else
                            {
                                float real10 = this.weaponBase.weaponData.spawnOffset.y;
                                float real11 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + (real4 + vector31.z);
                                float real12 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + (real6 + vector31.x);
                                float real13 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + (real5 + vector31.y);
                                if (transform1 == null)
                                {
                                    real1 = vector31.z;
                                    real2 = vector31.y;
                                    real3 = vector31.x;
                                    real7 = real6 + vector31.x;
                                    real8 = real5 + vector31.y;
                                    real9 = real4 + vector31.z;
                                }
                                else
                                {
                                    float real17 = real6 + vector31.x;
                                    float real18 = real5 + vector31.y;
                                    float real19 = real4 + vector31.z;
                                    transform1.position = new Vector3 { x = real12, y = real13, z = real11 };
                                    Transform transform4 = this.transform;
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        if (myPlayer3.playerRenderer == null)
                                        {
                                            obj14 = myPlayer3.playerRenderer;
                                        }
                                        else
                                        {
                                            Transform transform5 = myPlayer3.playerRenderer.transform;
                                            if (transform5 != null)
                                            {
                                                Quaternion quaternion1 = transform5.rotation;
                                                if (transform4 == null)
                                                {
                                                    float real20 = quaternion1.w;
                                                    real1 = quaternion1.z;
                                                    real2 = quaternion1.y;
                                                    real3 = quaternion1.x;
                                                }
                                                else
                                                {
                                                    float real21 = quaternion1.x;
                                                    float real22 = quaternion1.y;
                                                    float real23 = quaternion1.z;
                                                    float real24 = quaternion1.w;
                                                    float real25 = quaternion1.x;
                                                    float real26 = quaternion1.y;
                                                    float real27 = quaternion1.z;
                                                    float real28 = quaternion1.w;
                                                    transform4.rotation = new Quaternion { x = real21, y = real22, z = real23, w = real24 };
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
    }
    // RVA: 0x4F0EA0 VA: 0x1804F0EA0
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        bool first = hitEffect == null;
        this.effectHits = new List<ProjectileScythe.MeleeHit>();
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            if (this.isThisHitBig) damageContainer.damage = this.bigHitMultiplierDamage * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);

            this.effectHits.Add(new ProjectileScythe.MeleeHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction));

            if (!first)
            {
                this.Invoke("SpawnEffect", 0.1f);
                first = true;
            }

            if (!ProjectileScythe.nextHitIsBig && enemy.IsDead() && enemy.IsElite())
            {
                if (MyTime.time >= ProjectileScythe.nextBigHitReadyTime)
                {
                    ProjectileScythe.nextHitIsBig = true;
                    ProjectileScythe.nextBigHitReadyTime = MyTime.time + this.bigHitCooldown;
                }
            }
        }
    }
    // RVA: 0x4F1730 VA: 0x1804F1730
    public void SpawnEffect()
    {
        foreach (MeleeHit h in this.effectHits) { this.weaponAttack.ProjectileHit(h.pos, h.dir, true, this.useAudio); this.useAudio = false; }
    }
    // RVA: 0x381500 VA: 0x180381500
    public float GetRadius()
    {
        return this.projectileRadius;
    }
    // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        return false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void StepMovement()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void CheckSpawnCollision()
    {
    }
    // RVA: 0x4F1D20 VA: 0x1804F1D20
    public ProjectileScythe() : base()
    {
        this.colliderOffset.z = 0.5f;
        this.colliderOffset.x = default;
        this.colliderOffset.y = default;
        this.testMultiplier = 1.0f;
        this.bigHitMultiplierSize = 1.5f;
        this.bigHitMultiplierDamage = 2.0f;
        this.bigHitCooldown = 2.0f;
        List<ProjectileScythe.MeleeHit> list11 = new List<ProjectileScythe.MeleeHit>();
        this.effectHits = list11;
        this.useAudio = true;
    }

    public partial class MeleeHit
    {
        public Vector3 pos; // 0x10
        public Vector3 dir; // 0x1c
        // RVA: 0x4DD380 VA: 0x1804DD380
        public MeleeHit(Vector3 pos, Vector3 dir) : base()
        {
            float real1 = pos.x;
            float real2 = pos.y;
            this.pos.x = real1;
            this.pos.y = real2;
            float real3 = pos.z;
            this.pos.z = real3;
            float real4 = dir.x;
            float real5 = dir.y;
            this.dir.x = real4;
            this.dir.y = real5;
            float real6 = dir.z;
            this.dir.z = real6;
        }
    }
}
