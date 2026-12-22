using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
    public partial class ItemBloodyCleaver
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.totalBloodmarkChance)) return;
            int count;
            if (this.bloodmarkChancePerAmount > 0f) count = (int)Math.Floor(this.totalBloodmarkChance);
            else count = 0;
            if (ItemUtility.TryProc(dc.procCoefficient, this.totalBloodmarkChance - (float)count)) count++;
            if (count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                dc.enemy.AddDebuff(EDebuff.Bloodmark, dc, 5f, 1);
            }
        }
    }

    public partial class ItemBonker
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.chance)) return;
            this.numProcsThisTick++;
            GameObject fx = PoolManager.Instance.bonkPool.Get();
            if (fx != null)
            {
                fx.transform.position = dc.enemy.transform.position + Vector3.up * dc.enemy.GetHeight() * 0.5f;
            }
            this.reuseDc.damage = this.damageMultiplier * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            this.reuseDc.damageEffect = EDamageEffect.Bonk;
            this.reuseDc.direction = dc.direction;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = dc.damage;
                this.reuseDc.enemy = enemy;
                this.reuseDc.knockback = dc.knockback * 1.25f;
                this.reuseDc.direction = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
        }
    }

    public partial class ItemDragonfire
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.element == EElement.Fire)
            {
                if (ItemUtility.TryProc(dc.procCoefficient, this.burnChance))
                {
                    dc.enemy.AddDebuff(EDebuff.Burn, dc, 3f, 1);
                }
            }
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            GameObject fx = PoolManager.Instance.firefieldPool.Get();
            if (fx == null) return;
            fx.transform.position = RaycastUtility.RayToGround(dc.enemy.GetCenterPosition(), 9999f);
            float radius = Mathf.Clamp(PlayerStats.GetStat(EStat.SizeMultiplier) * 6f, 1f, 12f);
            float duration = Mathf.Clamp(PlayerStats.GetStat(EStat.DurationMultiplier) + PlayerStats.GetStat(EStat.DurationMultiplier), 1f, 3f);
            Firefield firefield = fx.GetComponent<Firefield>();
            Vector3 pos = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            Vector3 feet = dc.enemy.GetFeetPosition();
            firefield.Set(pos, feet, radius, duration, dc.damage, null, this.damageSource);
        }
    }

    public partial class ItemEagleClaw
    {
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.enemy != null && dc.enemy.enemyMovement != null && dc.enemy.enemyMovement.__field_grounded) return;
            if (itemAttackModifier == null) throw new NullReferenceException();
            itemAttackModifier.AddAdditive(this.damageAddition);
        }
    }

    public partial class ItemGlovesPower
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.readyAtTime > MyTime.time) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            Vector3 center = dc.enemy.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            if (num <= 0) return;
            this.readyAtTime = MyTime.time + this.cooldown;
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                float damage = this.GetDamage();
                Vector3 enemyPos = enemy.transform.position;
                Vector3 direction = enemyPos - MyPlayer.Instance.transform.position;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, damage, 0f, ItemGlovesPower.damageSource, direction, enemy);
                this.reuseDc.knockback = this.knockbackForce;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            if (this.fx == null)
            {
                this.fx = PoolManager.Instance.megaCritPool.Get().GetComponent<EffectPlayer>();
                this.fx.transform.SetParent(MyPlayer.Instance.feet, false);
                this.fx.transform.localPosition = Vector3.up * 0.01f;
            }
            this.fx.transform.localScale = Vector3.one * this.radius;
            this.fx.Play();
        }
    }

    public partial class ItemIceCube
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.element == EElement.Ice)
            {
                if (ItemUtility.TryProc(dc.procCoefficient, this.freezeChance))
                {
                    dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3f, 1);
                    ItemIceCube.A_FreezeEnemy?.Invoke();
                }
            }
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            GameObject fx = PoolManager.Instance.freezeFxPool.Get();
            if (fx != null)
            {
                fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            }
            this.reuseDc.damage = this.damageRatio * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            this.reuseDc.element = EElement.Ice;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            DamageContainer reuseDc = this.reuseDc;
            if (!ItemUtility.TryProc(1f, this.freezeChance)) return;
            reuseDc.enemy.AddDebuff(EDebuff.Freeze, reuseDc, 3f, 1);
            ItemIceCube.A_FreezeEnemy?.Invoke();
        }
    }

    public partial class ItemJoesDagger
    {
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc == null) throw new NullReferenceException();
            if (!dc.canProcJoe) return;
            if (this.nextProcTime > MyTime.time) return;
            if (this.executionChance <= MyRandom.random.NextDouble()) return;
            dc.damageSource = this.damageSource;
            dc.isExecute = true;
            this.joesProcs++;
            this.nextProcTime = MyTime.time + this.rollCooldown;
        }
    }

    public partial class ItemMoldyCheese
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.totalChance <= 0f) return;
            int count;
            if (this.chanceToStackPerAmount > 0f) count = (int)Math.Floor(this.totalChance);
            else count = 0;
            if (this.totalChance - (float)count > 0f)
            {
                if (dc == null) throw new NullReferenceException();
                if (ItemUtility.TryProc(dc.procCoefficient, this.totalChance - (float)count)) count++;
            }
            if (count <= 0) return;
            if (dc == null) throw new NullReferenceException();
            if (dc.enemy == null) throw new NullReferenceException();
            dc.enemy.AddDebuff(EDebuff.Poison, dc, 5f, count);
            this.procsSinceLastTick += count;
        }
    }

    public partial class ItemQuinsMask
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (this.damageSources == null) throw new NullReferenceException();
            if (!this.damageSources.Contains(dc.damageSource)) return;
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                if (enemy == null) continue;
                if (enemy.IsDead()) continue;
                this.procDc.Reuse(0f, ItemQuinsMask.damageSource);
                this.procDc.damage = this.damageSpreadMultiplier * dc.damage;
                this.procDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.procDc);
            }
            GameObject fx = PoolManager.Instance.quinMaskPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            fx.SetActive(true);
        }
    }

    public partial class ItemSluttyCannon
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            GameObject rocketObject = PoolManager.Instance.rocketPool.Get();
            if (rocketObject == null) return;
            if (!this.rocketLookup.ContainsKey(rocketObject))
            {
                Rocket rocket = rocketObject.GetComponent<Rocket>();
                this.rocketLookup.Add(rocketObject, rocket);
            }
            Rocket rocket2 = this.rocketLookup[rocketObject];
            Vector3 pos = MyPlayer.Instance.transform.position + Vector3.up;
            rocket2.Set(pos, this.damageRatio * dc.damage, 0f, null, true, this.damageSource);
        }
    }

    public partial class ItemSnek
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.poisonChanceTotal <= 0f) return;
            int count;
            if (this.poisonChancePerAmount > 0f) count = (int)Math.Floor(this.poisonChanceTotal);
            else count = 0;
            if (this.poisonChanceTotal - (float)count > 0f)
            {
                if (dc == null) throw new NullReferenceException();
                if (ItemUtility.TryProc(dc.procCoefficient, this.poisonChanceTotal - (float)count)) count++;
            }
            if (count <= 0) return;
            if (dc == null) throw new NullReferenceException();
            if (dc.enemy == null) throw new NullReferenceException();
            dc.enemy.AddDebuff(EDebuff.Poison, dc, 5f, count);
            if (!ItemUtility.TryProc(dc.procCoefficient, this.poisonBurstChanceTotal)) return;
            this.reuseDc.Reuse(0f, this.damageSource);
            this.reuseDc.damage = this.damageRatio * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            if (this.queuedExplosionEnemies == null) throw new NullReferenceException();
            this.queuedExplosionEnemies.Add(dc.enemy);
            GameObject fx = PoolManager.Instance.snekPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.collider.transform.TransformPoint(MyPlayer.Instance.transform.position);
            Vector3 fxPos = fx.transform.position;
            Vector3 dir = VectorExtensions.XZVector(MyPlayer.Instance.transform.position - dc.enemy.transform.position).normalized;
            fx.transform.position = fxPos + Vector3.up * 3f + dir * 0.75f;
            fx.SetActive(true);
        }

        public override void Tick()
        {
            if (this.queuedExplosionEnemies == null) throw new NullReferenceException();
            if (this.queuedExplosionEnemies.Count <= 0) return;
            foreach (Enemy enemy in this.queuedExplosionEnemies)
            {
                if (enemy == null) continue;
                if (enemy.IsDeadOrDyingNextFrame()) continue;
                if (!enemy.HasDebuff(EDebuff.Poison)) continue;
                int stacks = enemy.debuffs[EDebuff.Poison].GetStacks();
                if (enemy.debuffsToAdd.ContainsKey(EDebuff.Poison))
                {
                    AddDebuffContainer container = enemy.debuffsToAdd[EDebuff.Poison];
                    stacks += container.stacks;
                    enemy.debuffsToAdd.Remove(EDebuff.Poison);
                }
                float damagePerTick = DebuffPoison.GetPoisonDamagePerTick(stacks);
                int ticksLeft = enemy.debuffs[EDebuff.Poison].__field_ticksLeft;
                enemy.RemoveDebuff(EDebuff.Poison, false);
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = (float)ticksLeft * damagePerTick;
                this.reuseDc.damageEffect = EDamageEffect.Poison;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            this.queuedExplosionEnemies.Clear();
        }
    }

    public partial class ItemSpicyMeatball
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = this.damageSpreadMultiplier * dc.damage;
                this.reuseDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            GameObject fx = PoolManager.Instance.spicyMeatballPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
            fx.SetActive(true);
        }
    }

    public partial class ItemUnstableTransfusion
    {
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.totalChance)) return;
            int count;
            if (this.chanceToStackPerAmount > 0f) count = (int)Math.Floor(this.totalChance);
            else count = 0;
            bool proc = ItemUtility.TryProc(dc.procCoefficient, this.totalChance - (float)count);
            int stacks = proc ? count + 1 : count;
            if (dc.enemy == null) throw new NullReferenceException();
            dc.enemy.AddDebuff(EDebuff.Bloodmark, dc, 5f, stacks);
        }
    }

    public partial class ItemBorgor
    {
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (MyRandom.random.NextDouble() > (double)this.chance) return;
            if (enemy == null) throw new NullReferenceException();
            if (enemy.enemyMovement == null) throw new NullReferenceException();
            if (35f <= enemy.enemyMovement.distanceToTarget) return;
            GameObject fx = PoolManager.Instance.borgorPool.Get();
            if (fx == null) return;
            fx.transform.position = enemy.transform.position;
            fx.SetActive(true);
            Borgar borgar = fx.GetComponent<Borgar>();
            if (borgar == null) return;
            borgar.Set(this.flatHeal, this.ratioHeal);
        }
    }

    public partial class ItemDemonBlade
    {
        public void OnEnemyDamaged(Enemy e, DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!dc.crit) return;
            if (!MyPlayer.Instance.inventory.playerHealth.CanLifesteal()) return;
            float num = this.totalHealChance * dc.procCoefficient;
            int whole = (int)Math.Floor(num);
            int count = num - (float)whole > MyRandom.random.NextDouble() ? whole + 1 : whole;
            if (count <= 0) return;
            MyPlayer.Instance.inventory.playerHealth.Heal((float)count, true);
        }
    }

    public partial class ItemEchoShard
    {
        public int GetExtraShards()
        {
            return this.chance > MyRandom.random.NextDouble() ? 1 : 0;
        }
    }

    public partial class ItemEnergyCore
    {
        public void FireOrb(int index)
        {
            GameObject orb = PoolManager.Instance.orbPool.Get();
            if (orb == null) return;
            orb.SetActive(true);
            ItemProjectile projectile = orb.GetComponent<ItemProjectile>();
            Vector3 pos = MyPlayer.Instance.transform.position;
            float damage = MyPlayer.Instance.baseDamage + MyPlayer.Instance.baseDamage + 8f;
            projectile.Set(pos, damage, 1f, this.damageSource, PoolManager.Instance.orbPool, index, this.numOrbs, 5f, this.range);
        }
    }

    public partial class ItemGoldenSneakers
    {
        public override void Tick()
        {
            if (this.nextCheckTime > MyTime.time) return;
            this.nextCheckTime = MyTime.time + this.checkInterval;
            Vector3 pos = MyPlayer.Instance.transform.position;
            Vector3 delta = pos - this.lastPos;
            this.accumulatedGold += delta.magnitude * this.goldPerMeter;
            if (this.accumulatedGold >= 1f)
            {
                int gold = (int)Math.Floor(this.accumulatedGold);
                this.accumulatedGold -= (float)gold;
                MoneyUtility.SpawnMoney(gold, MyPlayer.Instance.transform.position);
            }
            this.lastPos = MyPlayer.Instance.transform.position;
        }
    }

    public partial class ItemKevin
    {
        public void CheckSelfDamage()
        {
            PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
            if (1f >= (float)playerHealth.hp) return;
            bool punched = this.numHits > 0;
            int damage = 0;
            if (punched)
            {
                for (int i = 0; i < this.numHits; i++)
                {
                    float num = this.damageChance;
                    int whole = (int)Math.Floor(num);
                    if (num - (float)whole > MyRandom.random.NextDouble()) whole++;
                    damage += whole;
                }
            }
            this.numHits = 0;
            int hp = MyPlayer.Instance.inventory.playerHealth.hp;
            int maxDamage = hp - damage > 1 ? damage : hp - 1;
            if ((float)maxDamage >= 1f)
            {
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal((float)maxDamage, 0f, Vector3.up, true, ItemKevin.damageSource, (DcFlags)5);
            }
            ItemKevin.A_PunchedByKevin?.Invoke(punched ? 1 : 0);
        }
    }

    public partial class ItemSoulHarvester
    {
        public void OnEnemyDied(Enemy enemy)
        {
            if (this.numProjectiles <= 0) return;
            for (int i = 0; i < this.numProjectiles; i++)
            {
                if (enemy == null) throw new NullReferenceException();
                Vector3 pos = enemy.transform.position;
                GameObject orb = PoolManager.Instance.angrySoulPool.Get();
                if (orb == null) continue;
                orb.SetActive(true);
                if (!this.projectileLookup.ContainsKey(orb))
                {
                    this.projectileLookup.Add(orb, orb.GetComponent<ItemProjectile>());
                }
                ItemProjectile projectile = this.projectileLookup[orb];
                float damage = MyPlayer.Instance.baseDamage * this.damageMultiplier * 1.75f - 9f;
                projectile.Set(pos, damage, 0.85f, this.damageSource, PoolManager.Instance.angrySoulPool, 0, 1, 3.5f, this.range);
            }
        }

        public void SpawnProjectile(Vector3 pos)
        {
            GameObject orb = PoolManager.Instance.angrySoulPool.Get();
            if (orb == null) return;
            orb.SetActive(true);
            if (!this.projectileLookup.ContainsKey(orb))
            {
                this.projectileLookup.Add(orb, orb.GetComponent<ItemProjectile>());
            }
            ItemProjectile projectile = this.projectileLookup[orb];
            float damage = MyPlayer.Instance.baseDamage * this.damageMultiplier * 1.75f - 9f;
            projectile.Set(pos, damage, 0.85f, this.damageSource, PoolManager.Instance.angrySoulPool, 0, 1, 3.5f, this.range);
        }
    }

    public partial class ItemGrandmasSecretTonic
    {
        public override void LateFixedUpdate()
        {
            this.totalDamage = 0f;
            this._tmpKeys.Clear();
            foreach (Collider key in this.numTimesEnemiesHit.Keys)
            {
                this._tmpKeys.Add(key);
            }
            foreach (Collider collider in this._tmpKeys)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                if (enemy == null) continue;
                if (enemy.gameObject == null) continue;
                float hits = this.numTimesEnemiesHit[collider];
                this.procDc.Reuse(0f, this.damageSource);
                this.procDc.damage = hits * this.damageSpreadMultiplier;
                this.procDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.procDc);
                this.totalDamage = this.procDc.damage + this.totalDamage;
                GameObject fx = PoolManager.Instance.grandmaTonicPool.Get();
                if (fx != null)
                {
                    fx.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
                    fx.SetActive(true);
                }
            }
            this.numTimesEnemiesHit.Clear();
        }
    }

    public partial class ItemHolyBook
    {
        public override void Tick()
        {
            if (this.healsThisTick <= 0f) return;
            if (this.nextDamageTime > MyTime.time) return;
            this.nextDamageTime = MyTime.time + this.cooldown;
            float heals = this.healsThisTick;
            float radius = this.radius * PlayerStats.GetStat(EStat.SizeMultiplier);
            float damage = MyPlayer.Instance.baseDamage * 0.5f * heals;
            this.healsThisTick = 0f;
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.dc = WeaponUtility.GetDamageContainer(this.dc, damage, 0.5f, this.damageSource, Vector3.zero, enemy);
                enemy.DamageFromPlayerOther(this.dc);
                if (i < 10)
                {
                    EffectManager.Instance.EnemyHitEffect(enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position), Vector3.zero, true, this.damageSource, null, true);
                }
            }
            ItemHolyBook.A_OnUse?.Invoke(radius);
        }
    }

    public partial class ItemCursedDoll
    {
        public override void Tick()
        {
            if (this.nextAttackTime > MyTime.time) return;
            this.nextAttackTime = MyTime.time + this.attackCooldown;
            if (this.cursedEnemies.Count >= this.maxNumCursedEnemies)
            {
                foreach (Enemy enemy in this.cursedEnemies)
                {
                    if (enemy == null) continue;
                    if (enemy.IsDead()) continue;
                    GameObject fx = PoolManager.Instance.cursedHitPool.Get();
                    if (fx != null) fx.transform.position = enemy.GetHeadPosition();
                    float damage = enemy.IsBoss() ? MyPlayer.Instance.baseDamage * 0.7f : enemy.maxHp * this.damageMaxHpPercentage;
                    this.reuseDc.damage = damage;
                    this.reuseDc.enemy = enemy;
                    this.reuseDc.damageEffect = EDamageEffect.Cursed;
                    enemy.DamageFromPlayerOther(this.reuseDc);
                }
                this.cursedEnemies.RemoveWhere(e => e == null || e.IsDead());
                return;
            }
            foreach (Enemy enemy in EnemyManager.Instance.enemies.Values)
            {
                if (enemy == null) continue;
                if (enemy.IsDead()) continue;
                GameObject fx = PoolManager.Instance.cursedHitPool.Get();
                if (fx != null) fx.transform.position = enemy.GetHeadPosition();
                float damage = enemy.IsBoss() ? MyPlayer.Instance.baseDamage * 0.7f : enemy.maxHp * this.damageMaxHpPercentage;
                this.reuseDc.damage = damage;
                this.reuseDc.enemy = enemy;
                this.reuseDc.damageEffect = EDamageEffect.Cursed;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            this.cursedEnemies.RemoveWhere(e => e == null || e.IsDead());
        }
    }

    public partial class ItemCactus
    {
        public void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShieldDamage)
        {
            float damage = this.damage;
            float thorns = PlayerStats.GetStat(EStat.Thorns);
            GameObject fx = PoolManager.Instance.cactusPool.Get();
            if (fx != null)
            {
                fx.transform.position = MyPlayer.Instance.transform.position;
                fx.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
                ParticleSystem ps = fx.GetComponent<ParticleSystem>();
                ParticleSystem.EmissionModule emission = ps.emission;
                int burstCount = Mathf.Clamp(this.numProjectiles, 3, 40);
                ParticleSystem.Burst burst = emission.GetBurst(0);
                burst.count = new ParticleSystem.MinMaxCurve((float)burstCount);
                emission.SetBurst(0, burst);
            }
            this.projectileDirections.Clear();
            Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
            Vector3 up = MyPlayer.Instance.playerRenderer.transform.up;
            int count = Mathf.Clamp(this.numProjectiles, 2, 50);
            float angleStep = 360f / (float)count;
            for (int i = 0; i < count; i++)
            {
                this.projectileDirections.Add(Quaternion.AngleAxis((float)i * angleStep, up) * forward);
            }
            float procDamage = damage + thorns;
            foreach (Vector3 direction in this.projectileDirections)
            {
                Vector3 origin = MyPlayer.Instance.transform.position;
                int layerMask = (int)GameManager.Instance.whatIsEnemy;
                int hitCount = Physics.SphereCastNonAlloc(origin, 0.5f, direction, ItemCactus.raycastBuffer, 15f, layerMask);
                for (int j = 0; j < hitCount; j++)
                {
                    RaycastHit hit = ItemCactus.raycastBuffer[j];
                    if (!EnemyManager.Instance.GetEnemy(hit.collider, out Enemy enemy)) continue;
                    DamageContainer procDc = WeaponUtility.GetDamageContainer(null, procDamage, 0.5f, ItemCactus.damageSource, direction, enemy);
                    enemy.DamageFromPlayerOther(procDc);
                    EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, true, ItemCactus.damageSource, null, true);
                }
            }
        }
    }

    public partial class ItemMirror
    {        public bool ReflectDamage(DamageContainer dc)
        {
            if (dc == null) return false;
            if (dc.enemy == null) return false;
            this.canReflect = false;
            float size = PlayerStats.GetStat(EStat.SizeMultiplier);
            Vector3 direction = (dc.enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
            EffectManager.Instance.SpawnMirrorFx(MyPlayer.Instance.transform.position, direction, size * 5f);
            List<Collider> hits = RaycastUtility.ConeCastAll(MyPlayer.Instance.transform.position, direction, size * 10f, 60f);
            foreach (Collider collider in hits)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                this.reuseDc.Reuse(1f, this.damageSource);
                this.reuseDc.damage = this.damageMultiplier * dc.damage * PlayerStats.GetStat(EStat.DamageMultiplier);
                this.reuseDc.enemy = dc.enemy;
                this.reuseDc.direction = direction;
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 3f;
                enemy.DamageFromPlayerWeapon(this.reuseDc);
                EffectManager.Instance.EnemyHitEffect(collider.ClosestPoint(MyPlayer.Instance.transform.position), direction, enemy != null, this.damageSource, null, true);
            }
            EffectManager.Instance.PopupText("REFLECT", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
            this.lastReflectedTime = MyTime.time;
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.DamageReductionMultiplier;
            statModifier.modification = 1f;
            statModifier.modifyType = EStatModifyType.Flat;
            MyPlayer.Instance.inventory.statusEffects.AddNewEffect(new StatusEffect(EStatusEffect.Invulnerability, MyTime.time + 0.5f, new StatModifier[] { statModifier }), 0.5f);
            ItemMirror.A_MirrorReady?.Invoke(false);
            return true;
        }
    }

    public partial class ItemElectricPlug
    {        public void OnPlayerHit()
        {
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            int hitCount = 0;
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, this.GetDamage(), 0.5f, ItemElectricPlug.damageSource, direction, enemy);
                this.reuseDc.element = EElement.Lightning;
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 1.5f;
                enemy.DamageFromPlayerOther(this.reuseDc);
                EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, true, ItemElectricPlug.damageSource, null, true);
                hitCount++;
                if (hitCount >= this.targets) break;
            }
            EffectManager.Instance.ElectricalPlugEffect();
        }
    }

    public partial class ItemToxicBarrel
    {        public void Activate()
        {
            float radius = this.radius * PlayerStats.GetStat(EStat.SizeMultiplier);
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                if (enemy == null) throw new NullReferenceException();
                enemy.AddDebuff(EDebuff.Poison, null, this.poisonDuration, this.poisonStacks);
            }
            ItemToxicBarrel.A_OnUse?.Invoke(radius);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
    public partial class PassiveAbilityBullseye
    {
        public void OnEnemySpawned(Enemy enemy)
        {
            if (PassiveAbilityBullseye.markedEnemies == null) return;
            if (MyTime.time < this.markReadyAtTime) return;
            GameObject markerObject = PoolManager.Instance.bullseyePool.Get();
            if (markerObject == null) return;
            PassiveAbilityBullseye.markedEnemies.Add(enemy, MyTime.time + this.markDuration);
            this.markReadyAtTime = MyTime.time + this.markCooldown;
            BullseyeMarker marker = markerObject.GetComponent<BullseyeMarker>();
            marker.gameObject.SetActive(true);
            marker.markedEnemy = enemy;
            marker.doneAtTime = this.markDuration + MyTime.time;
        }

        public void Reset()
        {
            PassiveAbilityBullseye.markedEnemies = new Dictionary<Enemy, float>();
            this.markReadyAtTime = MyTime.time + this.markCooldown;
        }
    }

    public partial class PassiveAbilityLockIn
    {
        public void OnAegisChange(int currentAmount)
        {
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.AttackSpeed;
            statModifier.modifyType = EStatModifyType.Flat;
            statModifier.modification = currentAmount > 0 ? 0f : 1.5f;
            this.SetStat(statModifier);
        }
    }

    public partial class PassiveAbilityPlague
    {
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (enemy == null) throw new NullReferenceException();
            if (enemy.debuffs == null) throw new NullReferenceException();
            if (!enemy.debuffs.ContainsKey(EDebuff.Poison)) return;
            int level = MyPlayer.Instance.inventory.GetCharacterLevel();
            int stacks = (int)Math.Floor((float)level / (float)this.levelsPerStack) + 1;
            Vector3 center = enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius * PlayerStats.GetStat(EStat.SizeMultiplier), out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                if (target == null) throw new NullReferenceException();
                target.AddDebuff(EDebuff.Poison, null, this.duration, stacks);
            }
            GameObject fx = PoolManager.Instance.poisonPool.Get();
            if (fx != null)
            {
                fx.transform.position = enemy.GetCenterPosition();
                fx.transform.localScale = Vector3.one * 2f * PlayerStats.GetStat(EStat.SizeMultiplier);
            }
        }
    }

    public partial class PassiveAbilityZooma
    {
        public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
        {
            if (this.accumulatedCharge < 1f) return;
            this.accumulatedCharge = 0f;
            Vector3 center = enemy.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, 6f, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                float damage = this.GetDamage();
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, damage, 0.5f, this.damageSource, direction, enemy);
                this.reuseDc.element = EElement.Lightning;
                target.DamageFromPlayerOther(this.reuseDc);
            }
            EffectManager.Instance.ZapEffect(enemy.GetCenterPosition());
        }
    }

    public partial class PassiveAbilityBullseye
    {
        public void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            if (enemy == null) return;
            if (dc == null) return;
            if (dc.enemy == null) return;
            if (this.isExplosionDamage) return;
            if (PassiveAbilityBullseye.markedEnemies == null) throw new NullReferenceException();
            if (!PassiveAbilityBullseye.markedEnemies.ContainsKey(enemy)) return;
            if (PassiveAbilityBullseye.markedEnemies[enemy] <= MyTime.time) return;
            PassiveAbilityBullseye.markedEnemies.Remove(enemy);
            float radius = ((PlayerStats.GetStat(EStat.SizeMultiplier) - 1f) * 0.5f + 1f) * this.explosionRadius;
            float finalRadius = this.maxExplosionRadius > radius ? radius : this.maxExplosionRadius;
            this.isExplosionDamage = true;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, finalRadius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy target)) continue;
                this.reuseDc.Reuse(0f, PassiveAbilityBullseye.damageSource);
                this.reuseDc.damage = this.explosionDamage * dc.damage;
                this.reuseDc.enemy = target;
                target.DamageFromPlayerOther(this.reuseDc);
            }
            this.isExplosionDamage = false;
            GameObject explosion = PoolManager.Instance.explosionPool.Get();
            if (explosion != null)
            {
                explosion.SetActive(true);
                explosion.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
                explosion.transform.localScale = Vector3.one * finalRadius;
            }
            AudioManager.Instance.Bullseye();
        }
    }

    public partial class PassiveAbilityFlex
    {
        public void UseFlex()
        {
            float now = MyTime.time;
            PassiveAbilityFlex.flexReadyAtTime = now + PassiveAbilityFlex.cooldown;
            this.stacks++;
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.DamageMultiplier;
            statModifier.modifyType = EStatModifyType.Flat;
            statModifier.modification = (float)this.stacks * this.damagePerFlex;
            this.SetStat(statModifier);
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                Vector3 direction = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
                this.reuseDc = WeaponUtility.GetDamageContainer(this.reuseDc, this.GetDamage(), 1f, this.damageSource, direction, enemy);
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) + PlayerStats.GetStat(EStat.KnockbackMultiplier);
                enemy.DamageFromPlayerOther(this.reuseDc);
                enemy.AddDebuff(EDebuff.Stun, this.reuseDc, 3f, 1);
            }
            EffectManager.Instance.PopupText("FLEX", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
            MyPlayer.Instance.playerSfxs.Flex();
            this.canFlex = false;
            PassiveAbilityFlex.A_FlexReady?.Invoke(false);
        }
    }

    public partial class PassiveAbilityHoarder
    {
        public override void Tick()
        {
            this.ChestTick();
            this.MovementTick();
            if (MyPlayer.Instance == null) return;
        }
    }
}
