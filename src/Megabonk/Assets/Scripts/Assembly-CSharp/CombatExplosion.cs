using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4687

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CombatExplosion : MonoBehaviour
{
    public float radius; // 0x20
    public float playerDamage; // 0x24
    public float playerKnockback; // 0x28
    public float enemyKnockback; // 0x2c
    // RVA: 0x353780 VA: 0x180353780
    public void Start()
    {
        if ((this.playerDamage > 0f || this.playerKnockback > 0f) &&
            Physics.CheckSphere(this.transform.position, this.radius, GameManager.Instance.whatIsPlayer))
        {
            if (this.playerDamage > 0f)
            {
                Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(this.playerDamage, 0f, direction, false, "Enemy", DcFlags.None, EDamageEffect.None, null);
            }
            if (this.playerKnockback > 0f)
            {
                Vector3 pushForce = (Vector3.up * 0.75f + (MyPlayer.Instance.transform.position - this.transform.position).normalized).normalized * this.playerKnockback;
                MyPlayer.Instance.playerMovement.RocketJump(pushForce);
            }
        }

        if (this.enemyKnockback > 0f)
        {
            Collider[] colliders = Physics.OverlapSphere(this.transform.position, this.radius, GameManager.Instance.whatIsEnemy);
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (collider.gameObject.layer != LayerMask.NameToLayer("Enemy")) continue;
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;

                float distance = Vector3.Distance(collider.transform.position, this.transform.position);
                float falloff = Mathf.Clamp((distance - 1f) / this.radius, 0.3f, 1f);
                DamageContainer damageContainer = new DamageContainer(0f, "CombatExplosion (This is a bug)");
                damageContainer.direction = (collider.transform.position - this.transform.position).normalized + Vector3.up * 0.4f;
                damageContainer.damage = 0f;
                damageContainer.knockback = (1f - falloff) * this.enemyKnockback;
                enemy.enemyMovement.Knockback(damageContainer);
            }
        }
    }
    // RVA: 0x353710 VA: 0x180353710
    public void OnDrawGizmosSelected()
    {
        Color color1 = Color.red;
        Gizmos.color = color1;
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
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.radius);
    }
    // RVA: 0x354020 VA: 0x180354020
    public CombatExplosion() : base()
    {
        this.playerKnockback = 35.0f;
        this.enemyKnockback = 5.0f;
        {} return;
    }
}
