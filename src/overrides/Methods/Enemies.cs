using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;

// Hand-ported from the recovered bodies.
namespace Actors.Enemies
{
    public partial class EnemyMovementRb
    {
        public void DashStart(Vector3 dir, float dashTime, float dashSpeed)
        {
            if (this.rb != null) this.rb.isKinematic = false;
            this.dashSpeed = dashSpeed;
            this.dashDirection = VectorExtensions.XZVector(dir).normalized;
            this.dashing = true;
            this.dashStopTime = dashTime + MyTime.time;
            this.rb.MoveRotation(Quaternion.LookRotation(dir));
            this.isDashingWall = false;
        }
        public void Dashing()
        {
            float y = this.rb.velocity.y, radius = this.enemy.collider.radius;
            Vector3 origin = this.enemy.GetBottomPosition() + Vector3.up * (radius * 0.75f + 0.1f);
            Vector3 dir = VectorExtensions.XZVector(this.GetTargetPosition() - this.enemy.GetCenterPosition()).normalized;
            if (Physics.SphereCast(new Ray(origin, dir), radius * 0.75f, radius + 1f, GameManager.Instance.whatIsGround)) { this.isDashingWall = true; y = 15f; }
            else
            {
                if (this.isDashingWall) y = 10f;
                this.isDashingWall = false;
                if (Physics.Raycast(new Ray(this.transform.position, Vector3.down), out RaycastHit hit, 1000f, GameManager.Instance.whatIsGround))
                    this.dashDirection = Vector3.ProjectOnPlane(this.dashDirection, hit.normal).normalized;
            }
            this.rb.velocity = new Vector3(this.dashSpeed * this.dashDirection.x, y, this.dashSpeed * this.dashDirection.z);
        }
        public void SetVelocity(Vector3 vel)
        {
            if (this.enemy.debuffs.ContainsKey(EDebuff.Stun)) this.desiredVelocity = Vector3.zero;
            else if (this.enemy.debuffs.ContainsKey(EDebuff.Freeze)) this.desiredVelocity = vel * DebuffIce.slowMultiplier;
            else this.desiredVelocity = vel;
            this.baseVelocity = this.desiredVelocity;
            this.desiredVelocity = this.baseVelocity * MyTime.__field_timeScale;
            this.rotationSpeed = MyTime.__field_timeScale * 10f;
        }
        public void FindNextPosition()
        {
            Vector3 target = this.GetTargetPosition();
            float d = this.distanceToTarget = Vector3.Distance(target, this.transform.position);
            float now = MyTime.time;
            this.nextStepTime = d < 20f || MyTime.finalSwarmTimer > 60f ? now : d < 40f ? now + 0.2f : d < 80f ? now + 0.5f : d < 150f ? now + 1f : d < 300f ? now + 3f : now + 5f;
            this.groundCheckInterval = d < 20f ? 0.5f : d < 40f ? 0.8f : d < 80f ? 1.5f : d < 150f ? 2.5f : d < 300f ? 4f : 5f;
            float spread = d < 20f ? 0f : Mathf.Min(d * 0.4f, 50f);
            Vector3 goal = target + this.offsetBias * spread, dir;
            if (this.enemy.__field_enemyData.isFlying)
            {
                goal += this.flyingOffset;
                dir = goal + Vector3.up - this.rb.position;
            }
            else dir = VectorExtensions.XZVector(goal - this.rb.position);
            this.SetVelocity(dir.normalized * this.GetSpeed());
            Vector3 look = VectorExtensions.XZVector(goal - this.enemy.GetCenterPosition());
            this.desiredRotation = look == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(look);
            this.canRotate = !this.enemy.debuffs.ContainsKey(EDebuff.Stun);
        }
        public float TryClimbWall()
        {
            if (!this.isClimbing)
            {
                if (this.nextClimbCheckTime > MyTime.time) return 0f;
                this.nextClimbCheckTime = MyTime.time + 1f + this.randomOffset;
            }
            float radius = this.enemy.collider.radius;
            Vector3 bottom = this.enemy.GetBottomPosition();
            Vector3 dir = VectorExtensions.XZVector(this.GetTargetPosition() - this.enemy.GetCenterPosition());
            RaycastHit hit;
            bool wall = this.enemy.IsImportantEnemy()
                ? Physics.SphereCast(bottom + Vector3.up * (radius * 0.75f + 0.1f), radius * 0.75f, dir, out hit, radius + 1f, GameManager.Instance.whatIsGround)
                : Physics.Raycast(bottom + Vector3.up * 0.1f, dir, out hit, radius + 1f, GameManager.Instance.whatIsGroundAndObjects);
            this.isClimbing = wall && !hit.collider.gameObject.CompareTag(this.ignoreTag);
            return this.isClimbing ? 8f : 0f;
        }
        public void MyFixedUpdate()
        {
            if (this.state == State.Sucked)
            {
                this.totalSuckTime += MyTime.fixedDeltaTime;
                if (this.totalSuckTime > this.totalSuckTimeMax) this.state = State.Normal;
            }
            if (!this.enemy.CanMove()) return;
            if (MyTime.time >= this.nextStepTime) this.FindNextPosition();
            bool flying = this.enemy.__field_enemyData.isFlying;
            float y = flying ? this.desiredVelocity.y : this.rb.velocity.y;
            if (flying && this.flyingKnockupVel > 0f)
            {
                y += this.flyingKnockupVel;
                this.flyingKnockupVel += Physics.gravity.y * MyTime.fixedDeltaTime;
            }
            float climb = this.TryClimbWall();
            if (this.isClimbing) y = climb;
            if (this.nextGroundedCheckTime <= MyTime.time)
            {
                if (flying) this.__field_grounded = false;
                else
                {
                    this.nextGroundedCheckTime = MyTime.time + this.randomGroundedCheckOffset + this.groundCheckInterval;
                    this.__field_grounded = Physics.Raycast(this.enemy.GetGroundCheckPosition(), Vector3.down, 1.5f, GameManager.Instance.whatIsGroundAndObjects);
                }
            }
            if (this.knockbackVelocity != Vector3.zero)
            {
                this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, MyTime.fixedDeltaTime * this.knockbackResetSpeed);
                if (this.knockbackVelocity.sqrMagnitude <= 1f) this.knockbackVelocity = Vector3.zero;
            }
            this.rb.velocity = new Vector3(this.knockbackVelocity.x + this.desiredVelocity.x, y, this.knockbackVelocity.z + this.desiredVelocity.z);
            if (this.state != State.Normal && this.state != State.Charmed) return;
            if (!this.canRotate) return;
            if (Mathf.Abs(this.desiredRotation.eulerAngles.y - this.rb.rotation.eulerAngles.y) > 8f)
                this.rb.MoveRotation(Quaternion.Lerp(this.rb.rotation, this.desiredRotation, Time.deltaTime * this.rotationSpeed));
        }
    }
}
namespace Assets.Scripts.Actors.Enemies
{
    public partial class Enemy
    {
        public void AddDebuffImplementation(AddDebuffContainer debuffContainer)
        {
            EDebuff e = debuffContainer.eDebuff;
            if (this.debuffCounts.ContainsKey(e) && (e & EDebuff.DebuffsWithCap) != 0)
            {
                this.debuffCounts[e]++;
                if (this.debuffCounts[e] > EnemyStats.GetCapCC()) return;
            }
            if (this.debuffs.TryGetValue(e, out EnemyDebuff d))
            {
                d.AddStacks(debuffContainer.stacks);
                int ticks = d.GetTicks(debuffContainer.duration);
                if (ticks > d.__field_ticksLeft) d.__field_ticksLeft = ticks;
                d.OnRefresh();
            }
            else
            {
                d = DebuffFactory.GetDebuff(e, this, debuffContainer.dc, debuffContainer.duration, debuffContainer.stacks);
                if (d != null) this.debuffs.Add(e, d);
            }
            this.A_DebuffAdded?.Invoke(e);
        }
        public void RemoveDebuff(EDebuff debuff, bool fromDeath)
        {
            if (!this.debuffs.TryGetValue(debuff, out EnemyDebuff d)) return;
            d.OnRemove(fromDeath);
            DebuffFactory.debuffPools[debuff].Release(d);
            this.debuffs.Remove(debuff);
            this.A_DebuffRemoved?.Invoke(debuff);
        }
        public void DebuffTick()
        {
            if (!this.gameObject.activeInHierarchy) return;
            foreach (EnemyDebuff d in this.debuffs.Values)
            {
                d.Tick();
                if (d.__field_ticksLeft <= 0) this.debuffsToRemove.Add(d.GetDebuffType());
            }
            if (this.debuffsToRemove.Count <= 0) return;
            foreach (EDebuff e in this.debuffsToRemove) this.RemoveDebuff(e, false);
            this.debuffsToRemove.Clear();
        }
        public void Charm(DamageContainer dc, float duration)
        {
            if (!this.isInvulnerable)
            {
                if (!this.debuffsToAdd.TryGetValue(EDebuff.Charm, out AddDebuffContainer c)) this.debuffsToAdd.Add(EDebuff.Charm, new AddDebuffContainer(EDebuff.Charm, dc, duration));
                else { c.duration = duration; c.stacks++; this.debuffsToAdd[EDebuff.Charm] = c; }
            }
            this.enemyMovement.state = EnemyMovementRb.State.Charmed;
            if (this.__field_target == MyPlayer.Instance.playerMovement.rb) this.__field_target = GameManager.Instance.GetPlayerMovement().rb;
            GameObject fx = PoolManager.Instance.charmPool.Get();
            if (fx != null) fx.transform.position = this.transform.position + Vector3.up * this.__field_meshHeight * 0.7f + Vector3.down;
        }
        public Vector3 GetGroundCheckPosition()
        {
            return this.transform.position + Vector3.down * this.__field_meshHeight * 0.5f + Vector3.up * 0.25f;
        }
        public void TryTeleport()
        {
            if (this.__field_hp <= 0f || (this.state != EEnemyState.Default && this.state != EEnemyState.FollowTarget)) return;
            if (this.__field_target == null || this.rb.isKinematic || GameManager.Instance.IsTimeFreeze()) return;
            if (this.nextTeleportTimeCheck > MyTime.time || this.state == EEnemyState.Teleporting) return;
            this.nextTeleportTimeCheck = MyTime.time + this.teleportCheckInterval;
            if (GameManager.Instance.__field_isCrypt || this.__field_enemyData.teleportCooldown <= 0f || this.state != EEnemyState.Default) return;
            if (!(this.enemyMovement.distanceToTarget >= this.startTeleportThresholdDistance) || !(MyTime.time >= this.__field_enemyData.teleportCooldown + this.lastTeleportTime)) return;
            // the same distance on the other side of the player
            Vector3 p = this.__field_target.position + (this.__field_target.position - this.transform.position), lo = MapInfo.mapBoundsLower, hi = MapInfo.mapBoundsUpper;
            p.x = p.x > hi.x ? hi.x - 1f : p.x < lo.x ? lo.x + 1f : p.x;
            p.z = p.z > hi.z ? hi.z - 1f : p.z < lo.z ? lo.z + 1f : p.z;
            RaycastHit[] hits = Physics.RaycastAll(p + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGroundAndObjects);
            RaycastHit hit = SpawnPositions.FindHitClosestToPlayerY(hits, out bool found, true);
            if (!found) return;
            this.lastTeleportTime = MyTime.time;
            this.StartCoroutine(this.StartTeleporting(hit.point + Vector3.up * this.__field_meshHeight * 0.5f, false));
        }
        public void InitEnemy(uint id, EnemyData enemyData, Vector3 pos, int waveNumber, EEnemyFlag flag = (EEnemyFlag)0, bool canBeElite = true, float extraSizeMultiplier = 1f)
        {
            this.deathFunctionCalled = false;
            this.gameObject.SetActive(true);
            this.gameObject.layer = LayerMask.NameToLayer("Enemy");
            this.__field_enemyData = enemyData;
            this.__field_waveNumber = waveNumber;
            this.__field_id = id;
            this.__field_spawnedAtTime = MyTime.time;
            this.isInvulnerable = false;
            this.isDyingNextFrame = false;
            this.speedMultiplier = 1f;
            this.echoDamage = 0f;
            this.enemyFlag = flag;
            this.__field_armorCurrent = 0;
            this.__field_armorMax = 0;
            this.armor = 0f;
            Enemy.A_ArmorChanged?.Invoke(this, 0, 0);
            this.__field_extraKnockbackRes = 0f;
            if (canBeElite && (this.enemyFlag & EEnemyFlag.Elite) == 0 && EnemyStats.GetEliteChance(enemyData) > MyRandom.random.NextDouble()) this.enemyFlag |= EEnemyFlag.Elite;

            float scale = PlayerStats.GetStat(EStat.EnemySizeMultiplier) * enemyData.rendererScale;
            if ((this.enemyFlag & EEnemyFlag.Elite) != 0) scale *= this.eliteScaleMultiplier;
            scale *= extraSizeMultiplier;
            this.animatedMesh.SetAnimation(enemyData.animation);
            Transform r = this.renderer.transform;
            r.localScale = Vector3.one;
            r.localRotation = Quaternion.Euler(enemyData.rendererRotationOffset);
            this.enemyRenderer.Set(enemyData);
            this.dissolve.enabled = false;
            r.localPosition = Vector3.down * (enemyData.rendererOffset.y + this.renderer.bounds.size.y * 0.5f) * scale;
            r.localPosition += new Vector3(enemyData.rendererOffset.x, 0f, enemyData.rendererOffset.z) * scale;
            r.localScale = Vector3.one * scale;
            this.__field_meshHeight = enemyData.overrideHeight > 0f ? scale * enemyData.overrideHeight : this.renderer.bounds.size.y;
            Vector3 size = this.renderer.bounds.size;
            this.__field_meshRadius = Mathf.Max(size.x, size.z);
            this.dissolve.Reset();
            this.rb.mass = enemyData.mass;
            Vector3 center = pos + Vector3.up * this.__field_meshHeight * 0.5f;
            this.transform.position = center;
            this.rb.position = center;
            this.enemyMovement.Init();
            this.collider.radius = scale * enemyData.colliderRadius;
            this.collider.height = this.__field_meshHeight;
            this.collider.center = enemyData.colliderCenter * scale;

            this.__field_hp = this.controlHp = this.maxHp = EnemyStats.GetHp(this);
            this.__field_target = GameManager.Instance.GetPlayerMovement().rb;
            this.despawnAtTime = 0f;
            this.state = EEnemyState.Default;
            this.teleportTime = Enemy.defaultTeleportTime;
            this.ClearAllDebuffs();
            this.allowSpecialAttacks = true;
            if (flag == EEnemyFlag.Boss) this.SetBoss();
            else if (flag == EEnemyFlag.StageBoss)
            {
                this.CheckStatusSymbols();
                this.teleportTime = Enemy.bossTeleportTime;
                this.enemyMovement.Init();
            }
            else if (flag == EEnemyFlag.SummonerMiniboss)
            {
                this.SetBoss();
                int n = EnemyManager.Instance.summonerController.__field_minibossCount;
                float hpMultiplier = n == 0 ? 3f : n == 1 ? 9f : n == 2 ? 20f : n == 3 ? 40f : 1f;
                this.__field_hp = this.controlHp = this.maxHp = EnemyStats.GetHp(this) * hpMultiplier;
                this.enemyMovement.Init();
                Enemy.A_HealthChange?.Invoke(this);
            }
            this.specialAttackController = enemyData.specialAttacks.Length != 0 ? new SpecialAttackController(this) : null;
            this.startTeleportThresholdDistance = UnityEngine.Random.Range(1f, 2f) * GameManager.GetEnemyTeleportDistance();
            this.teleportCheckInterval = UnityEngine.Random.Range(1, 3) * 5f;
            this.nextTeleportTimeCheck = MyTime.time + this.teleportCheckInterval;
            this.StartCoroutine(this.StartTeleporting(this.transform.position, true));
            if (enemyData.minStayAtDistance > 0f)
            {
                float k = UnityEngine.Random.Range(0.75f, 1.5f);
                this.minStayAtDistance = k * enemyData.minStayAtDistance;
                this.maxStayAtDistance = k * enemyData.maxStayAtDistance;
                this.startTeleportThresholdDistance = this.maxStayAtDistance * 1.5f;
            }
            if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
            {
                this.animatedMesh.Pause();
                this.enemyMovement.StopMovement();
            }
            this.debuffCounts = new Dictionary<EDebuff, int> { { EDebuff.Stun, 0 }, { EDebuff.Freeze, 0 } };
            this.CheckStatusSymbols();
            Enemy.A_EnemySpawned?.Invoke(this);
            if (((int)this.enemyFlag & 54) != 0) Enemy.A_TargetOfInterestSpawn?.Invoke(this);
        }
        public void MyFixedUpdate()
        {
            if (!this.gameObject.activeInHierarchy) return;
            if (this.allowSpecialAttacks) this.specialAttackController?.Tick();
            this.TryTeleport();
            if (this.__field_enemyData.despawnTime > 0f && this.despawnAtTime > 0f && MyTime.time > this.despawnAtTime && this.state != EEnemyState.Teleporting)
                this.StartCoroutine(this.Despawn());
            this.enemyMovement.MyFixedUpdate();
            EnemyBehaviour.FixedUpdate(this);
            this.VerifyPosition();
            if (this.flashing && MyTime.time > this.stopFlashTime)
            {
                this.flashing = false;
                if (this.__field_hp > 0f) this.renderer.material = this.__field_enemyData.material;
            }
            this._toAddBuffer.Clear();
            foreach (AddDebuffContainer c in this.debuffsToAdd.Values) this._toAddBuffer.Add(c);
            foreach (AddDebuffContainer c in this._toAddBuffer) this.AddDebuffImplementation(c);
            this.debuffsToAdd.Clear();
        }
    }
}
namespace Assets.Scripts.Managers
{
    public partial class EnemyManager
    {
        public bool GetEnemy(Collider collider, out Enemy enemy)
        {
            bool found = this.collidersToEnemies.TryGetValue(collider, out enemy);
            if (!found) MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?", null);
            return found && !(enemy != null && enemy.IsDeadOrDyingNextFrame());
        }
        public Enemy SpawnEnemy(EnemyData enemyData, int summonerId, bool forceSpawn, EEnemyFlag flag = (EEnemyFlag)0, bool useDirectionBias = true)
        {
            Vector3 pos = SpawnPositions.GetEnemySpawnPosition(enemyData, 50, useDirectionBias);
            return pos == SpawnPositions.INVALID_POS ? null : this.SpawnEnemy(enemyData, pos, summonerId, forceSpawn, flag, true, 1f);
        }
        public Enemy SpawnEnemy(EnemyData enemyData, Vector3 pos, int waveNumber, bool forceSpawn = false, EEnemyFlag flag = (EEnemyFlag)0, bool canBeElite = true, float extraSizeMultiplier = 1f)
        {
            if (pos == SpawnPositions.INVALID_POS) return null;
            if (!forceSpawn && this.numEnemies >= this.GetNumMaxEnemies()) return null;
            GameObject go = PoolManager.Instance.enemyPool.Get();
            if (go == null) return null;
            if (!this.gameobjectsToEnemies.TryGetValue(go, out Enemy enemy)) this.gameobjectsToEnemies.Add(go, enemy = go.GetComponent<Enemy>());
            enemy.InitEnemy(this.id++, enemyData, pos, waveNumber, flag, canBeElite, extraSizeMultiplier);
            this.enemies.Add(enemy.__field_id, enemy);
            if (!this.collidersToEnemies.ContainsKey(enemy.collider)) this.collidersToEnemies.Add(enemy.collider, enemy);
            this.waveEnemies.TryGetValue(waveNumber, out int n);
            this.waveEnemies[waveNumber] = n + 1;
            this.numEnemies++;
            return enemy;
        }
    }
}
