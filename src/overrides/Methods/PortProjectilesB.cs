using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost values were read from the machine code.
namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
    public abstract partial class ProjectileBase
    {
        public virtual void CheckSpawnCollision()
        {
            Collider[] colliders;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
            if (count <= 0) return;
            this.CheckCollision(colliders[0], Vector3.zero);
        }

        public virtual void StepMovement()
        {
            Collider[] enemies;
            Vector3 position = this.transform.position;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out enemies);
            bool collided = false;
            for (int i = 0; i < count; i++)
            {
                if (this.CheckCollision(enemies[i], Vector3.zero))
                {
                    collided = true;
                    break;
                }
            }

            Vector3 direction = this.GetMovementDirection().normalized;
            if (!collided)
            {
                int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, ProjectileBase.raycastBuffer,
                    this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
                if (hits > 0)
                {
                    this.CheckCollision(ProjectileBase.raycastBuffer[0].collider, ProjectileBase.raycastBuffer[0].normal);
                }
            }

            Transform transform = this.transform;
            Vector3 current = transform.position;
            transform.position = new Vector3(current.x + direction.x * this.projectileSpeed,
                current.y + direction.y * this.projectileSpeed,
                current.z + direction.z * this.projectileSpeed);
        }

        public virtual bool CheckCollision(Collider collider, Vector3 normal)
        {
            int layer = collider.gameObject.layer;
            if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object"))
            {
                this.HitOther(collider, normal);
                return true;
            }
            if (layer == LayerMask.NameToLayer("Enemy"))
            {
                return this.HitEnemy(collider, normal);
            }
            return false;
        }

        public virtual bool HitEnemy(Collider collider, Vector3 normal)
        {
            if (this.lastHitEnemy == collider) return false;
            if (this.hitEnemies.Contains(collider)) return false;

            bool found = EnemyManager.Instance.collidersToEnemies.TryGetValue(collider, out Enemy enemy);
            if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
            if (enemy != null && enemy.IsDeadOrDyingNextFrame()) return false;
            if (!found) return false;
            if (enemy.IsDead()) return false;

            this.lastHitEnemy = collider;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, this.GetMovementDirection().normalized, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            if (enemy.IsDead()) this.lastHitEnemy = null;

            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);

            int bounces = this.bounces;
            this.bounces = bounces + 1;
            if (bounces >= this.maxBounces) this.ProjectileDone();

            if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.Bounce)
            {
                if (this.weaponBase.weaponData.canBounce)
                {
                    this.FindMovementDirection();
                    if (1e-10f > this.direction.sqrMagnitude)
                    {
                        this.ProjectileDone();
                        return true;
                    }
                }
            }
            else if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.Pierce)
            {
                this.hitEnemies.Add(collider);
            }
            return true;
        }

        public virtual void HitOther(Collider collider, Vector3 normal)
        {
            WeaponAttack weaponAttack = this.weaponAttack;
            Vector3 hitPos = collider.ClosestPointOnBounds(this.transform.position);
            Vector3 direction = this.GetMovementDirection();
            weaponAttack.ProjectileHit(hitPos, direction, false, true);

            if (this.weaponBase.weaponData.canBounce)
            {
                int bounces = this.bounces;
                this.bounces = bounces + 1;
                if (bounces < this.maxBounces)
                {
                    direction = this.GetMovementDirection();
                    this.transform.position -= direction * this.projectileSpeed;

                    if (1e-10f > normal.sqrMagnitude)
                    {
                        Ray ray = new Ray(this.transform.position, direction.normalized);
                        if (Physics.Raycast(ray, out RaycastHit hit, 999f, (int)GameManager.Instance.whatIsProjectileRaycast))
                        {
                            normal = hit.normal;
                        }
                    }

                    if (1e-10f > normal.sqrMagnitude)
                    {
                        this.transform.position += direction * this.projectileSpeed;
                        return;
                    }

                    float dot = normal.y * direction.y + normal.x * direction.x + normal.z * direction.z;
                    this.direction.x = direction.x + normal.x * (dot * -2f);
                    this.direction.y = direction.y + normal.y * (dot * -2f);
                    this.direction.z = direction.z + normal.z * (dot * -2f);
                    return;
                }
            }

            if (!this.gameObject.activeInHierarchy) return;
            this.gameObject.SetActive(false);
            this.weaponAttack.ProjectileDone(this);
        }
    }
}

public partial class ItemProjectile
{
    public void Set(Vector3 pos, float damage, float procCoefficient, string damageSource, ObjectPool<GameObject> projectilePool, int projectileIndex, int totalProjectiles, float duration, float range)
    {
        this.damageSource = damageSource;
        this.gameObject.SetActive(true);
        this.projectilePool = projectilePool;
        this.damage = damage;
        this.projectileIndex = projectileIndex;
        this.projectilesCount = totalProjectiles;
        this.range = range;
        this.finalProjectileSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * this.projectileSpeed;
        this.upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.transform.position = pos;
        this.spawnedAtTime = MyTime.time;
        this.expirationTime = PlayerStats.GetStat(EStat.DurationMultiplier) * duration + this.spawnedAtTime;
        this.CheckSpawnCollision();
        this.procCoefficient = procCoefficient;
        Vector3 direction = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.85f).normalized;
        this.startDirection = direction;
        this.lastDirection = direction;
        this.Init();
    }

    public void FindTarget()
    {
        if (this.nextFindTime > MyTime.time) return;
        this.nextFindTime = MyTime.time + 0.5f;
        this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, this.range * 0.5f, this.projectileIndex == 0, null);
        if (this.targetEnemy == null)
        {
            this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, this.range * 0.5f, this.projectileIndex == 0, null);
        }
        if (this.targetEnemy == null)
        {
            Vector3 random = UnityEngine.Random.insideUnitSphere;
            Vector3 target = MyPlayer.Instance.transform.position + new Vector3(random.x * 8f, random.y * 8f, random.z * 8f);
            this.lastDirection = (target - this.transform.position).normalized;
        }
    }

    public virtual void StepAttackMovement()
    {
        Collider[] enemies;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out enemies);
        bool collided = false;
        for (int i = 0; i < count; i++)
        {
            collided = this.CheckCollision(enemies[i], Vector3.zero);
        }

        Vector3 direction = this.GetMovementDirection().normalized;
        if (!collided)
        {
            int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, ItemProjectile.raycastBuffer,
                this.finalProjectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hits > 0)
            {
                this.CheckCollision(ItemProjectile.raycastBuffer[0].collider, ItemProjectile.raycastBuffer[0].normal);
            }
        }

        this.transform.rotation = Quaternion.LookRotation(direction);
        Transform transform = this.transform;
        Vector3 current = transform.position;
        transform.position = new Vector3(current.x + direction.x * this.finalProjectileSpeed,
            current.y + direction.y * this.finalProjectileSpeed,
            current.z + direction.z * this.finalProjectileSpeed);
    }

    public virtual void CheckSpawnCollision()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;
        this.CheckCollision(colliders[0], Vector3.zero);
    }

    public virtual void ProjectileDone()
    {
        EffectManager.Instance.EnemyHitEffect(this.transform.position, this.GetMovementDirection(), true, this.damageSource, null, true);
        this.gameObject.SetActive(false);
        this.projectilePool.Release(this.gameObject);
    }
}

public partial class Rocket
{
    public void Set(Vector3 pos, float damage, float procCoefficient, WeaponBase weaponBase, bool useGenericPool, string damageSource)
    {
        this.damageSource = damageSource;
        this.gameObject.SetActive(true);
        this.useGenericPool = useGenericPool;
        this.weaponBase = weaponBase;
        this.damage = damage;
        float speed = weaponBase != null ? WeaponUtility.GetProjectileSpeed(weaponBase) : PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.projectileSpeed = speed * 0.45f;
        this.upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
        this.transform.position = pos;
        this.spawnedAtTime = MyTime.time;
        this.expirationTime = this.spawnedAtTime + 3f;
        this.CheckSpawnCollision();
        this.lastDirection = Vector3.up;
        this.procCoefficient = procCoefficient;
        this.startDirection = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.5f).normalized;
    }

    public Vector3 GetMovementDirection()
    {
        if (this.targetEnemy == null || this.targetEnemy.IsDead())
        {
            if (!(this.nextFindTime > MyTime.time))
            {
                this.nextFindTime = MyTime.time + 0.5f;
                this.targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(this.transform.position, 30f, true, null);
            }
        }
        if (this.targetEnemy == null) return this.lastDirection;

        float t = Mathf.Clamp01((MyTime.time - this.spawnedAtTime) / this.upTime);
        Vector3 center = this.targetEnemy.GetCenterPosition();
        Vector3 target = (center - this.transform.position).normalized;
        float k = Mathf.Clamp01(Time.fixedDeltaTime * 10f * this.projectileSpeed);
        Vector3 current = this.currentDir;
        this.currentDir = new Vector3(current.x + (target.x - current.x) * k,
            current.y + (target.y - current.y) * k,
            current.z + (target.z - current.z) * k);

        if (1f - t > 0f)
        {
            Vector3 blend = new Vector3((1f - t) * this.startDirection.x + t * this.currentDir.x,
                (1f - t) * this.startDirection.y + t * this.currentDir.y,
                (1f - t) * this.startDirection.z + t * this.currentDir.z);
            this.lastDirection = blend.normalized;
        }
        else
        {
            this.lastDirection = this.currentDir;
        }
        return this.lastDirection;
    }

    public virtual void StepMovement()
    {
        Collider[] enemies;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out enemies);
        bool collided = false;
        for (int i = 0; i < count; i++)
        {
            collided = this.CheckCollision(enemies[i], Vector3.zero);
        }

        Vector3 direction = this.GetMovementDirection().normalized;
        if (!collided)
        {
            int hits = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, direction, Rocket.raycastBuffer,
                this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hits > 0)
            {
                this.CheckCollision(Rocket.raycastBuffer[0].collider, Rocket.raycastBuffer[0].normal);
            }
        }

        this.transform.rotation = Quaternion.LookRotation(direction);
        Transform transform = this.transform;
        Vector3 current = transform.position;
        transform.position = new Vector3(current.x + direction.x * this.projectileSpeed,
            current.y + direction.y * this.projectileSpeed,
            current.z + direction.z * this.projectileSpeed);
    }

    public virtual void CheckSpawnCollision()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;
        this.CheckCollision(colliders[0], Vector3.zero);
    }

    public virtual bool CheckCollision(Collider collider, Vector3 normal)
    {
        int layer = collider.gameObject.layer;
        if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object"))
        {
            this.ProjectileDone();
            return true;
        }
        if (layer == LayerMask.NameToLayer("Enemy"))
        {
            return this.HitEnemy(collider, normal);
        }
        return false;
    }

    public void ProjectileDone()
    {
        if (!this.gameObject.activeSelf) return;

        GameObject explosion = PoolManager.Instance.explosionPool.Get();
        if (explosion != null)
        {
            explosion.transform.position = this.transform.position + this.transform.forward;
            explosion.SetActive(true);
        }

        if (this.useGenericPool)
        {
            this.gameObject.SetActive(false);
            PoolManager.Instance.rocketPool.Release(this.gameObject);
        }

        if (this.A_ProjectileDone != null) this.A_ProjectileDone();
    }
}

public partial class XpDamager
{
    public virtual void StepMovement()
    {
        this.dir = this.transform.position - this.lastPos;
        int hits = Physics.SphereCastNonAlloc(new Ray(this.transform.position, this.dir.normalized), this.radius, XpDamager._hits,
            this.dir.magnitude, (int)GameManager.Instance.whatIsEnemy);

        for (int i = 0; i < hits; i++)
        {
            this.HitEnemy(XpDamager._hits[i].collider);
        }

        this.lastPos = this.transform.position;
    }

    public void HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit) && this.hitCooldown > MyTime.time - lastHit) return;

        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return;
        if (enemy.IsDead()) return;

        this.enemyHitCooldowns[collider] = MyTime.time;
        XpDamager.reuseDc = WeaponUtility.GetDamageContainer(XpDamager.reuseDc, this.damage, ItemShatteredWisdom.procCoefficient,
            XpDamager.damageSource, this.dir, enemy);
        enemy.DamageFromPlayerOther(XpDamager.reuseDc);

        EffectManager.Instance.EnemyHitEffect(this.transform.position, this.dir, enemy != null, EWeapon.None, null, true);
    }
}

namespace Assets.Scripts.Game.Combat
{
    public partial class ProjectileExplosion
    {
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
    }
}

public partial class ProjectileRocket
{
    public override bool TryInit(int projectileIndex)
    {
        Vector3 position = this.transform.position;
        float range = WeaponUtility.GetWeaponRange(this.weaponBase);
        bool useVision = this.weaponBase.weaponData.useVision;
        Enemy enemy = EnemyTargeting.GetEnemy(position, range, projectileIndex, useVision, null);
        if (enemy == null) return false;

        this.rocket.Set(this.transform.position, 0f, 0f, this.weaponBase, false, this.damageSource);
        this.rocket.targetEnemy = enemy;
        return true;
    }
}
