using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5566

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public partial class ProjectileDexecutioner : ProjectileBase
    {
        public Vector3 colliderOffset; // 0x68
        public float testMultiplier; // 0x74
        public float projectileDistance; // 0x78
        [global::System.NonSerialized] public float forwardOffset; // 0x7c
        [global::System.NonSerialized] public float upOffset; // 0x80
        public Vector3 attackDir; // 0x84
        public float executionChance; // 0x90
        public static RaycastHit[] sphereHits; // static @0x0
        [global::System.NonSerialized] public DamageContainer dcExecute; // 0x98
        [global::System.NonSerialized] public List<ProjectileDexecutioner.MeleeHit> effectHits; // 0xa0
        [global::System.NonSerialized] public bool useAudio; // 0xa8
        // RVA: 0x44BC00 VA: 0x18044BC00 Slot: 4
        public override bool TryInit(int projectileIndex)
        {
            unsafe
            {
                float real4;
                float real5;
                float real6;
                object obj20;
                float real31;
                float real46;
                float real47;
                float real48;
                if (this.weaponBase != null)
                {
                    goto L_18044c143;
                }
                var obj15 = this.weaponBase;
                L_18044c142:
                throw new NullReferenceException();
                L_18044c143:
                WeaponData weaponData1 = this.weaponBase.weaponData;
                if (weaponData1 == null)
                {
                    throw new NullReferenceException();
                }
                WeaponBase weaponBase1 = this.weaponBase;
                float real1 = this.weaponBase.weaponData.spawnOffset.z;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase1);
                this.forwardOffset = real2 * real1;
                float real3 = this.projectileDistance;
                Transform transform1 = this.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                if (this.weaponBase == null)
                {
                    throw new NullReferenceException();
                }
                WeaponData weaponData2 = this.weaponBase.weaponData;
                if (weaponData2 == null)
                {
                    throw new NullReferenceException();
                }
                bool flag1 = weaponData2.useVision;
                float real10;
                float real7;
                if (1 != 0)
                {
                    real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    real10 = vector31.x;
                }
                else
                {
                    float real11 = vector31.z;
                    float real12 = vector31.y;
                    float real13 = vector31.x;
                    float real14 = vector31.x;
                    float real15 = vector31.y;
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                    real7 = real11;
                    real10 = real14;
                }
                Vector3 vector32 = vector31;
                float real16 = real7;
                Enemy enemy1 = EnemyTargeting.GetEnemy(vector31, real3 + real2 * real1, projectileIndex, flag1, null);
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer1.playerRenderer == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = myPlayer1.playerRenderer.transform;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                vector31 = transform2.forward;
                float real17 = vector31.x;
                float real18 = vector31.x;
                float real19 = vector31.y;
                float real20 = vector31.y;
                this.attackDir.x = real18;
                this.attackDir.y = real20;
                float real21 = vector31.z;
                this.attackDir.z = real21;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (enemy1 != null)
                {
                    if (enemy1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    vector31 = enemy1.GetFeetPosition();
                    float real22 = vector31.z;
                    float real23 = vector31.y;
                    float real24 = vector31.x;
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 == null)
                    {
                        float real25 = myPlayer2.height * 0.5f * Vector3.up.z + real22;
                        float real26 = (myPlayer2.height * 0.5f * Vector3.up).x + real24;
                        float real27 = myPlayer2.height * 0.5f * Vector3.up.y + real23;
                        throw new NullReferenceException();
                    }
                    float real28 = myPlayer2.height * 0.5f * Vector3.up.z + real22;
                    float real29 = (myPlayer2.height * 0.5f * Vector3.up).x + real24;
                    float real30 = myPlayer2.height * 0.5f * Vector3.up.y + real23;
                    Transform transform3 = myPlayer3.transform;
                    if (transform3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector33 = transform3.position;
                    vector32.x = real29 - vector33.x;
                    real31 = real30 - vector33.y;
                    real16 = real28 - vector33.z;
                    float real32 = real28 - vector33.z;
                    float real33 = real29 - vector33.x;
                    float real34 = real30 - vector33.y;
                    float real35 = vector33.x;
                    float real36 = vector33.y;
                    float real37 = vector33.z;
                    Vector3 vector34 = new Vector3 { x = vector32.x, y = real31, z = real16 };
                    vector33 = vector34.normalized;
                    float real38 = vector33.x;
                    float real39 = vector33.x;
                    float real40 = vector33.y;
                    float real41 = vector33.y;
                    this.attackDir.x = real39;
                    this.attackDir.y = real41;
                    float real42 = vector33.z;
                    this.attackDir.z = real42;
                }
                Transform transform4 = this.transform;
                MyPlayer myPlayer4 = MyPlayer.Instance;
                if (myPlayer4 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform5 = myPlayer4.transform;
                if (transform5 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector35 = transform5.position;
                float real43 = this.forwardOffset * this.attackDir.z + vector35.z;
                float real44 = this.forwardOffset * this.attackDir.x + vector35.x;
                float real45 = this.forwardOffset * this.attackDir.y + vector35.y;
                if (this.weaponBase == null)
                {
                    throw new NullReferenceException();
                }
                WeaponData weaponData3 = this.weaponBase.weaponData;
                if (weaponData3 == null)
                {
                    throw new NullReferenceException();
                }
                float real49 = this.weaponBase.weaponData.spawnOffset.y;
                float real50 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + (real43);
                float real51 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + (this.forwardOffset * this.attackDir.x + vector35.x);
                float real52 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + (this.forwardOffset * this.attackDir.y + vector35.y);
                if (transform4 == null)
                {
                    throw new NullReferenceException();
                }
                vector32.x = real51;
                real31 = real52;
                real16 = real50;
                float real53 = vector35.y;
                float real54 = vector35.x;
                float real55 = vector35.z;
                float real56 = this.forwardOffset * this.attackDir.z + vector35.z;
                float real57 = this.forwardOffset * this.attackDir.x + vector35.x;
                float real58 = this.forwardOffset * this.attackDir.y + vector35.y;
                transform4.position = new Vector3 { x = vector32.x, y = real52, z = real50 };
                Transform transform6 = this.transform;
                real16 = this.attackDir.z;
                vector32.x = this.attackDir.x;
                float real59 = this.attackDir.x;
                float real60 = this.attackDir.y;
                float real61 = this.attackDir.x;
                float real62 = this.attackDir.y;
                Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real59, y = real60, z = real16 });
                if (transform6 == null)
                {
                    throw new NullReferenceException();
                }
                float real64 = quaternion1.x;
                float real65 = quaternion1.y;
                float real66 = quaternion1.z;
                float real67 = quaternion1.w;
                float real68 = quaternion1.x;
                float real69 = quaternion1.y;
                float real70 = quaternion1.z;
                float real71 = quaternion1.w;
                transform6.rotation = new Quaternion { x = real64, y = real65, z = real66, w = real67 };
                if (this.weaponAttack == null)
                {
                    throw new NullReferenceException();
                }
                this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
                this.useAudio = true;
                return true;
            }
        }
        // RVA: 0x44B7D0 VA: 0x18044B7D0 Slot: 6
        public override Vector3 GetMovementDirection()
        {
            Vector3 __ret = default;
            float real1 = this.attackDir.x;
            float real2 = this.attackDir.y;
            __ret.x = real1;
            __ret.y = real2;
            float real3 = this.attackDir.z;
            __ret.z = real3;
            return __ret;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void MyFixedUpdate()
        {
        }
        // RVA: 0x44B7F0 VA: 0x18044B7F0 Slot: 9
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
                    float real4;
                    float real5;
                    float real6;
                    object obj13;
                    Vector3 vector31 = transform2.position;
                    float real1 = this.forwardOffset * this.attackDir.z + vector31.z;
                    float real2 = this.forwardOffset * this.attackDir.x + vector31.x;
                    float real3 = this.forwardOffset * this.attackDir.y + vector31.y;
                    if (this.weaponBase == null)
                    {
                        real4 = vector31.z;
                        real5 = vector31.y;
                        real6 = vector31.x;
                        obj13 = this.weaponBase;
                    }
                    else
                    {
                        WeaponData weaponData1 = this.weaponBase.weaponData;
                        if (weaponData1 == null)
                        {
                            real4 = vector31.z;
                            real5 = vector31.y;
                            real6 = vector31.x;
                            obj13 = this.weaponBase;
                        }
                        else
                        {
                            float real7 = this.weaponBase.weaponData.spawnOffset.y;
                            float real8 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.z + (real1);
                            float real9 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.x + (this.forwardOffset * this.attackDir.x + vector31.x);
                            float real10 = this.weaponBase.weaponData.spawnOffset.y * Vector3.up.y + (this.forwardOffset * this.attackDir.y + vector31.y);
                            if (transform1 == null)
                            {
                                real4 = vector31.z;
                                real5 = vector31.y;
                                real6 = vector31.x;
                            }
                            else
                            {
                                float real14 = this.forwardOffset * this.attackDir.z + vector31.z;
                                float real15 = this.forwardOffset * this.attackDir.x + vector31.x;
                                float real16 = this.forwardOffset * this.attackDir.y + vector31.y;
                                transform1.position = new Vector3 { x = real9, y = real10, z = real8 };
                                return;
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
        // RVA: 0x44B000 VA: 0x18044B000
        public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
        {
            float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
            Vector3 forward = this.transform.forward;
            Vector3 center = this.transform.position + forward * this.colliderOffset.z * sizeMultiplier;
            this.effectHits.Clear();
            bool first = hitEffect == null;
            Vector3 origin = center - forward * (radius + radius);

            int hitCount = Physics.SphereCastNonAlloc(origin, radius, forward, ProjectileDexecutioner.sphereHits,
                this.projectileDistance * sizeMultiplier, (int)GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Collide);
            if (hitCount <= 0) return;

            for (int i = 0; i < hitCount; i++)
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(ProjectileDexecutioner.sphereHits[i].collider, out enemy)) continue;

                Vector3 direction;
                if (this.executionChance > MyRandom.random.NextDouble())
                {
                    this.dcExecute.Reuse(0f, weaponBase.weaponData.__field_damageSourceName);
                    this.dcExecute.enemy = enemy;
                    DamageUtility.ApplyExecute(this.dcExecute);
                    enemy.DamageFromPlayerWeapon(this.dcExecute);
                    direction = this.dcExecute.direction;
                }
                else
                {
                    direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
                    DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
                    enemy.DamageFromPlayerWeapon(damageContainer);
                    direction = damageContainer.direction;
                }

                if (this.effectHits.Count < 10)
                {
                    this.effectHits.Add(new ProjectileDexecutioner.MeleeHit(
                        ProjectileDexecutioner.sphereHits[i].collider.ClosestPoint(this.transform.position), direction));
                }

                if (!first)
                {
                    this.Invoke("SpawnEffect", 0.1f);
                    first = true;
                }
            }
        }
        // RVA: 0x44B970 VA: 0x18044B970
        public void SpawnEffect()
        {
            foreach (ProjectileDexecutioner.MeleeHit hit in this.effectHits)
            {
                bool useAudio = this.useAudio;
                if (this.weaponAttack.prefabHit == null)
                {
                    this.useAudio = false;
                }
                else
                {
                    EffectManager.Instance.EnemyHitEffect(hit.pos, hit.dir, true,
                        this.weaponAttack.weaponBase.weaponData.eWeapon, this.weaponAttack.prefabHit, useAudio);
                    this.useAudio = false;
                }
            }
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
        // RVA: 0x44C1F0 VA: 0x18044C1F0
        public ProjectileDexecutioner() : base()
        {
            this.colliderOffset.z = 0.5f;
            this.colliderOffset.x = default;
            this.colliderOffset.y = default;
            this.testMultiplier = 1.0f;
            this.projectileDistance = 5.0f;
            this.attackDir.x = Vector3.forward.x;
            this.attackDir.y = Vector3.forward.y;
            float real1 = Vector3.forward.z;
            this.attackDir.z = real1;
            this.executionChance = 0.1f;
            string text1 = string.Empty;
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.dcExecute = damageContainer1;
            List<ProjectileDexecutioner.MeleeHit> list11 = new List<ProjectileDexecutioner.MeleeHit>();
            this.effectHits = list11;
            this.useAudio = true;
        }
        // RVA: 0x44C150 VA: 0x18044C150
        static ProjectileDexecutioner()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            RaycastHit[] raycastHitArray1 = new RaycastHit[EnemyManager.maxNumEnemiesPooled];
            ProjectileDexecutioner.sphereHits = raycastHitArray1;
        }

        public partial struct MeleeHit
        {
            public Vector3 pos; // 0x10
            public Vector3 dir; // 0x1c
            // RVA: 0x4452D0 VA: 0x1804452D0
            public MeleeHit(Vector3 pos, Vector3 dir)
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
}
