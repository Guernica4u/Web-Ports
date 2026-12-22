using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code (native x64).
// Every "grounded" block raycasts from position + up*99 (or *999 for the cactus) straight down.
namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
    public abstract partial class EnemySpecialAttackPrefab
    {
        public void Awake()
        {
            Enemy.A_EnemyReleasedFromPool += this.OnEnemyDied;
        }

        public void OnDestroy()
        {
            Enemy.A_EnemyReleasedFromPool -= this.OnEnemyDied;
        }

        public sealed partial class _WaitForSecondsCustom_d__18
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this._timer_5__2 = 0f;
                }
                else if (state != 1)
                {
                    return false;
                }
                this.__1__state = -1;
                if (!(this.time > this._timer_5__2)) return false;
                this.__2__current = null;
                this._timer_5__2 += MyTime.deltaTime;
                this.__1__state = 1;
                return true;
            }
        }
    }

    public partial class EnemySpecialAttackFollowing
    {
        public override void Init()
        {
            this.numSpawned = 0;
            this.attackEffectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            this.StartCoroutine(this.DoAttack());
        }

        public void SpawnHitEffect(Vector3 pos)
        {
            GameObject effect = this.GetEffectPrefab();
            if (effect != null)
            {
                effect.transform.position = pos;
                effect.SetActive(true);
                effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            }
            if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
            }
            this.numSpawned++;
            if (this.numSpawned >= this.numHits) this.ReturnToPool();
        }

        public sealed partial class _DoAttack_d__5
        {
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                EnemySpecialAttackFollowing self = this.__4__this;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this._i_5__2 = 0;
                }
                else if (state == 1)
                {
                    this.__1__state = -1;
                    if (self.delayBetweenHits > this._elapsed_5__3)
                    {
                        this._elapsed_5__3 += MyTime.deltaTime;
                        this.__2__current = null;
                        this.__1__state = 1;
                        return true;
                    }
                    this._i_5__2++;
                }
                else
                {
                    return false;
                }
                while (true)
                {
                    if (this._i_5__2 >= self.numHits) return false;
                    EnemySpecialAttackFollowing.__c__DisplayClass5_0 display = new EnemySpecialAttackFollowing.__c__DisplayClass5_0();
                    display.__4__this = self;
                    Vector3 pos = MyPlayer.Instance.transform.position;
                    if (self.predictive) pos += MyPlayer.Instance.playerMovement.GetVelocity() * self.__field_specialAttack.attackChargeTime;
                    if (self.grounded)
                    {
                        RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                        pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                    }
                    display.pos = pos;
                    self.CreateWarningSphere(pos, new Action(display._DoAttack_b__0));
                    this._elapsed_5__3 = 0f;
                    if (!(self.delayBetweenHits > this._elapsed_5__3))
                    {
                        this._i_5__2++;
                        continue;
                    }
                    this._elapsed_5__3 += MyTime.deltaTime;
                    this.__2__current = null;
                    this.__1__state = 1;
                    return true;
                }
            }
        }
    }

    public partial class EnemySpecialAttackPrefabSingle
    {
        public override void Init()
        {
            Vector3 position = MyPlayer.Instance.transform.position;
            if (this.predictive) position += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
            if (this.grounded)
            {
                RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                if (hits.Length != 0)
                    position = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
            }
            this.circleWarning = EffectManager.Instance.WarningSphere(position, this.__field_specialAttack.attackRadius, this.__field_specialAttack.attackChargeTime, new Action(this.SpawnHitEffect));
            this.transform.position = position;
        }

        public void SpawnHitEffect()
        {
            GameObject effect = PoolManager.Instance.GetEnemyAttackFx(this);
            if (effect != null)
            {
                effect.transform.position = this.transform.position;
                effect.SetActive(true);
                effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            }
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = this.__field_specialAttack.GetDamage(this.enemy);
                DcFlags flags = (this.enemy.enemyFlag & EEnemyFlag.FinalBoss) != 0 ? (DcFlags)11
                    : this.enemy.__field_enemyData.enemyName != EEnemy.GhostKing ? (DcFlags)3 : (DcFlags)11;
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", flags, EDamageEffect.None, null);
                if (this.eAttack == EEnemyAttack.PoisonSpikes)
                    MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
    }
}

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
    public partial class EnemyProjectileMud
    {
        public override void Init()
        {
            this.hitEffect.SetActive(false);
            this.preParticles.gameObject.SetActive(true);
            Vector3 position = MyPlayer.Instance.transform.position;
            if (this.predictive) position += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
            if (this.grounded)
            {
                RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                if (hits.Length != 0)
                    position = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
            }
            this.CreateWarningSphere(position, new Action(this.SpawnHitEffect));
            this.transform.position = position;
            this.slamParticles.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            this.preParticles.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
            ParticleSystem.ShapeModule shape = this.mudParticles.shape;
            shape.radius = this.__field_specialAttack.attackRadius;
        }

        public void SpawnHitEffect()
        {
            this.preParticles.gameObject.SetActive(false);
            this.hitEffect.SetActive(true);
            if (Physics.CheckSphere(this.transform.position, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
            {
                float damage = EnemyStats.GetDamage(this.enemy) * this.__field_specialAttack.damageMultiplier;
                PlayerHealth health = MyPlayer.Instance.inventory.playerHealth;
                Vector3 direction = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
                health.DamagePlayerExternal(damage, 8f, direction, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
                MyPlayer.Instance.inventory.statusEffects.SlowPlayer(3f);
            }
            this.Invoke("ReturnToPool", 2f);
        }
    }

    public partial class SpecialAttackController
    {
        public SpecialAttackController(Enemy enemy)
        {
            this.updateRate = 1f;
            this.enemy = enemy;
            this.nextCheckTime = MyTime.time + 3f + (float)MyRandom.random.NextDouble() * this.updateRate + (float)MyRandom.random.NextDouble() * 5f;
            this.attacks = new HashSet<EnemySpecialAttack>();
            this.cooldowns = new Dictionary<EnemySpecialAttack, float>();
            foreach (EnemySpecialAttack attack in enemy.__field_enemyData.specialAttacks)
            {
                this.attacks.Add(attack);
                this.cooldowns.Add(attack, MyTime.time + attack.initialCooldown);
            }
        }

        public void Tick()
        {
            if (!SpecialAttackController.enabled) return;
            if (GameManager.Instance.IsTimeFreeze()) return;
            if (this.isAttacking)
            {
                if (!(MyTime.time > this.attackOverAtTime)) return;
                this.isAttacking = false;
                this.enemy.EndSpecialAttack();
                this.nextCheckTime = MyTime.time + this.currentAttack.nextSpecialAttackCooldown;
                return;
            }
            if (this.enemy.IsTeleporting()) return;
            if (this.nextCheckTime > MyTime.time) return;
            if (this.enemy.state != EEnemyState.Default) return;
            this.nextCheckTime = MyTime.time + this.updateRate;
            foreach (EnemySpecialAttack attack in this.attacks.OrderBy(a => a.priority).ThenBy(_ => MyRandom.random.Next()))
            {
                if (Application.isEditor && !attack.isEnabled) continue;
                if (this.cooldowns[attack] > MyTime.time) continue;
                if (this.enemy.enemyMovement.distanceToTarget > attack.triggerDistance) continue;
                this.UseSpecialAttack(attack);
                return;
            }
        }
    }
}

public partial class EnemySpecialAttackCactusProjectile
{
    public override void Init()
    {
        this.transform.position = this.enemy.GetCenterPosition();
        this.startPos = this.transform.position;
        this.timer = 0f;
        this.trailRenderer.Clear();
        this.impactPos = MyPlayer.Instance.transform.position;
        if (this.predictive) this.impactPos += MyPlayer.Instance.playerMovement.GetVelocity() * this.__field_specialAttack.attackChargeTime;
        if (this.grounded)
        {
            RaycastHit[] hits = Physics.RaycastAll(this.impactPos + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGround);
            RaycastHit hit = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true);
            this.impactPos = hit.point;
        }
        this.CreateWarningSphere(this.impactPos, new Action(this.SpawnHitEffect));
        this.transform.position = this.impactPos;
    }
}

public partial class EnemySpecialAttackHitscanMultiple
{
    public void SpawnHitEffect(Vector3 pos, Vector3 dir)
    {
        GameObject effect = this.GetEffectPrefab();
        if (effect != null)
        {
            effect.SetActive(true);
            effect.transform.position = pos;
            effect.transform.rotation = Quaternion.LookRotation(dir);
        }
        if (Physics.SphereCast(new Ray(pos, dir.normalized), this.__field_specialAttack.attackRadius, out RaycastHit hit, this.maxRange, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 5f, dir, false, "Enemy", (DcFlags)3, EDamageEffect.None, null);
            if (this.eAttack == EEnemyAttack.PoisonSpikeProjectiles)
                MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }
}

public partial class EnemySpecialAttackManyRandom
{
    public void SpawnHitEffect(Vector3 pos)
    {
        GameObject effect = this.GetEffectPrefab();
        if (effect != null)
        {
            effect.transform.position = pos;
            effect.SetActive(true);
            effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        }
        if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
            if (this.eAttack == EEnemyAttack.PoisonSpikes)
                MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numToSpawn) this.ReturnToPool();
    }

    public sealed partial class _DoAttack_d__8
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                EnemySpecialAttackManyRandom self = this.__4__this;
                EnemySpecialAttackManyRandom.__c__DisplayClass8_0 display = new EnemySpecialAttackManyRandom.__c__DisplayClass8_0();
                this.__8__1 = display;
                display.__4__this = self;
                display.playerPos = MyPlayer.Instance.transform.position;
                if (self.predictive) display.playerPos += MyPlayer.Instance.playerMovement.GetVelocity() * self.__field_specialAttack.attackChargeTime;
                if (self.grounded)
                {
                    RaycastHit[] hits = Physics.RaycastAll(display.playerPos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                    if (hits.Length != 0) display.playerPos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                }
                self.CreateWarningSphere(display.playerPos, display._DoAttack_b__0);
                self.numToSpawn++;
                this.__2__current = self.WaitForSecondsCustom(self.delayBetweenCircles);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                EnemySpecialAttackManyRandom self = this.__4__this;
                this._step_5__2 = self.__field_specialAttack.attackRadius * 2f + self.margin;
                this._i_5__3 = 1;
            }
            else if (state == 2)
            {
                this._i_5__3++;
                this.__1__state = -1;
            }
            else
            {
                return false;
            }
            EnemySpecialAttackManyRandom owner = this.__4__this;
            if (this._i_5__3 > owner.circles) return false;
            float radius = (float)this._i_5__3 * this._step_5__2;
            int count = Math.Max(1, (int)Math.Ceiling((double)(radius * 6.2831855f / this._step_5__2)));
            for (int i = 0; i < count; i++)
            {
                EnemySpecialAttackManyRandom.__c__DisplayClass8_1 display2 = new EnemySpecialAttackManyRandom.__c__DisplayClass8_1();
                display2.CS___8__locals1 = this.__8__1;
                float angle = ((float)i / (float)count + (float)i / (float)count) * Mathf.PI;
                display2.pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius + display2.CS___8__locals1.playerPos;
                if (owner.grounded)
                {
                    RaycastHit[] hits = Physics.RaycastAll(display2.pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                    if (hits.Length != 0) display2.pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                }
                owner.CreateWarningSphere(display2.pos, display2._DoAttack_b__1);
                owner.numToSpawn++;
            }
            this.__2__current = owner.WaitForSecondsCustom(owner.delayBetweenCircles);
            this.__1__state = 2;
            return true;
        }
    }
}

public partial class EnemySpecialAttackPrefabMulti
{
    public override void Init()
    {
        this.numSpawned = 0;
        this.attackEffectPrefab.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        this.StartCoroutine(this.DoAttack());
    }

    public void SpawnHitEffect(Vector3 pos)
    {
        GameObject effect = this.GetEffectPrefab();
        if (effect != null)
        {
            effect.transform.position = pos;
            effect.SetActive(true);
            effect.transform.localScale = Vector3.one * this.__field_specialAttack.attackRadius;
        }
        if (Physics.CheckSphere(pos, this.__field_specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
        {
            float damage = this.__field_specialAttack.GetDamage(this.enemy);
            MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, false, "Enemy", this.GetDamageFlags(), EDamageEffect.None, null);
        }
        this.numSpawned++;
        if (this.numSpawned >= this.numHits * this.numLines) this.ReturnToPool();
    }

    public sealed partial class _DoAttack_d__7
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                EnemySpecialAttackPrefabMulti self = this.__4__this;
                Vector3 feet = self.enemy.GetFeetPosition();
                Vector3 direction = (MyPlayer.Instance.transform.position - feet).normalized;
                this._positionsList_5__2 = new List<Vector3>[self.numHits];
                for (int i = 0; i < self.numHits; i++) this._positionsList_5__2[i] = new List<Vector3>();

                float spacing = self.__field_specialAttack.attackRadius * 2f;
                float startAngle = (float)((1 - self.numLines) * self.degreesBetweenLines) * 0.5f;
                for (int line = 0; line < self.numLines; line++)
                {
                    Quaternion rotation = Quaternion.Euler(0f, (float)(line * self.degreesBetweenLines) + startAngle, 0f);
                    Vector3 lineDir = rotation * direction;
                    Vector3 lineStart = feet + lineDir * self.__field_specialAttack.attackRadius;
                    for (int hit = 0; hit < self.numHits; hit++)
                    {
                        Vector3 pos = lineDir * ((float)hit * spacing * self.hitsSpacingMultiplier) + lineStart;
                        if (self.grounded)
                        {
                            RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
                            if (hits.Length != 0) pos = SpawnPositions.FindHitClosestToPlayerY(hits, out bool foundPosition, true).point;
                        }
                        this._positionsList_5__2[hit].Add(pos);
                    }
                }
                this._i_5__3 = 0;
            }
            else if (state == 1)
            {
                this.__1__state = -1;
                this._i_5__3++;
            }
            else
            {
                return false;
            }
            if (this._i_5__3 >= this.__4__this.numHits) return false;
            foreach (Vector3 position in this._positionsList_5__2[this._i_5__3])
            {
                EnemySpecialAttackPrefabMulti.__c__DisplayClass7_0 display = new EnemySpecialAttackPrefabMulti.__c__DisplayClass7_0();
                display.__4__this = this.__4__this;
                display.pos = position;
                this.__4__this.CreateWarningSphere(display.pos, display._DoAttack_b__0);
            }
            this.__2__current = this.__4__this.WaitForSecondsCustom(this.__4__this.delayBetweenHits);
            this.__1__state = 1;
            return true;
        }
    }
}

public partial class EnemySpecialAttackSpinningLasers
{
    public void FixedUpdate()
    {
        if (MyTime.time >= this.overAtTime)
        {
            this.ReturnToPool();
            this.gameObject.SetActive(false);
            return;
        }
        float elapsed = MyTime.time - this.startedAtTime;
        if (this.audioFadeTime > elapsed)
        {
            float t = Mathf.Clamp01(elapsed / this.audioFadeTime);
            this.audio.volume = this.defaultVolume * t;
            this.laserLength = this.maxLaserLength * Mathf.Clamp01(Easing.InCirc(t));
        }
        else if (MyTime.time >= this.overAtTime - this.audioFadeTime)
        {
            float t = Mathf.Clamp01((MyTime.time - (this.overAtTime - this.audioFadeTime)) / this.audioFadeTime);
            this.audio.volume = (0f - this.defaultVolume) * t + this.defaultVolume;
            this.laserLength = (0f - this.maxLaserLength) * t + this.maxLaserLength;
        }
        else
        {
            this.audio.volume = this.defaultVolume;
            this.laserLength = this.maxLaserLength;
        }
        this.rb.MovePosition(this.enemy.GetCenterPosition() + Vector3.down * this.enemy.meshHeight * 0.15f);
        this.RotationStuff();
        foreach (Transform laser in this.lasers)
        {
            if (Physics.Raycast(laser.position, laser.forward, out RaycastHit hit, this.laserLength, GameManager.Instance.whatIsGroundAndObjects))
                laser.localScale = new Vector3(1f, 1f, hit.distance);
            else
                laser.localScale = new Vector3(1f, 1f, this.laserLength);
        }
    }

    public void RotationStuff()
    {
        Vector3 relative = MyPlayer.Instance.transform.position - this.disk.position;
        this.disk.rotation = Quaternion.Slerp(this.disk.rotation, Quaternion.LookRotation(relative, Vector3.up), this.diskRotationSpeed * MyTime.fixedDeltaTime);
        this.spinAngle = Mathf.Repeat(this.spinAngle + this.spinSpeed * MyTime.fixedDeltaTime, 360f);

        Vector3 up = this.disk.up;
        Vector3 tangent = Vector3.ProjectOnPlane(Vector3.right, up);
        if (tangent.sqrMagnitude < 1e-06f) tangent = Vector3.ProjectOnPlane(Vector3.forward, up);
        tangent.Normalize();
        Quaternion aim = Quaternion.LookRotation(Vector3.Cross(tangent, up), up);
        Quaternion spin = Quaternion.AngleAxis(this.spinPhaseOffset + this.spinAngle, up);
        this.laserParent.SetPositionAndRotation(this.disk.position, spin * aim);
    }
}

public partial class EnemySpecialAttackTargetLaser
{
    public override void Init()
    {
        this.maxSpeed = this.defaultMaxSpeed;
        if (MapController.index == 1) this.maxSpeed *= 1.5f;
        if (MapController.index >= 2) this.maxSpeed *= 2f;
        this.speedTimer = 0f;
        this.speed = 0f;
        this.laser.transform.position = this.GetLaserPosition();
        Vector3 playerPos = MyPlayer.Instance.transform.position;
        Vector3 center = this.enemy.GetCenterPosition();
        Vector3 direction = (playerPos - center).normalized;
        float distance = (playerPos - center).magnitude;
        Vector3 midpoint = center + direction * distance * 0.5f;
        this.laser.transform.position = RaycastUtility.RayToGround(midpoint + Vector3.up * 500f, 9999f);
        this.overAtTime = MyTime.time + this.__field_specialAttack.duration;
        this.blackhole.transform.localScale = Vector3.zero;
    }

    public void FixedUpdate()
    {
        if (MyTime.time >= this.overAtTime)
        {
            this.ReturnToPool();
            this.gameObject.SetActive(false);
            return;
        }
        this.transform.position = this.GetLaserPosition();
        this.laser.transform.position = this.GetLaserPosition();
        if (1f > this.speedTimer)
        {
            this.speedTimer = Mathf.Clamp01(this.speedTimer + MyTime.fixedDeltaTime / this.timeToMaxSpeed);
            float num = Mathf.Clamp01(this.speedTimer * this.speedTimer * this.speedTimer);
            this.speed = this.maxSpeed * num;
            this.laserLength = this.maxLaserLength * num;
        }
        Quaternion target = Quaternion.LookRotation(MyPlayer.Instance.transform.position - this.laser.position);
        Quaternion current = this.laser.rotation;
        float dot = Mathf.Min(1f, Mathf.Abs(Quaternion.Dot(current, target)));
        Quaternion result;
        if (dot > 0.999999f)
        {
            result = target;
        }
        else
        {
            float angle = Mathf.Acos(dot) * 2f * 57.29578f;
            if (angle == 0f)
            {
                result = target;
            }
            else
            {
                float t = this.speed * MyTime.fixedDeltaTime / angle;
                if (t > 1f) t = 1f;
                result = Quaternion.SlerpUnclamped(current, target, t);
            }
        }
        this.laser.rotation = result;
        if (Physics.Raycast(this.laser.position, this.laser.forward, out RaycastHit hit, this.laserLength, GameManager.Instance.whatIsGroundAndObjects))
            this.laser.localScale = new Vector3(1f, 1f, hit.distance);
        else
            this.laser.localScale = new Vector3(1f, 1f, this.laserLength);
        if (Physics.Raycast(this.laser.position, this.laser.forward, out RaycastHit hitPlayer, this.laser.localScale.z, GameManager.Instance.whatIsPlayer))
            this.laser.localScale = new Vector3(1f, 1f, hitPlayer.distance + 0.5f);
        this.laserEnd.position = this.laser.position + this.laser.forward * this.laser.localScale.z;
    }
}
