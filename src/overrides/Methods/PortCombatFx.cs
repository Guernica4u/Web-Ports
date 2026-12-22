using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants and branch directions were read from the machine code.
public partial class CombatExplosion
{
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
}

public partial class HealingZone
{
    public void Start()
    {
        this.RefreshStats();
        RaycastHit hit = default;
        if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 2f, GameManager.Instance.whatIsGround))
        {
            this.transform.rotation = this.transform.rotation * Quaternion.FromToRotation(this.transform.up, hit.normal);
        }
    }

    public void RefreshStats()
    {
        ItemInventory itemInventory = MyPlayer.Instance.inventory.itemInventory;
        if (itemInventory.GetAmount(EItem.Beacon) <= 0)
        {
            this.gameObject.SetActive(false);
            return;
        }
        this.radius = 5f;
        this.healPerInterval = 1f;
        ItemBase item = itemInventory.GetItem(EItem.Beacon);
        if (item is ItemBeacon beacon)
        {
            this.radius = beacon.GetRadius();
            this.healPerInterval = beacon.GetHealingPerInterval();
        }
        this.transform.localScale = Vector3.one * this.radius;
    }
}

public partial class DamageZone
{
    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            Vector3 hitPos = colliders[i].ClosestPoint(this.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPos, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, i == 0);
        }
    }
}

public partial class Lava
{
    public void UpdateBounds()
    {
        this.bounds = this.collider.bounds;
        this.lastPos = this.transform.position;
    }

    public void CheckBounds()
    {
        if ((this.transform.position - this.lastPos).sqrMagnitude < 1e-10f) return;
        this.bounds = this.collider.bounds;
        this.lastPos = this.transform.position;
    }

    public void FixedUpdate()
    {
        this.CheckBounds();
        if (!this.isPlayerUnder) return;
        if (this.nextDamageTime > MyTime.time) return;
        this.damage *= 1.15f;
        MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(this.damage, 0f, Vector3.zero, false, this.damageSource, DcFlags.BypassAll, EDamageEffect.None, null);
        this.nextDamageTime = MyTime.time + this.damageInterval;
    }

    public void Update()
    {
        if (PlayerCamera.Instance == null) return;

        bool cameraInside = this.bounds.Contains(PlayerCamera.Instance.transform.position);
        if (!this.isCameraUnder && cameraInside)
        {
            this.isCameraUnder = true;
            Action action = Lava.A_CameraEnterWater;
            if (action != null) action();
        }
        else if (this.isCameraUnder && !cameraInside)
        {
            this.isCameraUnder = false;
            Action action = Lava.A_CameraExitWater;
            if (action != null) action();
        }

        Vector3 feetPosition = MyPlayer.Instance.GetFeetPosition() + Vector3.up * 0.5f;
        bool playerInside = this.bounds.Contains(feetPosition);
        if (!this.isPlayerUnder && playerInside)
        {
            if (MyTime.time > this.nextDamageTime + 4f)
            {
                int maxHp = MyPlayer.Instance.inventory.playerHealth.maxHp;
                this.damage = Mathf.RoundToInt(Mathf.Clamp((float)maxHp * 0.05f, 0f, (float)PlayerHealth.maxMaxHp) + 1f);
            }
            this.isPlayerUnder = true;
            if (MyTime.time > this.nextSplashTime)
            {
                if (MyPlayer.Instance.playerMovement.fallSpeed < -1f)
                {
                    if (this.splashFx != null)
                    {
                        UnityEngine.Object.Instantiate<GameObject>(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                        this.nextSplashTime = MyTime.time + this.splashInterval;
                    }
                }
            }
            Action enterWater = Lava.A_PlayerEnterWater;
            if (enterWater != null) enterWater();
        }
        else if (this.isPlayerUnder && !playerInside)
        {
            this.isPlayerUnder = false;
            Action exitWater = Lava.A_PlayerExitWater;
            if (exitWater != null) exitWater();
            if (MyTime.time > this.nextSplashTime)
            {
                if (MyPlayer.Instance.playerMovement.fallSpeed > 1f)
                {
                    if (this.splashFx != null)
                    {
                        UnityEngine.Object.Instantiate<GameObject>(this.splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
                        this.nextSplashTime = MyTime.time + this.splashInterval;
                    }
                }
            }
        }
    }
}

public partial class BossLamp
{
    public void Start()
    {
        this.hasPlayer = false;
        this.minimapIcon.transform.rotation = global::WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        this.circleParent.alpha = 0f;
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.startColor = this.zoneColor;
        this.startColor.a = 0f;
        this.zonePropertyBlock.SetColor("_MainColor", new Color(0f, 0f, 0f, 0f));
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
        this.zoneRadius = this.zoneRenderer.gameObject.GetComponent<SphereCollider>().bounds.extents.x + 0.25f;
    }
}

public partial class BossPylon
{
    public void Start()
    {
        this.minimapIcon.transform.rotation = global::WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        this.circleParent.alpha = 0f;
        this.zonePropertyBlock = new MaterialPropertyBlock();
        this.zoneRenderer.GetPropertyBlock(this.zonePropertyBlock);
        this.zoneColor = new Color(0f, 1f, 1f, 1f);
        this.startColor = this.zoneColor;
        this.startColor.a = 0f;
        this.zonePropertyBlock.SetColor("_MainColor", new Color(0f, 0f, 0f, 0f));
        this.zoneRenderer.SetPropertyBlock(this.zonePropertyBlock);
        this.zoneRenderer.enabled = false;
    }

    public void Complete()
    {
        this.completed = true;
        this.audioLoop.Stop();
        this.audioComplete.Play();
        this.zoneRenderer.enabled = false;
        this.circleParent.alpha = 0f;
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.finishParticles, this.transform.position, Quaternion.identity);
        if (gameObject != null)
        {
            ParticleSystem particleSystem = gameObject.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.startColor = this.zoneColor;
                this.Invoke("ScorePopup", 0.2f);
                this.minimapIcon.SetActive(false);
                this.altarIcon.SetActive(false);
                this.laser.gameObject.SetActive(false);
                this.Bury();
                Action<BossPylon> action = BossPylon.A_Charged;
                if (action != null) action(this);
            }
        }
    }
}

public partial class BossOrb
{
    public void UpdateMoving()
    {
        if (this.moveTimer >= 1f) return;
        float previousEased = Easing.InOutQuad(this.moveTimer);
        this.moveTimer = Mathf.Clamp01(this.moveTimer + MyTime.fixedDeltaTime / this.moveOverSeconds);
        if (this.moveTimer <= 0f || MyTime.fixedDeltaTime <= 0f) return;

        float eased = Easing.InOutQuad(this.moveTimer);
        float castDistance = this.moveDist * (eased - previousEased);
        Vector3 direction = (this.toPosition - this.fromPosition).normalized;
        // the compiled code normalizes the already-normalized direction a second time
        Vector3 rayDirection = direction.normalized;
        if (Physics.SphereCast(this.rb.position, this.collider.radius, rayDirection, out RaycastHit hit, castDistance, GameManager.Instance.whatIsGroundAndObjects))
        {
            rayDirection = Vector3.up;
        }
        this.rb.velocity = rayDirection * (castDistance / MyTime.fixedDeltaTime);
        if (this.moveTimer >= 1f)
        {
            this.rb.velocity = Vector3.zero;
            if (this.numMoves >= this.iterationsBeforeExplode) this.Explode();
        }
    }
}

public partial class BossOrbBleed
{
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        this.Explode();
        Collider[] colliders = Physics.OverlapSphere(this.rb.transform.position, this.transform.localScale.x * this.collider.radius * 1.2f, GameManager.Instance.whatIsPlayer);
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player") && colliders.Length == 0) return;

        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out _, out _, out _);
        Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        playerHealth.DamagePlayerExternal((damageMultiplier + 1f) * 18f, 20f, direction, false, "Enemy", (DcFlags)11, EDamageEffect.None, null);
        MyPlayer.Instance.inventory.statusEffects.BleedPlayer(5f);
    }
}

public partial class BossOrbShooty
{
    public void OnCollisionEnter(Collision collision)
    {
        this.explosion.SetActive(true);
        this.explosion.transform.SetParent(null);
        UnityEngine.Object.Destroy(this.gameObject);
        UnityEngine.Object.Destroy(this.trail);

        Collider[] colliders = Physics.OverlapSphere(this.rb.transform.position, this.transform.localScale.x * this.collider.radius * 1.2f, GameManager.Instance.whatIsPlayer);
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player") && colliders.Length == 0) return;

        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        float damageMultiplier = CombatScaling.GetDamageMultiplierAddition(out _, out _, out _);
        Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        playerHealth.DamagePlayerExternal((damageMultiplier + 1f) * 18f, 20f, direction, false, "Enemy", (DcFlags)11, EDamageEffect.None, null);
        MyPlayer.Instance.inventory.statusEffects.BossPoisonPlayer(8f);
    }

    public void ShootOrb()
    {
        this.isFired = true;
        this.randomSfx.Play(0f, 1f);
        Vector3 playerPosition = MyPlayer.Instance.transform.position;
        float timeToReach = Vector3.Distance(playerPosition, this.transform.position) / this.speed;
        Vector3 target = MyRandom.random.NextDouble() < 0.33 ? SpawnPositions.PredictPlayerPosition(timeToReach) : playerPosition;
        target += UnityEngine.Random.insideUnitSphere * 2f;
        Vector3 direction = (target - this.transform.position).normalized;
        this.rb.velocity = direction * this.speed;
    }
}

public partial class CombatAura
{
    public override void Init()
    {
        this.defaultColors = new Color[this.particles.Length];
        for (int i = 0; i < this.particles.Length; i++)
        {
            this.defaultColors[i] = this.particles[i].startColor;
        }
        this.defaultRadius = this.transform.localScale.x;
        this.UpdateSize();
        this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
        if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
    }

    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        int hits = 0;
        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
            if (enemy.IsDeadOrDyingNextFrame()) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);

            // at most 20 hit effects per tick; the sound only plays for the first one
            if (hits >= 20) continue;
            Vector3 hitPosition = colliders[i].ClosestPointOnBounds(MyPlayer.Instance.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, hits == 0);
            hits++;
        }
    }
}

public partial class IceAura
{
    public void RefreshParticles()
    {
        if (!this.inited)
        {
            this.emissionSmoke = this.psSmoke.emission;
            this.emissionSnow = this.psSnow.emission;
        }
        float t = Mathf.Clamp01((0.4f - this.cooldown) / 0.34f);
        ParticleSystem.Burst[] smokeBursts = new ParticleSystem.Burst[1];
        smokeBursts[0] = new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Clamp01(t) * -9f + 11f));
        this.emissionSmoke.SetBursts(smokeBursts);
        ParticleSystem.Burst[] snowBursts = new ParticleSystem.Burst[1];
        snowBursts[0] = new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Clamp01(t) * -13f + 15f));
        this.emissionSnow.SetBursts(snowBursts);
    }

    public void FixedUpdate()
    {
        if (this.nextCheckDamageTime > MyTime.time) return;
        this.nextCheckDamageTime = MyTime.time + this.cooldown;
        this.attackMuzzle.Play();

        int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.radius, out Collider[] colliders);
        if (count <= 0) return;

        bool useSfx = true;
        for (int i = 0; i < count; i++)
        {
            if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
            if (enemy.IsDeadOrDyingNextFrame()) continue;

            Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            float freezeTime = this.weaponBase.GetValue(EStat.DurationMultiplier);
            enemy.AddDebuff(EDebuff.Freeze, damageContainer, freezeTime, 1);

            Vector3 hitPosition = colliders[i].ClosestPoint(MyPlayer.Instance.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, useSfx);
            useSfx = false;
        }
    }
}

public partial class LaserBeamAttack
{
    public void StopLaser()
    {
        this.isShooting = false;
        this.linerenderer.enabled = false;
        this.laserStart.SetActive(false);
        this.laserEnd.SetActive(false);
        this.audioLoop.Stop();
        this.explosionFx.SetActive(true);
        this.explosionFx.transform.position = this.laserEnd.transform.position;
        this.target.RemoveDebuff(EDebuff.Echo, false);

        Enemy enemy = this.target;
        Vector3 direction = (this.GetBeamEnd() - MyPlayer.Instance.playerRenderer.hips.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        damageContainer.damage = WeaponUtility.GetDuration(this.weaponBase) * 3f * damageContainer.damage;
        this.target.DamageFromPlayerWeapon(damageContainer);
    }

    public Vector3 GetBeamEnd()
    {
        if (this.target == null) return MyPlayer.Instance.playerRenderer.hips.position;
        return this.target.GetCenterPosition();
    }

    public void HitEnemy(Collider collider)
    {
        if (this.target == null) return;
        if (collider == this.target.collider) return;
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHitTime) && this.hitCooldown > MyTime.time - lastHitTime) return;

        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return;
        if (enemy == null) return;
        if (enemy.IsDead()) return;

        Vector3 direction = (this.prevEnd - this.prevStart).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);

        Vector3 center = enemy.GetCenterPosition();
        Vector3 hitPoint = collider.ClosestPoint(center - direction * 5f);
        Vector3 hitPosition = hitPoint + direction * 0.5f;
        EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
        this.enemyHitCooldowns[collider] = MyTime.time;
    }

    public void FixedUpdate()
    {
        if (!this.isShooting) return;
        if (MyTime.time > this.laserStopTime)
        {
            this.StopLaser();
            return;
        }

        Vector3 start = MyPlayer.Instance.playerRenderer.hips.position;
        Vector3 end = this.GetBeamEnd();
        Vector3 delta = end - this.prevStart;
        float length = delta.magnitude;

        if (length >= Mathf.Epsilon)
        {
            int sphereCount = Physics.OverlapSphereNonAlloc(start, this.laserRadius, LaserBeamAttack.sphereHits, GameManager.Instance.whatIsEnemy);
            if (sphereCount > 0)
            {
                for (int i = 0; i < sphereCount; i++) this.HitEnemy(LaserBeamAttack.sphereHits[i]);
            }
        }

        this.halfExtents.x = this.laserRadius;
        this.halfExtents.y = this.laserRadius;
        this.halfExtents.z = length * 0.5f + this.laserRadius;
        this.center = (end + this.prevStart) * 0.5f;
        Vector3 direction = delta.normalized;
        this.rotation = Quaternion.LookRotation(direction, Vector3.up);

        int boxCount = Physics.OverlapBoxNonAlloc(this.center, this.halfExtents, LaserBeamAttack.boxHits, this.rotation, GameManager.Instance.whatIsEnemy);
        if (boxCount > 0)
        {
            for (int i = 0; i < boxCount; i++) this.HitEnemy(LaserBeamAttack.boxHits[i]);
        }

        this.prevStart = start;
        this.prevEnd = end;
    }
}

public partial class EnemyGroundSlam
{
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
}

public partial class ChunkersAttack
{
    public override void OnStatUpdate(EStat stat)
    {
        switch (stat)
        {
            case EStat.SizeMultiplier:
            {
                float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
                this.rotatingProjectiles.TryInit();
                this.rotatingProjectiles.scaleMultiplier = sizeMultiplier;
                this.rotatingProjectiles.projectileScale = this.rotatingProjectiles.defaultScale * sizeMultiplier;
                this.rotatingProjectiles.projectileRadius = sizeMultiplier * this.rotatingProjectiles.baseProjectileRadius;
                this.rotatingProjectiles.distance = this.rotatingProjectiles.projectileRadius + this.rotatingProjectiles.baseDistance + sizeMultiplier * 0.33f;
                break;
            }
            case EStat.DurationMultiplier:
                this.duration = WeaponUtility.GetDuration(this.weaponBase);
                this.rotatingProjectiles.duration = this.duration;
                break;
            case EStat.ProjectileSpeedMultiplier:
            {
                float speed = WeaponUtility.GetProjectileSpeed(this.weaponBase) * 50f;
                this.rotatingProjectiles.rotationSpeed = Mathf.Clamp(speed, 0f, this.rotatingProjectiles.maxRotationSpeed);
                break;
            }
            case EStat.DamageMultiplier:
            case EStat.AttackSpeed:
                this.cooldown = WeaponUtility.GetWeaponCooldown(this.weaponBase);
                this.minCooldown = this.weaponBase.weaponData.endCooldown * 0.1f;
                if (this.minCooldown > this.cooldown) this.cooldown = this.minCooldown;
                break;
            case EStat.Projectiles:
                this.amount = WeaponUtility.GetAttackQuantity(this.weaponBase);
                this.rotatingProjectiles.SetAmount(this.amount);
                break;
        }
    }
}

public partial class AuraAttacks
{
    public void Update()
    {
        foreach (ConstantAttack constantAttack in this.auras.Values)
        {
            if (constantAttack.IsManualRotation()) continue;
            Vector3 up = MyPlayer.Instance.playerRenderer.transform.up;
            constantAttack.transform.up = up;
            constantAttack.transform.Rotate(up, MyTime.time * 20f * constantAttack.GetAuraRotationSpeed(), Space.World);
        }
    }
}

public partial class GhostKingAttackDarkness
{
    public void FinishAttack()
    {
        Action<float> action = GhostKingAttackDarkness.A_LightIntensity;
        if (action != null) action(1f);
        this.blastSphere.SetActive(false);
        this.gameObject.SetActive(false);
        this.ReturnToPool();
    }

    public void FixedUpdate()
    {
        this.transform.position = this.enemy.transform.position;
        foreach (ParticleSystem particleSystem in this.chargeParticles)
        {
            particleSystem.transform.position = this.enemy.GetFeetPosition();
        }
        if (this.enemy.state == EEnemyState.Idle)
        {
            Action action = GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget;
            if (action != null) action();
        }

        this.timer += this.enemyDied ? -MyTime.fixedDeltaTime : MyTime.fixedDeltaTime;

        if (this.hasBlasted)
        {
            float t = Mathf.Clamp01(this.timer / this.unchargeTime);
            Action<float> lightIntensity = GhostKingAttackDarkness.A_LightIntensity;
            if (lightIntensity != null) lightIntensity(Easing.InCubic(t));
            this.blastSphere.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 500f, Mathf.Clamp01(t + t));
            if (this.timer >= this.blastToDamageDelay && !this.hasDamaged) this.BlastDamage();
            if (this.timer < this.unchargeTime) return;
        }
        else
        {
            float t = Mathf.Clamp01(this.timer / this.__field_specialAttack.attackChargeTime);
            Action<float> lightIntensity = GhostKingAttackDarkness.A_LightIntensity;
            if (lightIntensity != null) lightIntensity(Easing.InSine(1f - t));
            this.audioCharge.pitch = t * 1.25f + 0.75f;
            this.audioCharge.volume = Easing.OutCubic(t) * 0.3f + 0.3f;
            if (this.timer >= this.explodeAtTime && !this.hasBlasted)
            {
                this.hasBlasted = true;
                this.timer = 0f;
                foreach (ParticleSystem particleSystem in this.chargeParticles)
                {
                    particleSystem.enableEmission = false;
                    particleSystem.Stop();
                }
                this.blastParticles.Play();
                this.blastSphere.gameObject.SetActive(true);
                this.audioCharge.Stop();
                this.audioBlast.Play();
                PlayerCamera.Instance.shaker.Shake(this.shakePreset, 0);
            }
            if (!this.enemyDied || this.timer > 0f) return;
        }

        Action<float> finishIntensity = GhostKingAttackDarkness.A_LightIntensity;
        if (finishIntensity != null) finishIntensity(1f);
        this.blastSphere.SetActive(false);
        this.gameObject.SetActive(false);
        this.ReturnToPool();
    }
}

public partial class DesertStorm
{
    public void FadeIn()
    {
        if (this.fogOfWarMaterial == null)
        {
            this.fogOfWarMaterial = this.fogOfWarRenderer.material;
            this.audioVolume = this.audio.volume;
        }
        this.gameObject.SetActive(true);
        this.isStorm = true;
        this.fogOfWarRenderer.enabled = true;
        this.oldFogValue = RenderSettings.fogDensity;
        Color fogColor = RenderSettings.fogColor;
        this.oldFogColor = fogColor;
        this.fadeTime = 0f;
        this.stormColor = new Color(
            Mathf.Lerp(fogColor.r, 0f, 0.65f),
            Mathf.Lerp(fogColor.g, 0f, 0.65f),
            Mathf.Lerp(fogColor.b, 0f, 0.65f),
            Mathf.Lerp(fogColor.a, 1f, 0.65f));
        this.audio.volume = 0f;
        this.audio.Play();
        foreach (ParticleSystem particleSystem in this.stormParticles)
        {
            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.enabled = true;
        }
    }

    public void FadeOut()
    {
        this.fadeTime = 0f;
        this.isStorm = false;
        foreach (ParticleSystem particleSystem in this.stormParticles)
        {
            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.enabled = false;
        }
    }
}

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
    public partial class ConstantAttack
    {
        public void Awake()
        {
            PlayerStatsNew.A_StatUpdate += this.OnStatUpdate;
            WeaponBase.A_WeaponStatUpdate += this.OnWeaponStatUpdate;
        }

        public void OnDestroy()
        {
            PlayerStatsNew.A_StatUpdate -= this.OnStatUpdate;
            WeaponBase.A_WeaponStatUpdate -= this.OnWeaponStatUpdate;
        }
    }

    public partial class AegisAttack
    {
        public void UseShield(Vector3 enemyFeetPosition)
        {
            float sizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(this.weaponBase);
            Vector3 position = enemyFeetPosition + Vector3.up * this.transform.localPosition.y;
            Vector3 direction = position - this.transform.position;

            foreach (Transform particle in this.particles)
            {
                particle.transform.localScale = Vector3.one * 5f * sizeMultiplier;
            }
            this.rootParticles.gameObject.SetActive(true);
            this.rootParticles.transform.rotation = Quaternion.LookRotation(direction);
            this.rootParticles.Play();

            List<Collider> colliders = RaycastUtility.ConeCastAll(this.transform.position, direction, sizeMultiplier * 10f, 60f);
            bool useSfx = true;
            foreach (Collider collider in colliders)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
                enemy.DamageFromPlayerWeapon(damageContainer);
                Vector3 hitPosition = collider.ClosestPoint(this.transform.position);
                EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, useSfx);
                useSfx = false;
            }

            this.currentAmount--;
            this.aegisRenderer.SetAmount(this.currentAmount);
            if (this.currentAmount <= 0)
            {
                this.renderer.gameObject.SetActive(false);
                this.isActive = false;
            }
            this.shieldUseSfx.Play(0f, 1f);
            float cooldown = Mathf.Max(WeaponUtility.GetWeaponCooldown(this.weaponBase), this.minAegisCooldown);
            this.shieldReadyAtTime = cooldown + MyTime.time;
            this.nextAmountTime = WeaponUtility.GetWeaponCooldown(this.weaponBase) * 1.5f + MyTime.time;
            Action<int> action = AegisAttack.A_Used;
            if (action != null) action(this.currentAmount);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class Firefield
    {
        public void Set(Vector3 pos, Vector3 fallbackPos, float radius, float duration, float damage, WeaponBase weaponBase, string damageSource)
        {
            this.damageSource = damageSource;
            this.weaponBase = weaponBase;
            this.spawnRadius = radius;
            this.damage = Mathf.Clamp(damage, 1f, float.MaxValue);
            this.transform.position = pos;

            RaycastHit hit = default;
            if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out hit, 9999f, GameManager.Instance.whatIsGroundAndObjects))
            {
                this.transform.position = hit.point + hit.normal * 0.05f;
                this.normal = hit.normal.normalized;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.forward, hit.normal).normalized;
                this.transform.rotation = Quaternion.LookRotation(projected, hit.normal);
            }
            else
            {
                this.transform.position = fallbackPos + Vector3.up * 0.05f;
            }

            this.transform.localScale = Vector3.zero;
            this.aliveTime = duration;
            this.spawnTime = MyTime.time;
        }

        public void FixedUpdate()
        {
            if ((object)this.weaponBase == null && MyTime.time > this.aliveTime + this.spawnTime)
            {
                this.gameObject.SetActive(false);
                PoolManager.Instance.firefieldPool.Release(this.gameObject);
            }
            this.CheckDamage();
        }

        public bool IsWeaponAttack()
        {
            return (object)this.weaponBase != null;
        }

        public void CheckDamage()
        {
            if (this.nextCheckDamageTime > MyTime.time) return;
            this.nextCheckDamageTime = MyTime.time + this.collisionCooldown;

            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, this.transform.position, this.GetHitboxRadius(), out Collider[] colliders);
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                if (!Firefield.numTimesEnemiesHitThisTick.ContainsKey(colliders[i]))
                    Firefield.numTimesEnemiesHitThisTick.Add(colliders[i], 0);
                Firefield.numTimesEnemiesHitThisTick[colliders[i]]++;
                Firefield.hasDamage = true;
            }
        }

        public void TryPopDamage()
        {
            if (!Firefield.hasDamage) return;
            Firefield.hasDamage = false;

            int hitIndex = 0;
            foreach (KeyValuePair<Collider, int> entry in Firefield.numTimesEnemiesHitThisTick)
            {
                bool found = EnemyManager.Instance.collidersToEnemies.TryGetValue(entry.Key, out Enemy enemy);
                if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
                if (enemy != null && enemy.IsDeadOrDyingNextFrame()) continue;
                if (!found) continue;

                Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
                DamageContainer damageContainer;
                if (this.weaponBase != null)
                {
                    damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
                    damageContainer.damage *= (float)entry.Value;
                    enemy.DamageFromPlayerWeapon(damageContainer);
                }
                else
                {
                    this.recycledDx.Reuse(0f, this.damageSource);
                    this.recycledDx.damage = this.damage;
                    this.recycledDx.element = EElement.Fire;
                    this.recycledDx.enemy = enemy;
                    this.recycledDx.damage *= (float)entry.Value;
                    enemy.DamageFromPlayerWeapon(this.recycledDx);
                    damageContainer = this.recycledDx;
                }
                Firefield.damageThisTick += damageContainer.damage;
                EffectManager.Instance.EnemyHitEffect(
                    enemy.GetCenterPosition() + UnityEngine.Random.insideUnitSphere * 0.5f,
                    direction, enemy != null, EWeapon.Flamewalker, null, hitIndex == 0);
                hitIndex++;
            }
            Firefield.numTimesEnemiesHitThisTick.Clear();
        }

        public void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(this.transform.position + Vector3.up * this.GetEffectiveRadius(), this.GetEffectiveRadius());
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(this.transform.position + this.normal * this.GetEffectiveRadius(), this.GetEffectiveRadius());
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(this.transform.position + this.normal * this.GetHitboxRadius(), this.GetHitboxRadius());
        }
    }
}

public partial class ProjectileBanana
{
    public bool HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }
        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return false;

        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy,
            new Vector3(-this.dirToPlayer.x, -this.dirToPlayer.y, -this.dirToPlayer.z), -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);
        ProjectileBanana.damageThisTick += damageContainer.damage;
        Vector3 hitPosition = collider.ClosestPoint(this.transform.position);
        this.weaponAttack.ProjectileHit(hitPosition, this.GetMovementDirection(), true, true);
        this.enemyHitCooldowns[collider] = MyTime.time;
        return true;
    }
}

public partial class ProjectileDragonsBreath
{
    public bool HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }
        if (EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) && !enemy.IsDead())
        {
            Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            Vector3 hitPosition = collider.ClosestPoint(this.transform.position);
            EffectManager.Instance.EnemyHitEffect(hitPosition, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
            this.enemyHitCooldowns[collider] = MyTime.time;
            return true;
        }
        return false;
    }
}

public partial class ProjectileWhirlwind
{
    public bool HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return false;
        }
        if (EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) && !enemy.IsDead())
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

public partial class RotatingProjectiles
{
    public bool HitEnemy(int projectileIndex, Collider collider)
    {
        if (collider == null) return false;
        if (!this.projectileEnemiesCooldowns.ContainsKey(projectileIndex))
            this.projectileEnemiesCooldowns.Add(projectileIndex, new Dictionary<Collider, float>());
        if (this.projectileEnemiesCooldowns[projectileIndex].TryGetValue(collider, out float lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }
        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return false;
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

public partial class XpDamager
{
    public void HitEnemy(Collider collider)
    {
        if (this.enemyHitCooldowns.TryGetValue(collider, out float lastHit))
        {
            if (this.hitCooldown > MyTime.time - lastHit) return;
        }
        if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) return;
        if (enemy == null) return;
        if (enemy.IsDead()) return;

        this.enemyHitCooldowns[collider] = MyTime.time;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(XpDamager.reuseDc, this.damage, ItemShatteredWisdom.procCoefficient, XpDamager.damageSource, this.dir, enemy);
        XpDamager.reuseDc = damageContainer;
        enemy.DamageFromPlayerOther(XpDamager.reuseDc);
        EffectManager.Instance.EnemyHitEffect(this.transform.position, this.dir, enemy != null, EWeapon.None, null, true);
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
    public partial class ProjectileBase
    {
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
            Vector3 direction = this.GetMovementDirection().normalized;
            DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, this, enemy, direction, -1f);
            enemy.DamageFromPlayerWeapon(damageContainer);
            if (enemy.IsDead()) this.lastHitEnemy = null;

            this.weaponAttack.ProjectileHit(collider.ClosestPoint(this.transform.position), this.GetMovementDirection(), true, true);
            if (this.bounces++ >= this.maxBounces) this.ProjectileDone();

            if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.None)
            {
                if (this.weaponBase.weaponData.canBounce)
                {
                    this.FindMovementDirection();
                    if ((this.direction - Vector3.zero).sqrMagnitude < 1e-10f) this.ProjectileDone();
                }
            }
            else if (this.weaponBase.weaponData.amplificationMode == EAmplificationMode.Pierce)
            {
                this.hitEnemies.Add(collider);
            }
            return true;
        }
    }
}

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
    public partial class EnemyProjectileMud
    {
        public void SpawnHitEffect()
        {
            this.preParticles.gameObject.SetActive(false);
            this.hitEffect.SetActive(true);
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 8f, direction, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
                MyPlayer.Instance.inventory.statusEffects.SlowPlayer(3f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
    }
}

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
    public partial class EnemySpecialAttackFollowing
    {
        public void SpawnHitEffect(Vector3 pos)
        {
            GameObject effectPrefab = this.GetEffectPrefab();
            if (effectPrefab != null)
            {
                effectPrefab.transform.position = pos;
                effectPrefab.SetActive(true);
                effectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            }
            if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
            }
            this.numSpawned++;
            if (this.numSpawned >= this.numHits) this.ReturnToPool();
        }
    }

    public partial class EnemySpecialAttackPrefabSingle
    {
        public void SpawnHitEffect()
        {
            GameObject effectPrefab = PoolManager.Instance.GetEnemyAttackFx(this);
            if (effectPrefab != null)
            {
                effectPrefab.transform.position = this.transform.position;
                effectPrefab.SetActive(true);
                effectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            }
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = this.__field_specialAttack.GetDamage(this.enemy);
                int flags = ((int)this.enemy.enemyFlag & 32) != 0 ? 11 : (this.enemy.__field_enemyData.enemyName != EEnemy.GhostKing ? 3 : 11);
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", (DcFlags)flags, EDamageEffect.None, null);
                if (this.eAttack == EEnemyAttack.PoisonSpikes) MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
    }
}

public partial class EnemySpecialAttackHitscanMultiple
{
    public void SpawnHitEffect(Vector3 pos, Vector3 dir)
    {
        GameObject effectPrefab = this.GetEffectPrefab();
        if (effectPrefab != null)
        {
            effectPrefab.SetActive(true);
            effectPrefab.transform.position = pos;
            effectPrefab.transform.rotation = Quaternion.LookRotation(dir);
        }
        if (Physics.SphereCast(new Ray(pos, dir.normalized), this.__field_specialAttack.attackRadius, this.maxRange, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 5f, dir, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
            if (this.eAttack == EEnemyAttack.PoisonSpikeProjectiles) MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }
}

public partial class EnemySpecialAttackManyRandom
{
    public void SpawnHitEffect(Vector3 pos)
    {
        GameObject effectPrefab = this.GetEffectPrefab();
        if (effectPrefab != null)
        {
            effectPrefab.transform.position = pos;
            effectPrefab.SetActive(true);
            effectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        }
        if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
            if (this.eAttack == EEnemyAttack.PoisonSpikes) MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }
}

public partial class EnemySpecialAttackPrefabMulti
{
    public void SpawnHitEffect(Vector3 pos)
    {
        GameObject effectPrefab = this.GetEffectPrefab();
        if (effectPrefab != null)
        {
            effectPrefab.transform.position = pos;
            effectPrefab.SetActive(true);
            effectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        }
        if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
        }
        int num = this.numSpawned;
        this.numSpawned = num + 1;
        if (num + 1 >= this.numHits * this.numLines) this.ReturnToPool();
    }
}
