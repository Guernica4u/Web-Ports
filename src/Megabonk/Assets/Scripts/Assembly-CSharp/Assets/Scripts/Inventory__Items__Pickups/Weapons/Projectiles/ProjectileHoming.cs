using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5567

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public partial class ProjectileHoming : ProjectileBase
    {
        [global::System.NonSerialized] public Enemy enemyTarget; // 0x68
        // RVA: 0x44C700 VA: 0x18044C700 Slot: 4
        public override bool TryInit(int projectileIndex)
        {
            this.enemyTarget = null;
            this.FindMovementDirection();
            Enemy enemy1 = this.enemyTarget;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (enemy1 == null);
            return !flag1;
        }
        // RVA: 0x44C370 VA: 0x18044C370 Slot: 12
        public override void FindMovementDirection()
        {
            int index = this.bounces > 0 ? 1 : 0;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
                index, this.weaponBase.weaponData.useVision, null);
            if (enemy != null)
            {
                this.enemyTarget = enemy;
                this.direction = this.GetMovementDirection();
            }
            else
            {
                this.ProjectileDone();
                this.direction = Vector3.zero;
            }
        }
        // RVA: 0x44C6F0 VA: 0x18044C6F0
        public bool HasBounces()
        {
            int num1 = this.maxBounces;
            return this.bounces < num1;
        }
        // RVA: 0x44C610 VA: 0x18044C610 Slot: 6
        public override Vector3 GetMovementDirection()
        {
            Vector3 __ret = default;
            if (this.enemyTarget == null)
            {
                Enemy enemy1 = this.enemyTarget;
            }
            else
            {
                Vector3 vector31 = this.enemyTarget.GetCenterPosition();
                float real1 = vector31.x;
                float real2 = vector31.y;
                float real3 = vector31.z;
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    Vector3 vector32 = transform1.position;
                    float real4 = real1 - vector32.x;
                    float real5 = real2 - vector32.y;
                    float real6 = real3 - vector32.z;
                    float real7 = real1 - vector32.x;
                    float real8 = real2 - vector32.y;
                    float real9 = real3 - vector32.z;
                    float real10 = vector32.x;
                    float real11 = vector32.y;
                    float real12 = vector32.z;
                    Vector3 vector33 = new Vector3 { x = real4, y = real5, z = real6 };
                    vector32 = vector33.normalized;
                    float real13 = vector32.x;
                    float real14 = vector32.x;
                    float real15 = vector32.y;
                    float real16 = vector32.y;
                    __ret.x = real14;
                    __ret.y = real16;
                    float real17 = vector32.z;
                    __ret.z = real17;
                    return __ret;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void MyFixedUpdate()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void MyUpdate()
        {
        }
        // RVA: 0x44C360 VA: 0x18044C360
        public void DestroySelf()
        {
            this.ProjectileDone(); return;
        }
        // RVA: 0x44C780 VA: 0x18044C780
        public ProjectileHoming() : base()
        {
        }
    }
}
