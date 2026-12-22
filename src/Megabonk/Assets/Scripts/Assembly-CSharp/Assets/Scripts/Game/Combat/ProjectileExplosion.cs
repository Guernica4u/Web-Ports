using System.Collections.Generic;
using UnityEngine.Pool;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5752

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat
{

    public partial class ProjectileExplosion : MonoBehaviour
    {
        [global::System.NonSerialized] public WeaponAttack weaponAttack; // 0x20
        public GameObject collisionEffect; // 0x28
        [global::System.NonSerialized] public Vector3 effectPos; // 0x30
        [global::System.NonSerialized] public Vector3 effectDir; // 0x3c
        [global::System.NonSerialized] public bool useAudio; // 0x48
        // RVA: 0x480E10 VA: 0x180480E10
        public void Set(WeaponAttack weaponAttack, float radius, Vector3 position, float defaultRadius)
        {
            unsafe
            {
                Transform transform1 = this.transform;
                if (transform1 != null)
                {
                    float real1 = position.z;
                    float real2 = position.x;
                    float real3 = position.x;
                    float real4 = position.y;
                    float real5 = position.x;
                    float real6 = position.y;
                    transform1.position = new Vector3 { x = real3, y = real4, z = real1 };
                    this.weaponAttack = weaponAttack;
                    if (weaponAttack != null)
                    {
                        this.CheckZone(weaponAttack.weaponBase, radius, weaponAttack.prefabHit);
                        GameObject gameObject1 = this.gameObject;
                        if (gameObject1 != null)
                        {
                            Transform transform2 = gameObject1.transform;
                            float real7 = radius * 0.1f + defaultRadius - defaultRadius * 0.1f;
                            float real8 = ((radius * 0.1f + defaultRadius - defaultRadius * 0.1f) * Vector3.one).x;
                            float real9 = real7 * Vector3.one.y;
                            float real10 = real7 * Vector3.one.z;
                            if (transform2 != null)
                            {
                                object obj14;
                                float real12 = real7 * Vector3.one.z;
                                transform2.localScale = new Vector3 { x = real8, y = real9, z = real10 };
                                if (this.collisionEffect == null)
                                {
                                    obj14 = this.collisionEffect;
                                }
                                else
                                {
                                    Transform transform3 = this.collisionEffect.transform;
                                    if (transform3 != null)
                                    {
                                        global::WebPort.Raw.SetParent(transform3, null);
                                        if (this.collisionEffect == null)
                                        {
                                            obj14 = this.collisionEffect;
                                        }
                                        else
                                        {
                                            Transform transform4 = this.collisionEffect.transform;
                                            float real13 = (radius * Vector3.one).x;
                                            float real14 = radius * Vector3.one.y;
                                            float real15 = radius * Vector3.one.z;
                                            if (transform4 != null)
                                            {
                                                float real16 = radius * Vector3.one.z;
                                                transform4.localScale = new Vector3 { x = real13, y = real14, z = real15 };
                                                if (this.collisionEffect == null)
                                                {
                                                    obj14 = this.collisionEffect;
                                                }
                                                else
                                                {
                                                    Transform transform5 = this.collisionEffect.transform;
                                                    GameObject gameObject2 = this.gameObject;
                                                    if (gameObject2 != null)
                                                    {
                                                        Transform transform6 = gameObject2.transform;
                                                        if (transform5 != null)
                                                        {
                                                            global::WebPort.Raw.SetParent(transform5, transform6); return;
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
        }
        // RVA: 0x4809B0 VA: 0x1804809B0
        public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
        {
            Collider[] colliders;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
            bool flag = hitEffect == null;
            float time = 0f;
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;

                Vector3 center = enemy.GetCenterPosition();
                Vector3 direction = (center - MyPlayer.Instance.transform.position).normalized;
                DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, direction, -1f);
                enemy.DamageFromPlayerWeapon(damageContainer);

                if (flag) continue;

                this.effectPos = colliders[i].ClosestPoint(this.transform.position);
                this.effectDir = damageContainer.direction;
                this.Invoke("SpawnEffect", time + 0.1f);
                flag = true;
                time += 0.01f;
                if (time > 0.1f) time = 0.1f;
            }
        }
        // RVA: 0x481070 VA: 0x180481070
        public void SpawnEffect()
        {
            unsafe
            {
                if (this.weaponAttack == null)
                {
                    throw new NullReferenceException();
                }
                float real1 = this.effectDir.z;
                float real2 = this.effectPos.z;
                bool flag1 = this.useAudio;
                var obj1 = this.effectDir.x;
                var obj2 = this.effectPos.x;
                float real3 = this.effectDir.x;
                float real4 = this.effectDir.y;
                float real5 = this.effectPos.x;
                float real6 = this.effectPos.y;
                float real7 = this.effectDir.x;
                float real8 = this.effectDir.y;
                float real9 = this.effectPos.x;
                float real10 = this.effectPos.y;
                (this.weaponAttack).ProjectileHit(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 }, true, flag1);
                this.useAudio = false;
                return;
            }
        }
        // RVA: 0x4810E0 VA: 0x1804810E0
        public ProjectileExplosion() : base()
        {
            this.useAudio = true;
            {} return;
        }
    }
}
