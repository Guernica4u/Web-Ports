using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public partial class ProjectileBanana : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        if (this.trailRenderer != null)
        {
            if (this.trailStartWidth <= 0f)
                this.trailStartWidth = this.trailRenderer.startWidth;
            this.trailRenderer.Clear();
            this.trailRenderer.startWidth = this.trailStartWidth * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        }

        this.readyToCollectTime = MyTime.time + 0.5f;
        this.hitEnemies.Clear();
        this.enemyHitCooldowns.Clear();

        Vector3 position = this.transform.position;
        Enemy enemy = EnemyTargeting.GetEnemy(position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        Vector3 toEnemy = enemy.GetCenterPosition() - position;
        this.startDirection = toEnemy.normalized;
        this.maxSpeed = this.projectileSpeed * 55f;
        this.returnTime = 0f;
        this.movementVelocity = this.startDirection * this.maxSpeed;
        this.rb.MovePosition(this.transform.position);
        float halfRadius = this.projectileRadius * 0.5f;
        this.sqrCollectDistance = halfRadius * halfRadius;
        return true;
    }

    public override void StepMovement()
    {
        Vector3 position = this.transform.position;
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out colliders);
        for (int i = 0; i < count; i++)
        {
            this.CheckCollision(colliders[i], Vector3.zero);
        }

        Vector3 moveDir = this.GetMovementDirection().normalized;
        int attackQuantity = WeaponUtility.GetAttackQuantity(this.weaponBase);
        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        if (attackQuantity < 7 || sizeMultiplier < 2.5f)
        {
            Ray ray = new Ray(this.transform.position, moveDir);
            RaycastHit hit;
            if (Physics.SphereCast(ray, this.projectileRadius, out hit, MyTime.fixedDeltaTime * this.projectileSpeed, GameManager.Instance.whatIsProjectileRaycast))
            {
                this.CheckCollision(hit.collider, hit.normal);
            }
        }

        this.rb.velocity = this.movementVelocity;
    }

    public void CheckRadiusDamage()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.hitCooldown;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            float lastHit;
            if (this.enemyHitCooldowns.TryGetValue(colliders[i], out lastHit))
            {
                if (this.hitCooldown > MyTime.time - lastHit) continue;
            }
            if (!ProjectileBanana.numTimesEnemiesHitThisTick.ContainsKey(colliders[i]))
                ProjectileBanana.numTimesEnemiesHitThisTick.Add(colliders[i], 0);
            ProjectileBanana.numTimesEnemiesHitThisTick[colliders[i]] = ProjectileBanana.numTimesEnemiesHitThisTick[colliders[i]] + 1;
            ProjectileBanana.hasDamage = true;
        }
    }

    public void TryPopDamage()
    {
        if (!ProjectileBanana.hasDamage) return;
        ProjectileBanana.hasDamage = false;

        int hitCount = 0;
        foreach (KeyValuePair<Collider, int> pair in ProjectileBanana.numTimesEnemiesHitThisTick)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(pair.Key, out enemy)) continue;

            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy,
                new Vector3(-this.dirToPlayer.x, -this.dirToPlayer.y, -this.dirToPlayer.z), -1f);
            damageContainer.damage = (float)pair.Value * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            ProjectileBanana.damageThisTick += damageContainer.damage;
            this.enemyHitCooldowns[pair.Key] = MyTime.time;

            if (hitCount < 5)
            {
                Vector3 closestPoint = pair.Key.ClosestPoint(this.transform.position);
                Vector3 toEnemy = enemy.transform.position - MyPlayer.Instance.transform.position;
                EffectManager.Instance.EnemyHitEffect(closestPoint, VectorExtensions.XZVector(toEnemy), enemy != null,
                    this.weaponBase.weaponData.eWeapon, null, hitCount == 0);
            }
            hitCount++;
        }
        ProjectileBanana.numTimesEnemiesHitThisTick.Clear();
    }

    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            return this.HitEnemy(collider);
        return false;
    }

    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return false;

        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy,
            new Vector3(-this.dirToPlayer.x, -this.dirToPlayer.y, -this.dirToPlayer.z), -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);
        ProjectileBanana.damageThisTick += damageContainer.damage;

        Vector3 hitPos = collider.ClosestPoint(this.transform.position);
        this.weaponAttack.ProjectileHit(hitPos, this.GetMovementDirection(), true, true);
        this.enemyHitCooldowns[collider] = MyTime.time;
        return true;
    }
}

public partial class ProjectileBluetooth : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        this.lastHitEnemy = null;

        Vector3 forward = this.transform.forward;
        this.transform.position = this.transform.position + forward * this.weaponBase.weaponData.spawnOffset.z;

        this.target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (this.target == null) return false;

        this.lastTarget = this.target.gameObject;
        this.direction = (this.target.GetCenterPosition() - this.transform.position).normalized;
        this.transform.rotation = Quaternion.LookRotation(this.direction);
        return true;
    }

    public override void FindMovementDirection()
    {
        this.target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), 1, this.weaponBase.weaponData.useVision, this.lastTarget);
        if (this.target == null)
        {
            this.direction = Vector3.zero;
            return;
        }
        this.direction = (this.target.GetCenterPosition() - this.transform.position).normalized;
        this.lastTarget = this.target.gameObject;
    }

    public override void StepMovement()
    {
        if (this.target == null || this.target.IsDead()) this.FindMovementDirection();
        if (this.target == null)
        {
            this.ProjectileDone();
            return;
        }

        Vector3 toTarget = this.target.GetCenterPosition() - this.transform.position;
        Vector3 moveDir = this.GetMovementDirection();
        Vector3 velocity = moveDir * this.projectileSpeed;

        if (this.projectileRadius >= toTarget.sqrMagnitude) this.HitTarget();

        Vector3 move = velocity.sqrMagnitude > toTarget.sqrMagnitude ? toTarget : velocity;
        this.transform.position = this.transform.position + move;

        this.transform.rotation = move.sqrMagnitude < 1e-10f ? Quaternion.identity : Quaternion.LookRotation(move);
    }

    public void HitTarget()
    {
        WeaponBase weaponBase = this.weaponBase;
        Enemy enemy = this.target;
        Vector3 direction = this.GetMovementDirection().normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);

        this.target.DamageFromPlayerWeapon(damageContainer);
        this.weaponAttack.ProjectileHit(this.target.collider.ClosestPointOnBounds(this.transform.position), this.GetMovementDirection(), true, true);

        int bounces = this.bounces;
        this.bounces = bounces + 1;
        if (bounces >= this.maxBounces) this.ProjectileDone();

        if (this.weaponBase.weaponData.amplificationMode == 0 && this.weaponBase.weaponData.canBounce)
        {
            this.FindMovementDirection();
            if (this.direction.sqrMagnitude < 1e-10f) this.ProjectileDone();
        }
    }
}

public partial class ProjectileCringeSword : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        this.forwardOffset = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.weaponBase.weaponData.spawnOffset.z;

        Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
        this.posOffset = forward * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;

        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;

        Quaternion angleAxis = Quaternion.AngleAxis(180f, MyPlayer.Instance.playerRenderer.transform.up);
        Quaternion rotation = angleAxis * this.transform.rotation;
        Vector3 projectileForward = rotation * Vector3.forward;

        this.movingProjectile.transform.position = this.transform.position + projectileForward * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.movingProjectile.transform.rotation = rotation;

        this.movingProjectilePosition = this.movingProjectile.transform.position;
        this.hitboxPos = this.movingProjectilePosition;
        this.movingProjectileDir = projectileForward.normalized;
        this.movingProjectileRotation = this.movingProjectile.transform.rotation;

        float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        this.actualProjectileSpeed = ((sizeMultiplier - 1f) * 0.5f + 1f) * this.projectileSpeed;
        this.startTime = MyTime.time;
        this.hitEnemies.Clear();
        this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
        return true;
    }

    public override void MyFixedUpdate()
    {
        if (MyTime.time > this.startTime + this.movingProjectileDuration) return;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.hitboxPos, this.projectileRadius, out colliders);
        float damageMultiplier = 0.5f;
        for (int i = 0; i < count; i++)
        {
            this.CheckColliderCustom(colliders[i], damageMultiplier);
        }

        Vector3 dir = this.movingProjectileDir.normalized;
        int hitCount = Physics.SphereCastNonAlloc(this.hitboxPos, this.projectileRadius, dir, ProjectileBase.raycastBuffer,
            MyTime.fixedDeltaTime * this.actualProjectileSpeed, (int)GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = ProjectileBase.raycastBuffer[i].collider;
            if (collider != null) this.CheckColliderCustom(collider, damageMultiplier);
        }

        this.hitboxPos = this.hitboxPos + this.movingProjectileDir * (MyTime.fixedDeltaTime * this.actualProjectileSpeed);
    }

    public override void MyUpdate()
    {
        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.movingProjectilePosition = this.movingProjectilePosition + this.movingProjectileDir * (this.actualProjectileSpeed * MyTime.deltaTime);
        this.movingProjectile.transform.position = this.movingProjectilePosition;
        this.movingProjectile.transform.rotation = this.movingProjectileRotation;
    }

    public void CheckColliderCustom(Collider collider, float damageMultiplier)
    {
        if (collider == null) return;
        if (this.hitEnemies.Contains(collider)) return;

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return;
        this.hitEnemies.Add(collider);

        int hp = MyPlayer.Instance.inventory.playerHealth.GetCombinedHp();
        int maxHp = MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp();
        float ratio = Mathf.Clamp01((float)hp / (float)maxHp);
        float invEased = Mathf.Clamp01(1f - Easing.OutQuad(ratio));
        float multiplier = hp != 1 ? invEased * 1.85f + 0.4f : 3f;

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        if (damageContainer != null)
        {
            damageContainer.damage = multiplier * damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPointOnBounds(this.transform.position), direction, true, true);
        }
    }
}

public partial class ProjectileWhirlwind : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        this.hitEnemies.Clear();
        this.enemyHitCooldowns.Clear();

        this.transform.position = MyPlayer.Instance.GetFeetPosition();
        Vector3 position = this.transform.position;
        Enemy enemy = EnemyTargeting.GetEnemy(position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.startDirection = (enemy.GetCenterPosition() - this.transform.position).normalized;
        if (this.startDirection.y > 0f) this.startDirection.y = 0f;

        this.maxSpeed = this.projectileSpeed;
        this.speed = this.projectileSpeed;
        this.rb.MovePosition(this.transform.position);
        return true;
    }

    public override void StepMovement()
    {
        Vector3 raycastPosition = this.GetRaycastPosition();
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, raycastPosition, this.projectileRadius, out colliders);

        bool hit = false;
        for (int i = 0; i < count; i++)
        {
            hit = this.CheckCollision(colliders[i], Vector3.zero);
            if (hit) break;
        }

        if (!hit)
        {
            Vector3 moveDir = this.GetMovementDirection().normalized;
            int hitCount = Physics.SphereCastNonAlloc(this.GetRaycastPosition(), this.projectileRadius, moveDir, ProjectileBase.raycastBuffer,
                MyTime.fixedDeltaTime * this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
            if (hitCount > 0)
            {
                Collider collider = ProjectileBase.raycastBuffer[0].collider;
                Vector3 normal = ProjectileBase.raycastBuffer[0].normal;
                this.CheckCollision(collider, normal);
            }
        }

        Vector3 velocityDir = this.GetMovementDirection();
        this.rb.velocity = new Vector3(this.speed * velocityDir.x, this.speed * velocityDir.y, this.speed * velocityDir.z);
    }

    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            return this.HitEnemy(collider);
        return false;
    }

    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (EnemyManager.Instance.GetEnemy(collider, out enemy) && !enemy.IsDead())
        {
            Vector3 toEnemy = enemy.transform.position - MyPlayer.Instance.transform.position;
            Vector3 direction = VectorExtensions.XZVector(toEnemy);
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
            this.enemyHitCooldowns[collider] = MyTime.time;
            return true;
        }
        return false;
    }
}

public partial class ProjectileSniper : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        RaycastHit hit = default;
        this.attackDir = this.GetAttackDir(projectileIndex).normalized;
        this.transform.position = this.GetShootingPosition();
        this.transform.rotation = Quaternion.LookRotation(this.attackDir);
        this.transform.localScale = Vector3.one * this.projectileRadius;
        if (Physics.Raycast(this.transform.position, this.attackDir, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
        {
            this.hitRaycast = hit;
            this.maxDistance = hit.distance;
        }
        else
        {
            this.maxDistance = 999f;
        }
        this.distTravelled = 0f;
        this.Hitscan(this.weaponBase, this.projectileRadius);
        return true;
    }

    public Vector3 GetAttackDir(int projectileIndex)
    {
        Vector3 ret = default;
        ret = MyPlayer.Instance.playerRenderer.transform.forward;
        if (MyPlayer.Instance.playerInput.aiming)
        {
            Vector3 crosshair = CrosshairUi.GetCrosshairRaycastPosition();
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(crosshair.x, crosshair.y, 0f));
            ret = ray.direction;
            RaycastHit hit;
            if (Physics.SphereCast(ray, this.projectileRadius, out hit, 999f, (int)GameManager.Instance.whatIsEnemy))
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(hit.collider, out enemy)) return ret;
                Vector3 hitPoint = hit.point;
                Vector3 enemyFeet = enemy.GetFeetPosition();
                Vector3 playerFeet = MyPlayer.Instance.GetFeetPosition();
                ret = new Vector3(hitPoint.x - playerFeet.x, enemyFeet.y - playerFeet.y, hitPoint.z - playerFeet.z).normalized;
                return ret;
            }
            else if (Physics.SphereCast(ray, this.projectileRadius, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
            {
                ret = (hit.point - this.GetShootingPosition()).normalized;
                return ret;
            }
            return ret;
        }

        Enemy target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (target == null) return ret;
        return (target.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
    }

    public override void MyUpdate()
    {
        if (this.distTravelled >= this.maxDistance) return;

        float step = this.bulletSpeed * MyTime.deltaTime;
        this.transform.position = this.transform.position + this.attackDir * step;
        this.distTravelled += step;
        if (this.distTravelled < this.maxDistance) return;

        GameObject hit = PoolManager.Instance.bulletHitPool.Get();
        if (hit == null) return;
        hit.transform.position = this.hitRaycast.point + this.hitRaycast.normal * 0.01f;
        hit.transform.rotation = Quaternion.LookRotation(this.hitRaycast.normal);
    }

    public void Hitscan(WeaponBase weaponBase, float radius)
    {
        int count = Physics.SphereCastNonAlloc(this.transform.position, radius, this.attackDir, ProjectileSniper.raycastBuffer,
            this.maxDistance, (int)GameManager.Instance.whatIsEnemy);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Collider collider = ProjectileSniper.raycastBuffer[i].collider;
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
        }
    }
}

public partial class ProjectileDragonsBreath : ConstantAttack
{
    public void FindClosestTarget()
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.range + 5f, out colliders);
        if (count <= 0) return;

        float best = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Vector3 position = this.transform.position;
            Vector3 colliderPosition = colliders[i].transform.position;
            Vector3 diff = new Vector3(position.x - colliderPosition.x, position.y - colliderPosition.y, position.z - colliderPosition.z);
            float distance = diff.magnitude;
            if (best > distance)
            {
                Enemy enemy;
                if (EnemyManager.Instance.GetEnemy(colliders[i], out enemy))
                {
                    this.enemyTarget = enemy;
                    best = distance;
                }
            }
        }
    }

    public void FixedUpdate()
    {
        if (MyTime.time >= this.nextFindTargetTime) this.FindClosestTarget();
        this.StepActive();

        if (this.isActive)
        {
            if (this.enemyTarget == null) this.FindClosestTarget();
            Vector3 toTarget = this.enemyTarget.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition();
            Quaternion targetRotation = Quaternion.LookRotation(toTarget);
            if (this.enemyTarget.IsDeadOrDyingNextFrame()) this.enemyTarget = null;

            Quaternion myRotation = this.transform.rotation;
            float dot = Mathf.Min(Mathf.Abs(Quaternion.Dot(myRotation, targetRotation)), 1f);
            Quaternion newRotation;
            if (dot > 0.999999f)
            {
                newRotation = targetRotation;
            }
            else
            {
                float angle = Mathf.Acos(dot) * 2f * 57.29578f;
                if (angle == 0f || float.IsNaN(angle))
                {
                    newRotation = targetRotation;
                }
                else
                {
                    float t = this.rotationSpeed * Time.fixedDeltaTime / angle;
                    if (t > 1f) t = 1f;
                    newRotation = Quaternion.SlerpUnclamped(myRotation, targetRotation, t);
                }
            }
            this.transform.rotation = newRotation;
            this.attackDir = this.transform.forward;
        }
        else if (MyTime.time >= this.stopHitboxTime)
        {
            return;
        }

        Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
        Vector3 wishDir = MyPlayer.Instance.playerMovement.GetWishDir();
        float wishSqr = wishDir.sqrMagnitude;
        Vector3 moveVector;
        if (Mathf.Epsilon > wishSqr)
        {
            moveVector = Vector3.zero;
        }
        else
        {
            float dot = velocity.x * wishDir.x + velocity.y * wishDir.y + velocity.z * wishDir.z;
            moveVector = new Vector3(dot * wishDir.x / wishSqr, dot * wishDir.y / wishSqr, dot * wishDir.z / wishSqr);
        }
        this.ps.startSpeed = moveVector.magnitude + 15f;

        if (this.nextHitboxTime > MyTime.time) return;
        this.nextHitboxTime = MyTime.time + this.hitboxCooldown;

        HashSet<Collider> hits = RaycastUtility.ConeCastNew(this.transform.position, this.attackDir, this.range, 30f);
        foreach (Collider collider in hits) this.HitEnemy(collider);
    }

    public bool HitEnemy(Collider collider)
    {
        float lastHit;
        if (this.enemyHitCooldowns.TryGetValue(collider, out lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (EnemyManager.Instance.GetEnemy(collider, out enemy) && !enemy.IsDead())
        {
            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            Vector3 closestPoint = collider.ClosestPoint(this.transform.position);
            EffectManager.Instance.EnemyHitEffect(closestPoint, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
            this.enemyHitCooldowns[collider] = MyTime.time;
            return true;
        }
        return false;
    }

    public override void OnStatUpdate(EStat stat)
    {
        switch (stat)
        {
            case EStat.SizeMultiplier:
                this.scaleTimer = 0f;
                this.oldScale = this.scale;
                this.range = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * 8f;
                float size = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
                this.scale = size + size;
                return;
            case EStat.DurationMultiplier:
                this.duration = WeaponUtility.GetDuration(this.weaponBase);
                return;
            case EStat.ProjectileSpeedMultiplier:
                this.rotationSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * 1500f;
                return;
            case EStat.DamageMultiplier:
            case EStat.Unused0:
            case EStat.EffectDurationMultiplier:
                return;
            case EStat.AttackSpeed:
                this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
                this.minCooldown = this.weaponBase.weaponData.endCooldown * 0.5f;
                if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
                return;
            default:
                return;
        }
    }
}

public partial class ProjectilePoisonFlask : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        if (this.explosionSizeDefault.sqrMagnitude >= 1e-10f)
        {
            return this.PjA_InitBallistic(projectileIndex);
        }
        if (this.effect == null) return false;
        this.explosionSizeDefault = this.effect.transform.localScale;
        return this.PjA_InitBallistic(projectileIndex);
    }

    private bool PjA_InitBallistic(int projectileIndex)
    {
        this.transform.localScale = Vector3.one;
        this.projectileRadius = this.defaultProjectileRadius;
        Vector3 playerPosition = MyPlayer.Instance.transform.position;
        this.transform.position = playerPosition;
        this.rb.MovePosition(playerPosition);

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        float speed = Mathf.Min(this.projectileSpeed, this.maxProjectileSpeed);
        float gravity = Mathf.Abs(Physics.gravity.y);

        Vector3 targetPosition = enemy.GetCenterPosition();
        Vector3 enemyVelocity = enemy.enemyMovement.rb.velocity;
        Vector3 toTarget = targetPosition - this.transform.position;
        float distance = toTarget.magnitude;
        float travelTime = distance / speed;

        Vector3 horizontal = new Vector3(travelTime * enemyVelocity.x + toTarget.x, 0f, travelTime * enemyVelocity.z + toTarget.z);
        float horizontalDistance = horizontal.magnitude;
        Vector3 horizontalDir = horizontal.normalized;

        float verticalOffset = travelTime * enemyVelocity.y + toTarget.y;
        float discriminant = speed * speed * (speed * speed) - ((verticalOffset + verticalOffset) * (speed * speed) + gravity * horizontalDistance * horizontalDistance) * gravity;

        float angle;
        if (discriminant >= 0f)
        {
            float root = Mathf.Sqrt(discriminant);
            float angle1 = Mathf.Atan((root + speed * speed) / (gravity * horizontalDistance));
            float angle2 = Mathf.Atan((speed * speed - root) / (gravity * horizontalDistance));
            angle = Mathf.Min(angle1, angle2);
        }
        else
        {
            angle = 0.17453292f;
        }

        float cos = Mathf.Cos(angle);
        this.rb.velocity = new Vector3(horizontalDir.x * (cos * speed), Mathf.Sin(angle) * speed, horizontalDir.z * (cos * speed));
        return true;
    }

    public override void StepMovement()
    {
        Vector3 position = this.transform.position;
        Collider[] buffer = ProjectilePoisonFlask.enemyCollidersBuffer;
        int count = Physics.OverlapSphereNonAlloc(position, this.projectileRadius, buffer);

        bool hit = false;
        for (int i = 0; i < count; i++)
        {
            hit = this.CheckCollision(buffer[i], Vector3.zero);
            if (hit) break;
        }

        Vector3 moveDir = this.GetMovementDirection().normalized;
        Vector3 velocity = this.rb.velocity;
        this.projectileSpeed = Time.fixedDeltaTime * velocity.magnitude;
        if (hit) return;

        int hitCount = Physics.SphereCastNonAlloc(this.transform.position, this.projectileRadius, moveDir, ProjectileBase.raycastBuffer,
            this.projectileSpeed, (int)GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore);
        if (hitCount <= 0) return;

        Collider collider = ProjectileBase.raycastBuffer[0].collider;
        Vector3 normal = ProjectileBase.raycastBuffer[0].normal;
        this.CheckCollision(collider, normal);
    }

    public void ExplodeFlask()
    {
        this.effect.transform.SetParent(null);
        this.effect.transform.position = this.transform.position;
        this.effect.gameObject.SetActive(false);
        this.effect.gameObject.SetActive(true);
        this.effect.transform.localScale = this.explosionSizeDefault * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
        this.effect.Play();

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, WeaponUtility.GetAttackSizeMultiplier(this.weaponBase) * this.explosionRadius, out colliders);
        if (count <= 0)
        {
            this.ProjectileDone();
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            int stacks = this.GetNumPoisonStacks();
            for (int j = 0; j < stacks; j++)
            {
                enemy.AddDebuff(EDebuff.Poison, damageContainer, this.GetPoisonDuration(), 1);
            }

            this.weaponAttack.ProjectileHit(enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position), this.GetMovementDirection(), true, true);
        }
    }
}

public partial class ProjectileDice : ProjectileBasic
{
    public override bool TryInit(int projectileIndex)
    {
        this.currentTarget = null;
        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
        this.rotator.FindNewRotation();
        this.diceRoll = MyRandom.random.Next(1, 7);
        if (this.transform.localScale.x > this.maxScale)
            this.transform.localScale = this.maxScale * Vector3.one;
        return true;
    }

    public override bool CheckCollision(Collider collider, Vector3 normal)
    {
        if (collider != null && collider.gameObject != null)
        {
            int layer = collider.gameObject.layer;
            if (((int)GameManager.Instance.whatIsProjectileRaycast & (1 << layer)) == 0) return false;
            this.Hitscan(collider);
            this.ProjectileDone();
            return true;
        }
        return false;
    }

    public void Hitscan(Collider collider)
    {
        int diceRoll = this.diceRoll;
        float damage = this.weaponBase.GetValue(EStat.DamageMultiplier);
        float radius = this.explosionRadius * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        float forcedDamage = damage + (float)diceRoll;
        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, forcedDamage);
            damageContainer.element = EElement.Neutral;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction, true, first);
            first = false;
        }

        if (!FxUtility.weaponCooldowns.ContainsKey(this.weaponBase.weaponData.eWeapon))
            FxUtility.weaponCooldowns.Add(this.weaponBase.weaponData.eWeapon, 0f);
        if (MyTime.time > FxUtility.weaponCooldowns[this.weaponBase.weaponData.eWeapon])
        {
            FxUtility.weaponCooldowns[this.weaponBase.weaponData.eWeapon] = MyTime.time + this.fxCooldown;
            GameObject prefab = this.diceRoll == 6 ? this.diceFx6 : this.diceFx;
            string fxName = this.diceRoll == 6 ? this.explosionFxName : this.explosionFxName6;
            GameObject fx = PoolManager.Instance.GetProjectileDoneFx(fxName, prefab);
            if (fx != null) fx.transform.position = this.transform.position;
        }

        if (this.diceRoll == 6)
        {
            Action action = ProjectileDice.A_RollSix;
            if (action != null) action.Invoke();
        }
    }
}

public partial class ProjectileHeroSword : ProjectileBase
{
    public override void MyFixedUpdate()
    {
        if (MyTime.time > this.startTime + this.movingProjectileDuration) return;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.hitboxPos, this.projectileRadius, out colliders);
        float damageMultiplier = 0.5f;
        for (int i = 0; i < count; i++)
        {
            this.CheckColliderCustom(colliders[i], damageMultiplier);
        }

        Vector3 dir = this.movingProjectileDir.normalized;
        int hitCount = Physics.SphereCastNonAlloc(this.hitboxPos, this.projectileRadius, dir, ProjectileBase.raycastBuffer,
            MyTime.fixedDeltaTime * this.actualProjectileSpeed, (int)GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = ProjectileBase.raycastBuffer[i].collider;
            if (collider != null) this.CheckColliderCustom(collider, damageMultiplier);
        }

        this.hitboxPos = this.hitboxPos + this.movingProjectileDir * (MyTime.fixedDeltaTime * this.actualProjectileSpeed);
    }

    public override void MyUpdate()
    {
        this.transform.position = MyPlayer.Instance.transform.position + this.posOffset;
        this.movingProjectilePosition = this.movingProjectilePosition + this.movingProjectileDir * (this.actualProjectileSpeed * MyTime.deltaTime);
        this.movingProjectile.transform.position = this.movingProjectilePosition;
        this.movingProjectile.transform.rotation = this.movingProjectileRotation;
    }

    public void CheckColliderCustom(Collider collider, float damageMultiplier)
    {
        if (collider == null) return;
        if (this.hitEnemies.Contains(collider)) return;

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return;
        this.hitEnemies.Add(collider);

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
        if (damageContainer != null)
        {
            damageContainer.damage = damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(collider.ClosestPointOnBounds(this.transform.position), this.movingProjectileDir, true, true);
        }
    }
}

public partial class ProjectileShotgun : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        this.attackDir = this.GetAttackDir();
        this.forwardOffset = this.weaponBase.weaponData.spawnOffset.z;
        this.transform.position = MyPlayer.Instance.transform.position + this.attackDir * this.forwardOffset + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.transform.rotation = Quaternion.LookRotation(this.attackDir);

        this.psBulletsEmission = this.psBullets.emission;
        int burstCount = Mathf.Clamp((int)(this.weaponBase.GetValue(EStat.Projectiles) + PlayerStats.GetStat(EStat.Projectiles)) + 2, 1, 20);
        ParticleSystem.Burst burst = this.psBulletsEmission.GetBurst(0);
        burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
        this.psBulletsEmission.SetBurst(0, burst);

        this.psBullets.Play();
        this.CheckZone(this.weaponBase);
        return true;
    }

    public Vector3 GetAttackDir()
    {
        Vector3 ret = default;
        ret = MyPlayer.Instance.playerRenderer.transform.forward;
        if (MyPlayer.Instance.playerInput.aiming)
        {
            Vector3 crosshair = CrosshairUi.GetCrosshairRaycastPosition();
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(crosshair.x, crosshair.y, 0f));
            ret = ray.direction;
            RaycastHit hit;
            if (Physics.SphereCast(ray, 1f, out hit, 999f, (int)GameManager.Instance.whatIsEnemy))
            {
                Enemy enemy;
                if (!EnemyManager.Instance.GetEnemy(hit.collider, out enemy)) return ret;
                Vector3 hitPoint = hit.point;
                Vector3 enemyFeet = enemy.GetFeetPosition();
                Vector3 playerFeet = MyPlayer.Instance.GetFeetPosition();
                ret = new Vector3(hitPoint.x - playerFeet.x, enemyFeet.y - playerFeet.y, hitPoint.z - playerFeet.z).normalized;
                return ret;
            }
            else if (Physics.SphereCast(ray, 1f, out hit, 999f, (int)GameManager.Instance.whatIsGroundAndObjects))
            {
                ret = (hit.point - this.GetShootingPosition()).normalized;
                return ret;
            }
            return ret;
        }

        Enemy target = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), 0, this.weaponBase.weaponData.useVision, null);
        if (target == null) return ret;
        return (target.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
    }

    public void SetBurstCount()
    {
        this.psBulletsEmission = this.psBullets.emission;
        int burstCount = Mathf.Clamp((int)(this.weaponBase.GetValue(EStat.Projectiles) + PlayerStats.GetStat(EStat.Projectiles)) + 2, 1, 20);
        ParticleSystem.Burst burst = this.psBulletsEmission.GetBurst(0);
        burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
        this.psBulletsEmission.SetBurst(0, burst);
        this.psBullets.Play();
    }
}

public partial class ProjectileScythe : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        this.main = this.ps.main;
        this.isThisHitBig = false;
        if (ProjectileScythe.nextHitIsBig)
        {
            ProjectileScythe.nextHitIsBig = false;
            this.isThisHitBig = true;
            this.projectileRadius = this.bigHitMultiplierSize * this.projectileRadius;
            this.transform.localScale = this.bigHitMultiplierSize * this.transform.localScale;
            this.bigHitColor.a = this.main.startColor.colorMax.a;
            this.main.startColor = this.bigHitColor;
        }
        else
        {
            this.defaultColor.a = this.main.startColor.colorMax.a;
            this.main.startColor = this.defaultColor;
        }

        this.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward + Vector3.up * this.weaponBase.weaponData.spawnOffset.y;
        this.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
        this.CheckZone(this.weaponBase, this.projectileRadius, this.weaponAttack.prefabHit);
        this.useAudio = true;
        return true;
    }

    public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = default)
    {
        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        bool first = hitEffect == null;
        this.effectHits = new List<ProjectileScythe.MeleeHit>();
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction, -1f);
            if (this.isThisHitBig) damageContainer.damage = this.bigHitMultiplierDamage * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);

            this.effectHits.Add(new ProjectileScythe.MeleeHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction));

            if (!first)
            {
                this.Invoke("SpawnEffect", 0.1f);
                first = true;
            }

            if (!ProjectileScythe.nextHitIsBig && enemy.IsDead() && enemy.IsElite())
            {
                if (MyTime.time >= ProjectileScythe.nextBigHitReadyTime)
                {
                    ProjectileScythe.nextHitIsBig = true;
                    ProjectileScythe.nextBigHitReadyTime = MyTime.time + this.bigHitCooldown;
                }
            }
        }
    }
}

public partial class ProjectileExploding : ProjectileBasic
{
    public override bool TryInit(int projectileIndex)
    {
        this.currentTarget = null;
        this.exploded = false;

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetCenterPosition() - this.transform.position).normalized;
        if (!(this.direction.sqrMagnitude < 1e-10f))
        {
            this.transform.rotation = Quaternion.LookRotation(this.direction);
        }
        this.transform.position = this.transform.position + this.transform.forward * this.weaponBase.weaponData.spawnOffset.z;
        return true;
    }

    public void Hitscan(Collider collider)
    {
        float radius = this.explosionRadius * WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);

        Enemy lastEnemy = null;
        if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Enemy hitEnemy;
            lastEnemy = EnemyManager.Instance.GetEnemy(collider, out hitEnemy) ? hitEnemy : null;
        }

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, radius, out colliders);
        if (count <= 0) return;

        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy)) continue;

            float damageMultiplier = lastEnemy == null ? 1f : (lastEnemy != enemy ? 0.75f : 1f);
            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            damageContainer.damage = damageMultiplier * damageContainer.damage;
            enemy.DamageFromPlayerWeapon(damageContainer);
            this.weaponAttack.ProjectileHit(colliders[i].ClosestPoint(this.transform.position), damageContainer.direction, true, first);
            first = false;
        }
    }
}

public partial class ProjectileBlackHole : ProjectileBase
{
    public override bool TryInit(int projectileIndex)
    {
        if (this.defaultSize.sqrMagnitude < 1e-10f)
        {
            this.defaultSize = this.transform.localScale;
        }

        if (this.transform.localScale.x > this.maxSize)
        {
            this.transform.localScale = this.maxSize * Vector3.one;
        }

        Enemy enemy = EnemyTargeting.GetEnemy(this.transform.position, WeaponUtility.GetWeaponRange(this.weaponBase), projectileIndex, this.weaponBase.weaponData.useVision, null);
        if (enemy == null) return false;

        this.direction = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
        this.forwardOffset = this.projectileRadius * 1.1f + 8f;

        this.transform.position = MyPlayer.Instance.transform.position;
        this.moveTimer = 0f;
        this.desiredPosition = this.transform.position + this.direction * this.forwardOffset;
        this.startPosition = this.transform.position;
        this.nextCheckDamageTime = 0f;

        this.projectileRadius = Mathf.Min(this.projectileRadius, this.maxSize * 0.5f);
        this.startFadeTime = this.expirationTime - 0.3f;
        this.startScaleSize = Vector3.zero;

        RaycastHit hit;
        if (Physics.Raycast(this.transform.position, this.direction, out hit, this.forwardOffset, (int)GameManager.Instance.whatIsGroundAndObjects))
        {
            this.desiredPosition = hit.point - this.transform.forward * this.projectileRadius;
        }
        return true;
    }

    public void CheckDamage()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.collisionCooldown;

        Collider[] colliders;
        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.projectileRadius, out colliders);
        if (count <= 0) return;

        bool first = true;
        for (int i = 0; i < count; i++)
        {
            Enemy enemy;
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out enemy))
            {
                continue;
            }
            if (enemy.IsDead())
            {
                continue;
            }

            Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            damageContainer.knockback = 0f;
            enemy.DamageFromPlayerWeapon(damageContainer);

            if (!enemy.IsStageBoss())
            {
                enemy.enemyMovement.Suck(this.transform);
                this.suckedEnemies.Add(enemy);
            }

            EffectManager.Instance.EnemyHitEffect(colliders[i].ClosestPoint(this.transform.position), direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, first);
            first = false;
        }
    }
}

public partial class RotatingProjectiles : MonoBehaviour
{
    public void Update()
    {
        this.TryInit();
        if (this.fadeTime > this.fadeTimer)
        {
            this.fadeTimer = Mathf.Clamp01(this.fadeTimer + MyTime.deltaTime);
        }

        float fadeRatio = this.fadeTimer / this.fadeTime;
        float alpha = this.isActive ? Mathf.Clamp01(fadeRatio) : 1f - Mathf.Clamp01(fadeRatio);

        this.audioLoop.volume = alpha * this.baseLoopVolume;

        float timeRatio = Mathf.Clamp01((MyTime.time - this.startTime) / (this.endTime - this.startTime));
        if (this.amount > 0)
        {
            float angleStep = 360f / (float)this.amount;
            float distance = timeRatio * this.distance;
            for (int i = 0; i < this.amount; i++)
            {
                ParticleSystem particle = this.prefabs[i];
                Quaternion rotation = Quaternion.Euler(0f, (float)i * angleStep, 0f);
                Vector3 forward = rotation * Vector3.forward;
                float radius = MyPlayer.Instance.width + 2f + distance;
                particle.transform.localPosition = radius * forward;
                particle.transform.localScale = alpha * this.projectileScale;
            }
        }

        this.transform.Rotate(Vector3.up, this.rotationSpeed * MyTime.deltaTime, Space.Self);
    }

    public void StepHitboxes()
    {
        if (!this.isActive && this.fadeTime <= this.fadeTimer) return;

        this.debugSpheres.Clear();
        for (int i = 0; i < this.prefabs.Count; i++)
        {
            if (!this.prefabs[i].gameObject.activeInHierarchy) continue;

            Vector3 position = this.prefabs[i].transform.position;
            Collider[] colliders;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out colliders);
            for (int j = 0; j < count; j++)
            {
                this.HitEnemy(i, colliders[j]);
            }
            this.rockPositions[i] = this.prefabs[i].transform.position;
        }
    }

    public bool HitEnemy(int projectileIndex, Collider collider)
    {
        if (collider == null) return false;

        if (!this.projectileEnemiesCooldowns.ContainsKey(projectileIndex))
            this.projectileEnemiesCooldowns.Add(projectileIndex, new Dictionary<Collider, float>());

        float lastHit;
        if (this.projectileEnemiesCooldowns[projectileIndex].TryGetValue(collider, out lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return false;
        if (enemy.IsDead()) return false;

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);

        Vector3 closestPoint = collider.ClosestPoint(this.transform.position);
        EffectManager.Instance.EnemyHitEffect(closestPoint, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
        this.projectileEnemiesCooldowns[projectileIndex][collider] = MyTime.time;
        return true;
    }
}
