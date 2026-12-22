using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public partial class ProjectileArrow : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        if (this.trailRenderer != null)
        {
            if (this.trailStartWidth <= 0f) this.trailStartWidth = this.trailRenderer.startWidth;
            this.trailRenderer.Clear();
            this.trailRenderer.startWidth = this.trailStartWidth * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        }

        this.projectileSpeed = ProjectileUtility.GetArrowSpeed(this.weaponBase);
        this.speedReduction = ProjectileUtility.GetArrowSpeedReduction(this.weaponBase);

        if (projectileIndex == 0)
        {
            float maxDistance = this.projectileSpeed * this.projectileSpeed / (this.speedReduction + this.speedReduction);
            ProjectileArrow.baseDir = SpawnPositions.INVALID_POS;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, maxDistance, 0, true, null);
            if (enemy == null) return false;
            ProjectileArrow.baseDir = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
        }

        if ((ProjectileArrow.baseDir - SpawnPositions.INVALID_POS).sqrMagnitude < 1e-10f) return false;

        Vector3 normalVector = MyPlayer.Instance.playerMovement.normalVector;
        int attackQuantity = WeaponUtility.GetAttackQuantity(this.weaponBase);
        float angle = attackQuantity <= 1 ? 0f : this.GetAngle(projectileIndex, attackQuantity);
        Quaternion rotation = Quaternion.AngleAxis(angle, normalVector);
        Vector3 direction = rotation * ProjectileArrow.baseDir;
        this.transform.rotation = Quaternion.LookRotation(direction, normalVector);
        this.transform.rotation = Quaternion.LookRotation(direction);
        this.transform.position = MyPlayer.Instance.transform.position;
        return true;
    }
}

public partial class ProjectileAxe : ProjectileBase
{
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
}

public partial class ProjectileBloodMagic : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
            projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float meshRadius = enemy.__field_meshRadius;
        Vector3 random = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere);
        this.transform.position = enemy.GetFeetPosition() + new Vector3(
            meshRadius * 0.4f * random.x, meshRadius * 0.4f * random.y, meshRadius * 0.4f * random.z);
        this.target = enemy;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return true;

        for (int i = 0; i < count; i++)
        {
            Enemy hitEnemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out hitEnemy)) continue;
            if (hitEnemy.IsDead()) continue;

            Vector3 direction = hitEnemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, hitEnemy, direction, -1f);
            hitEnemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(hitEnemy.collider.ClosestPoint(MyPlayer.Instance.transform.position),
                this.GetMovementDirection(), true, true);
        }
        return true;
    }
}

public partial class ProjectileKatana : ProjectileBase
{
    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;
            if (enemy.IsDead()) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
        }
    }
}

public partial class ProjectileLightningBolt : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase),
            projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        Vector3 direction = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        damageContainer.element = EElement.Lightning;
        WeaponUtility.LightningStrike(enemy, this.maxBounces, damageContainer, sizeMultiplier * 7f, 0.5f);
        return true;
    }
}

public partial class ProjectileMelee : ProjectileBase
{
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
}

public partial class ProjectileMines : ProjectileBase
{
    public void Explode()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count > 0)
        {
            for (int i = 0; i < count; i++)
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

                Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
                DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
                enemy.DamageFromPlayerWeapon(damageContainer);
                this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
            }
        }

        GameObject explosion = PoolManager.Instance.explosionPool.Get();
        if (explosion != null)
        {
            explosion.transform.position = this.transform.position;
            explosion.transform.localScale = this.projectileRadius * Vector3.one;
        }
        this.ProjectileDone();
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
    public partial class ProjectileBasic : ProjectileBase
    {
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
    }

    public partial class ProjectileHoming : ProjectileBase
    {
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
    }

    public partial class ProjectileDexecutioner : ProjectileBase
    {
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
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles
{
    public partial class ItemProjectileOrb : ItemProjectile
    {
        public void FireOrb()
        {
            this.fired = true;
            Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, 70f, this.projectileIndex, false, null);
            if (enemy != null)
            {
                this.movementDirection = (enemy.GetCenterPosition() - this.transform.position).normalized;
            }
            else
            {
                Vector3 toOrbit = this.transform.position - this.orbitTarget.position;
                this.movementDirection = Vector3.Cross(Vector3.up, toOrbit.normalized).normalized;
                if (this.spinSpeed < 0f) this.movementDirection = -this.movementDirection;
            }
            this.fireSfx.SetActive(true);
        }
    }
}
