using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Utility;
using Utility;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4824

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileMelee : ProjectileBase
{
    public Vector3 colliderOffset; // 0x68
    public float testMultiplier; // 0x74
    [global::System.NonSerialized] public float forwardOffset; // 0x78
    [global::System.NonSerialized] public float upOffset; // 0x7c
    [global::System.NonSerialized] public List<ProjectileMelee.MeleeHit> effectHits; // 0x80
    [global::System.NonSerialized] public bool useAudio; // 0x88
    // RVA: 0x4EE5E0 VA: 0x1804EE5E0 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        object obj13;
        if (this.weaponBase == null)
        {
            obj13 = this.weaponBase;
        }
        else
        {
            WeaponData weaponData1 = this.weaponBase.weaponData;
            if (weaponData1 == null)
            {
                obj13 = this.weaponBase;
            }
            else
            {
                WeaponBase weaponBase1 = this.weaponBase;
                float real1 = this.weaponBase.weaponData.spawnOffset.z;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
                this.forwardOffset = real2 * real1;
                Transform transform1 = this.transform;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    Transform transform2 = myPlayer1.transform;
                    if (transform2 != null)
                    {
                        float real3;
                        float real4;
                        float real5;
                        object obj21;
                        Vector3 vector31 = transform2.position;
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            real3 = vector31.y;
                            real4 = vector31.x;
                            real5 = vector31.z;
                        }
                        else if (myPlayer2.playerRenderer == null)
                        {
                            real3 = vector31.y;
                            real4 = vector31.x;
                            real5 = vector31.z;
                            obj21 = myPlayer2.playerRenderer;
                        }
                        else
                        {
                            float real6 = vector31.y;
                            float real7 = vector31.x;
                            float real8 = vector31.z;
                            float real9 = this.forwardOffset;
                            Transform transform3 = myPlayer2.playerRenderer.transform;
                            if (transform3 != null)
                            {
                                float real10;
                                float real11;
                                float real12;
                                vector31 = transform3.forward;
                                if (this.weaponBase == null)
                                {
                                    real3 = vector31.y;
                                    real4 = vector31.x;
                                    real5 = vector31.z;
                                    obj13 = this.weaponBase;
                                    real10 = real9 * vector31.z + real8;
                                    real11 = real9 * vector31.x + real7;
                                    real12 = real9 * vector31.y + real6;
                                }
                                else
                                {
                                    WeaponData weaponData2 = this.weaponBase.weaponData;
                                    if (weaponData2 == null)
                                    {
                                        real3 = vector31.y;
                                        real4 = vector31.x;
                                        real5 = vector31.z;
                                        obj13 = this.weaponBase;
                                        real10 = real9 * vector31.z + real8;
                                        real11 = real9 * vector31.x + real7;
                                        real12 = real9 * vector31.y + real6;
                                    }
                                    else
                                    {
                                        float real13 = this.weaponBase.weaponData.spawnOffset.y;
                                        float real14 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + (real9 * vector31.z + real8);
                                        float real15 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + (real9 * vector31.x + real7);
                                        float real16 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + (real9 * vector31.y + real6);
                                        if (transform1 == null)
                                        {
                                            real3 = vector31.y;
                                            real4 = vector31.x;
                                            real5 = vector31.z;
                                            real10 = real9 * vector31.z + real8;
                                            real11 = real9 * vector31.x + real7;
                                            real12 = real9 * vector31.y + real6;
                                        }
                                        else
                                        {
                                            float real20 = real9 * vector31.z + real8;
                                            float real21 = real9 * vector31.x + real7;
                                            float real22 = real9 * vector31.y + real6;
                                            transform1.position = new Vector3 { x = real15, y = real16, z = real14 };
                                            Transform transform4 = this.transform;
                                            MyPlayer myPlayer3 = MyPlayer.Instance;
                                            if (myPlayer3 != null)
                                            {
                                                if (myPlayer3.playerRenderer == null)
                                                {
                                                    obj21 = myPlayer3.playerRenderer;
                                                }
                                                else
                                                {
                                                    Transform transform5 = myPlayer3.playerRenderer.transform;
                                                    if (transform5 != null)
                                                    {
                                                        Quaternion quaternion1 = transform5.rotation;
                                                        if (transform4 == null)
                                                        {
                                                            real3 = quaternion1.y;
                                                            real4 = quaternion1.x;
                                                            float real23 = quaternion1.w;
                                                            real5 = quaternion1.z;
                                                        }
                                                        else
                                                        {
                                                            float real24 = quaternion1.x;
                                                            float real25 = quaternion1.y;
                                                            float real26 = quaternion1.z;
                                                            float real27 = quaternion1.w;
                                                            float real28 = quaternion1.x;
                                                            float real29 = quaternion1.y;
                                                            float real30 = quaternion1.z;
                                                            float real31 = quaternion1.w;
                                                            transform4.rotation = new Quaternion { x = real24, y = real25, z = real26, w = real27 };
                                                            if (this.weaponAttack == null)
                                                            {
                                                                WeaponAttack weaponAttack1 = this.weaponAttack;
                                                            }
                                                            else
                                                            {
                                                                this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
                                                                this.useAudio = true;
                                                                return true;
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
                }
            }
        }
        throw new NullReferenceException();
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
    // RVA: 0x4EE200 VA: 0x1804EE200 Slot: 9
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
                object obj18;
                Vector3 vector31 = transform2.position;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    real1 = vector31.y;
                    real2 = vector31.x;
                    real3 = vector31.z;
                }
                else if (myPlayer2.playerRenderer == null)
                {
                    real1 = vector31.y;
                    real2 = vector31.x;
                    real3 = vector31.z;
                    obj18 = myPlayer2.playerRenderer;
                }
                else
                {
                    float real4 = vector31.y;
                    float real5 = vector31.x;
                    float real6 = vector31.z;
                    float real7 = this.forwardOffset;
                    Transform transform3 = myPlayer2.playerRenderer.transform;
                    if (transform3 != null)
                    {
                        object obj20;
                        float real8;
                        float real9;
                        float real10;
                        vector31 = transform3.forward;
                        if (this.weaponBase == null)
                        {
                            real1 = vector31.y;
                            real2 = vector31.x;
                            real3 = vector31.z;
                            obj20 = this.weaponBase;
                            real8 = real7 * vector31.z + real6;
                            real9 = real7 * vector31.x + real5;
                            real10 = real7 * vector31.y + real4;
                        }
                        else
                        {
                            WeaponData weaponData1 = this.weaponBase.weaponData;
                            if (weaponData1 == null)
                            {
                                real1 = vector31.y;
                                real2 = vector31.x;
                                real3 = vector31.z;
                                obj20 = this.weaponBase;
                                real8 = real7 * vector31.z + real6;
                                real9 = real7 * vector31.x + real5;
                                real10 = real7 * vector31.y + real4;
                            }
                            else
                            {
                                float real11 = this.weaponBase.weaponData.spawnOffset.y;
                                float real12 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + (real7 * vector31.z + real6);
                                float real13 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + (real7 * vector31.x + real5);
                                float real14 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + (real7 * vector31.y + real4);
                                if (transform1 == null)
                                {
                                    real1 = vector31.y;
                                    real2 = vector31.x;
                                    real3 = vector31.z;
                                    real8 = real7 * vector31.z + real6;
                                    real9 = real7 * vector31.x + real5;
                                    real10 = real7 * vector31.y + real4;
                                }
                                else
                                {
                                    float real18 = real7 * vector31.z + real6;
                                    float real19 = real7 * vector31.x + real5;
                                    float real20 = real7 * vector31.y + real4;
                                    transform1.position = new Vector3 { x = real13, y = real14, z = real12 };
                                    Transform transform4 = this.transform;
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        if (myPlayer3.playerRenderer == null)
                                        {
                                            obj18 = myPlayer3.playerRenderer;
                                        }
                                        else
                                        {
                                            Transform transform5 = myPlayer3.playerRenderer.transform;
                                            if (transform5 != null)
                                            {
                                                Quaternion quaternion1 = transform5.rotation;
                                                if (transform4 == null)
                                                {
                                                    real1 = quaternion1.y;
                                                    real2 = quaternion1.x;
                                                    float real21 = quaternion1.w;
                                                    real3 = quaternion1.z;
                                                }
                                                else
                                                {
                                                    float real22 = quaternion1.x;
                                                    float real23 = quaternion1.y;
                                                    float real24 = quaternion1.z;
                                                    float real25 = quaternion1.w;
                                                    float real26 = quaternion1.x;
                                                    float real27 = quaternion1.y;
                                                    float real28 = quaternion1.z;
                                                    float real29 = quaternion1.w;
                                                    transform4.rotation = new Quaternion { x = real22, y = real23, z = real24, w = real25 };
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
    // RVA: 0x4EDCA0 VA: 0x1804EDCA0
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        bool first = hitEffect == null;
        this.effectHits = new List<ProjectileMelee.MeleeHit>();
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.effectHits.Add(new ProjectileMelee.MeleeHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction));
            if (!first)
            {
                this.Invoke("SpawnEffect", 0.1f);
                first = true;
            }
        }
    }
    // RVA: 0x4EE460 VA: 0x1804EE460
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
    // RVA: 0x4EE8E0 VA: 0x1804EE8E0
    public ProjectileMelee() : base()
    {
        this.colliderOffset.z = 0.5f;
        this.colliderOffset.x = default;
        this.colliderOffset.y = default;
        this.testMultiplier = 1.0f;
        List<ProjectileMelee.MeleeHit> list11 = new List<ProjectileMelee.MeleeHit>();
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
