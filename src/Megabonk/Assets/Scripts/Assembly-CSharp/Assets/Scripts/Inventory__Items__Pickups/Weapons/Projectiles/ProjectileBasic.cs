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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5564

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public partial class ProjectileBasic : ProjectileBase
    {
        [global::System.NonSerialized] public GameObject currentTarget; // 0x68
        // RVA: 0x44AC00 VA: 0x18044AC00 Slot: 4
        public override bool TryInit(int projectileIndex)
        {
            this.currentTarget = null;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
                projectileIndex, this.weaponBase.weaponData.useVision, null);
            if (enemy == null) return false;

            this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
            if ((this.direction - Vector3.zero).sqrMagnitude >= 1e-10f)
            {
                this.transform.rotation = Quaternion.LookRotation(this.direction);
            }
            this.transform.position += this.transform.forward * this.weaponBase.weaponData.spawnOffset.z;
            return true;
        }
        // RVA: 0x44A7F0 VA: 0x18044A7F0 Slot: 12
        public override void FindMovementDirection()
        {
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
                1, this.weaponBase.weaponData.useVision, null);
            if (enemy == null)
            {
                this.direction = Vector3.zero;
                return;
            }
            this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
        }
        // RVA: 0x44AA30 VA: 0x18044AA30 Slot: 6
        public override Vector3 GetMovementDirection()
        {
            Vector3 vector31 = this.direction.normalized;
            return vector31;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void MyFixedUpdate()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void MyUpdate()
        {
        }
        // RVA: 0x44AA70 VA: 0x18044AA70
        public void OnCollisionEnter(Collision collision)
        {
            this.CheckCollision(collision.collider, collision.contactCount > 0 ? collision.GetContact(0).normal : Vector3.zero);
        }
        // RVA: 0x44AB80 VA: 0x18044AB80
        public void OnTriggerEnter(Collider collider)
        {
            Vector3 vector31 = Vector3.zero;
            float real1 = vector31.z;
            float real2 = Vector3.zero.x;
            float real3 = Vector3.zero.y;
            Vector3 vector32 = Vector3.zero;
            bool flag1 = this.CheckCollision(collider, new Vector3 { x = real2, y = real3, z = real1 });
        }
        // RVA: 0x44AFB0 VA: 0x18044AFB0
        public ProjectileBasic() : base()
        {
        }
    }
}
