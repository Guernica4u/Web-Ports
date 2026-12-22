using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4697

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class EnemyGroundSlam : EnemySpecialAttackPrefab
{
    public GameObject hitEffect; // 0x50
    public AudioSource hitSfx; // 0x58
    [global::System.NonSerialized] public float finalRadius; // 0x60
    // RVA: 0x48D2A0 VA: 0x18048D2A0 Slot: 4
    public override void Init()
    {
        object obj15;
        if (this.hitEffect == null)
        {
            obj15 = this.hitEffect;
        }
        else
        {
            this.hitEffect.SetActive(false);
            EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
            if (enemySpecialAttack1 != null)
            {
                this.finalRadius = enemySpecialAttack1.attackRadius;
                float real1 = enemySpecialAttack1.attackRadius;
                Transform transform1 = this.transform;
                if (this.enemy == null)
                {
                    var obj18 = this.enemy;
                }
                else
                {
                    float real2;
                    float real3;
                    float real4;
                    Vector3 vector31 = this.enemy.GetFeetPosition();
                    if (this.enemy == null)
                    {
                        real2 = vector31.z;
                        real3 = vector31.y;
                        real4 = vector31.x;
                        obj15 = this.enemy;
                    }
                    else
                    {
                        float real5 = vector31.z;
                        float real6 = vector31.y;
                        float real7 = vector31.x;
                        Transform transform2 = this.enemy.transform;
                        if (transform2 != null)
                        {
                            vector31 = transform2.forward;
                            if (transform1 == null)
                            {
                                real2 = vector31.z;
                                real3 = vector31.y;
                                real4 = vector31.x;
                                float real8 = real1 * vector31.x + real7;
                                var obj21 = real1 * vector31.y + real6;
                                float real9 = real1 * vector31.z + real5;
                            }
                            else
                            {
                                float real10 = real1 * vector31.x + real7;
                                float real11 = real1 * vector31.y + real6;
                                float real12 = real1 * vector31.z + real5;
                                float real13 = real1 * vector31.z + real5;
                                transform1.position = new Vector3 { x = real10, y = real11, z = real12 };
                                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                                EffectManager effectManager1 = EffectManager.Instance;
                                Transform transform3 = this.transform;
                                if (transform3 != null)
                                {
                                    vector31 = transform3.position;
                                    EnemySpecialAttack enemySpecialAttack2 = this.__field_specialAttack;
                                    if (enemySpecialAttack2 == null)
                                    {
                                        real2 = vector31.z;
                                        real3 = vector31.y;
                                        real4 = vector31.x;
                                    }
                                    else
                                    {
                                        float real14 = vector31.z;
                                        float real15 = vector31.y;
                                        float real16 = vector31.x;
                                        float real17 = vector31.x;
                                        float real18 = vector31.y;
                                        float real19 = this.finalRadius;
                                        float real20 = enemySpecialAttack2.attackChargeTime;
                                        Action action1 = new Action(this.SpawnHitEffect);
                                        if (effectManager1 != null)
                                        {
                                            CircleWarning circleWarning1 = effectManager1.WarningSphere(new Vector3 { x = real17, y = real18, z = real14 }, real19, real20, action1);
                                            this.circleWarning = circleWarning1;
                                            if (this.hitEffect == null)
                                            {
                                                obj15 = this.hitEffect;
                                            }
                                            else
                                            {
                                                Transform transform4 = this.hitEffect.transform;
                                                Vector3 vector32 = Vector3.one;
                                                float real21 = this.finalRadius * Vector3.one.z;
                                                float real22 = (this.finalRadius * vector32).x;
                                                float real23 = this.finalRadius * Vector3.one.y;
                                                if (transform4 == null)
                                                {
                                                    real3 = Vector3.one.y;
                                                    real4 = Vector3.one.x;
                                                }
                                                else
                                                {
                                                    transform4.localScale = new Vector3 { x = real22, y = real23, z = real21 };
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
    // RVA: 0x48D590 VA: 0x18048D590
    public void SpawnHitEffect()
    {
        this.hitEffect.SetActive(true);
        if (this.hitSfx.gameObject.activeInHierarchy) this.hitSfx.Play();
        if (Physics.CheckSphere(this.transform.position, this.finalRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 20f, direction, false, "Enemy", DcFlags.None, EDamageEffect.None, null);
        }
        this.Invoke("ReturnToPool", 0.5f);
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public EnemyGroundSlam() : base()
    {
    }
}
