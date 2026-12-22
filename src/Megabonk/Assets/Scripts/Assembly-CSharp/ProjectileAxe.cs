using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4810

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ProjectileAxe : ProjectileBase
{
    public float collisionCooldown; // 0x68
    public TrailRenderer trailRenderer; // 0x70
    [global::System.NonSerialized] public float forwardOffset; // 0x78
    [global::System.NonSerialized] public float upOffset; // 0x7c
    public RandomSfx sfx; // 0x80
    public GameObject sfxLoop; // 0x88
    [global::System.NonSerialized] public Vector3 pushDir; // 0x90
    public static RaycastHit[] _raycastHitBuffer; // static @0x0
    [global::System.NonSerialized] public Vector3 desiredPosition; // 0x9c
    [global::System.NonSerialized] public Vector3 startPosition; // 0xa8
    [global::System.NonSerialized] public float moveTime; // 0xb4
    [global::System.NonSerialized] public float nextCheckDamageTime; // 0xb8
    public static Dictionary<Collider, int> numTimesEnemiesHitThisTick; // static @0x8
    public static bool hasDamage; // static @0x10
    public static float damageThisTick; // static @0x14
    [global::System.NonSerialized] public float moveTimer; // 0xbc
    // RVA: 0x4E1990 VA: 0x1804E1990 Slot: 4
    public override bool TryInit(int projectileIndex)
    {
        if (this.trailRenderer != null)
        {
            this.trailRenderer.Clear();
            this.trailRenderer.startWidth = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * 0.25f;
        }

        if (projectileIndex == 0)
        {
            this.sfx.Play(0f, 1f);
            this.sfxLoop.SetActive(true);
        }

        float angle = this.GetAngle(projectileIndex, WeaponUtility.GetAttackQuantity(this.weaponBase));
        Quaternion rotation = global::WebPort.Raw.FromEulerRad(new Vector3(0f, angle * 0.017453292f, 0f));
        Vector3 direction = rotation * Vector3.forward;

        global::WebPort.Raw.SetParent(this.transform, MyPlayer.Instance.playerRenderer.transform);
        this.transform.localRotation = Quaternion.LookRotation(direction);
        global::WebPort.Raw.SetParent(this.transform, null);

        this.forwardOffset = this.projectileRadius * 1.1f + 3.4f;
        this.transform.position = MyPlayer.Instance.transform.position;
        this.moveTimer = 0f;
        this.desiredPosition = this.transform.position + this.transform.forward * this.forwardOffset;
        this.startPosition = this.transform.position;
        this.nextCheckDamageTime = 0f;

        int hitCount = Physics.RaycastNonAlloc(this.transform.position, this.transform.forward, ProjectileAxe._raycastHitBuffer,
            this.forwardOffset, (int)GameManager.Instance.whatIsGroundAndObjects, QueryTriggerInteraction.Ignore);
        if (hitCount > 0)
        {
            Vector3 point = ProjectileAxe._raycastHitBuffer[0].point;
            this.desiredPosition = point - this.transform.forward * this.projectileRadius;
        }

        ProjectileAxe.numTimesEnemiesHitThisTick.Clear();
        return true;
    }
    // RVA: 0x4E1720 VA: 0x1804E1720
    public float GetAngle(int projectileIndex, int maxIndex)
    {
        if (maxIndex <= 1)
        {
            return 0f;
        }
        int num1 = maxIndex * 3 << 2 < 349 ? (((maxIndex * 3 << 2) < 0) ? 0 : maxIndex * 3 << 2) : 348;
        float real1 = (float)((maxIndex - 0x1));
        float real2 = (float)(projectileIndex) / real1;
        float real3 = (-((float)(num1)));
        float real4 = (0f > real2) == true ? 0.0f : (real2 > 1.0f) == false ? (float)(projectileIndex) / (float)((maxIndex - 0x1)) : 1.0f;
        return ((float)(num1) - ((-((float)(num1))))) * real4 + real3;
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
    // RVA: 0x4E17B0 VA: 0x1804E17B0 Slot: 8
    public override void MyFixedUpdate()
    {
        this.CheckDamage(); return;
    }
    // RVA: 0x4E17A0 VA: 0x1804E17A0
    public void LateUpdate()
    {
        this.TryPopDamage(); return;
    }
    // RVA: 0x4E1320 VA: 0x1804E1320
    public void CheckDamage()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.collisionCooldown;

        Vector3 position = this.transform.position;
        if (this.moveTimer < 1f)
        {
            float t = Mathf.Clamp01(Easing.InOutCirc(this.moveTimer));
            position = new Vector3(
                (this.desiredPosition.x - this.startPosition.x) * t + this.startPosition.x,
                (this.desiredPosition.y - this.startPosition.y) * t + this.startPosition.y,
                (this.desiredPosition.z - this.startPosition.z) * t + this.startPosition.z);
        }

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Collider collider = colliders[i];
            if (!ProjectileAxe.numTimesEnemiesHitThisTick.ContainsKey(collider))
                ProjectileAxe.numTimesEnemiesHitThisTick.Add(collider, 0);
            ProjectileAxe.numTimesEnemiesHitThisTick[collider] = ProjectileAxe.numTimesEnemiesHitThisTick[collider] + 1;
            ProjectileAxe.hasDamage = true;
        }
    }
    // RVA: 0x4E2080 VA: 0x1804E2080
    public void TryPopDamage()
    {
        if (!ProjectileAxe.hasDamage) return;
        ProjectileAxe.hasDamage = false;

        int hitIndex = 0;
        foreach (KeyValuePair<Collider, int> pair in ProjectileAxe.numTimesEnemiesHitThisTick)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(pair.Key, out enemy)) continue;

            Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            damageContainer.damage = (float)pair.Value * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            ProjectileAxe.damageThisTick += damageContainer.damage;

            if (hitIndex < 5)
            {
                Vector3 closestPoint = pair.Key.ClosestPoint(this.transform.position);
                EffectManager.Instance.EnemyHitEffect(closestPoint, direction, enemy != null,
                    this.weaponBase.weaponData.eWeapon, null, hitIndex == 0);
            }
            hitIndex++;
        }
        ProjectileAxe.numTimesEnemiesHitThisTick.Clear();
    }
    // RVA: 0x4E17C0 VA: 0x1804E17C0 Slot: 9
    public override void MyUpdate()
    {
        if ((this.moveTimer >= 1.0f) == true)
        {
            float real1 = this.moveTimer;
            return;
        }
        float real2 = this.moveTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real3 = MyTime.deltaTime / this.moveTime + real2;
        this.moveTimer = real3;
        if ((real3 > 1.0f) != false)
        {
            this.moveTimer = 1.0f;
        }
        Transform transform1 = this.transform;
        float real4 = this.startPosition.x;
        float real5 = this.startPosition.y;
        float real6 = this.startPosition.z;
        float real7 = this.desiredPosition.x;
        float real8 = this.desiredPosition.y;
        float real9 = this.desiredPosition.z;
        float real10 = Easing.InOutCirc(this.moveTimer);
        float real11 = (0f > real10) == true ? 0f : ((real10) > (1.0f)) == false ? real10 : 1.0f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.position = new Vector3 { x = (real7 - real4) * real11 + real4, y = (real8 - real5) * real11 + real5, z = (real9 - real6) * real11 + real6 };
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
    public override void FindMovementDirection()
    {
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
    // RVA: 0x4E0C40 VA: 0x1804E0C40
    public void OnDrawGizmosSelected()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.projectileRadius);
    }
    // RVA: 0x4E2760 VA: 0x1804E2760
    public ProjectileAxe() : base()
    {
        this.collisionCooldown = 0.25f;
        this.moveTime = 0.3f;
    }
    // RVA: 0x4E2690 VA: 0x1804E2690
    static ProjectileAxe()
    {
        RaycastHit[] raycastHitArray1 = new RaycastHit[1];
        ProjectileAxe._raycastHitBuffer = raycastHitArray1;
        Dictionary<Collider, int> dictionary21 = new Dictionary<Collider, int>();
        ProjectileAxe.numTimesEnemiesHitThisTick = dictionary21;
    }
}
