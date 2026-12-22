using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Actors.Enemies;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Utility;

// Hand-ported from the recovered bodies; lost constants and branch directions were read from the machine code.
public partial class EffectManager
{
    static EffectManager()
    {
        EffectManager.weaponNamesCache = Enum.GetValues(typeof(EWeapon)).Cast<EWeapon>().ToDictionary(w => w, w => w.ToString());
    }

    public void PickupEffect()
    {
        GameObject go = PoolManager.Instance.pickupeffectPool.Get();
        if (go == null) return;
        MyPlayer player = GameManager.Instance.GetPlayer();
        go.SetActive(true);
        go.transform.position = player.transform.position;
    }

    public void GoldBurstEffect(Vector3 position)
    {
        GameObject go = PoolManager.Instance.goldBurstPool.Get();
        if (go == null) return;
        go.SetActive(true);
        go.transform.position = position;
    }

    public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
    {
        Color color = shieldDamage ? new Color(0f, 1f, 1f, 1f) : new Color(1f, 0f, 0f, 1f);
        if (dc.element == EElement.Bleed) color = MyColorUtility.bleedColor;
        if (dc.damageEffect == EDamageEffect.Poison) color = MyColorUtility.poisonColor;

        Vector3 lookDir = -dc.direction;
        if (lookDir.sqrMagnitude < 1e-10f) lookDir = Vector3.forward;

        if (this.playerDamageFx == null)
        {
            this.playerDamageFx = UnityEngine.Object.Instantiate(this.playerDamage, GameManager.Instance.GetPlayer().transform.position, Quaternion.LookRotation(lookDir)).GetComponent<EffectPlayer>();
        }
        if (MyTime.time >= this.nextBloodTimeReady)
        {
            this.nextBloodTimeReady = MyTime.time + this.bloodCooldown;
            this.playerDamageFx.transform.position = MyPlayer.Instance.transform.position;
            this.playerDamageFx.transform.rotation = Quaternion.LookRotation(lookDir);
            this.playerDamageFx.Play();
        }
        if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_numbers != 1) return;
        this.PopupText("-" + ((int)dc.damage).ToString(), color, MyPlayer.Instance.transform.position + Vector3.up, 20);
    }

    public void NewDamageNumbers(DamageContainer dc, Enemy enemy)
    {
        if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_numbers == 0) return;
        float damage = dc.damage;
        Color color = dc.GetColor();
        DamageNumbers damageNumbers = PoolManager.Instance.GetDamageNumber();
        if (damageNumbers != null)
        {
            damageNumbers.SetDamage(damage, color, enemy.transform.position + Vector3.up, 24);
        }
        if (dc.damageEffect == EDamageEffect.Megacrit)
        {
            this.PopupText(this.megaCritText, MyColorUtility.critMegaColor, enemy.transform.position + Vector3.up * 2f, 20);
            return;
        }
        if (!dc.crit) return;
        this.PopupText(this.critText, new Color(1f, 0.921569f, 0.0156863f, 1f), enemy.transform.position + Vector3.up * 2f, 16);
    }

    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        if (dc.damageEffect == EDamageEffect.Execute)
        {
            GameObject execute = PoolManager.Instance.executePool.Get();
            if (execute == null) return;
            execute.SetActive(true);
            execute.transform.position = enemy.transform.position + Vector3.up * 3f;
            return;
        }
        if (dc.damageEffect == EDamageEffect.Bloodmark)
        {
            GameObject bloodmark = PoolManager.Instance.bloodmarkPool.Get();
            if (bloodmark == null) return;
            bloodmark.SetActive(true);
            bloodmark.transform.position = enemy.GetCenterPosition();
            return;
        }
        UnityEngine.Pool.ObjectPool<GameObject> pool;
        if (dc.damageEffect == EDamageEffect.Megacrit)
        {
            pool = PoolManager.Instance.megaCritPool;
        }
        else
        {
            if (!dc.crit) return;
            pool = PoolManager.Instance.critEffectPool;
        }
        GameObject go = pool.Get();
        if (go == null) return;
        go.SetActive(true);
        go.transform.position = enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position);
        go.transform.position = go.transform.position + (enemy.transform.position - go.transform.position) * 0.5f;
    }

    public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
    {
        this.CheckChestSpawn(enemy);

        MyPlayer player = GameManager.Instance.GetPlayer();
        if (player.inventory.statusEffects.HasStatusEffect(EStatusEffect.Stonks))
        {
            GameObject burst = PoolManager.Instance.goldBurstPool.Get();
            if (burst != null)
            {
                burst.SetActive(true);
                burst.transform.position = enemy.transform.position;
            }
        }

        if (enemy.__field_enemyData.enemyName == EEnemy.GoldenSkeleton)
        {
            int chestPrice = MoneyUtility.GetChestPrice();
            UnityEngine.Object.Instantiate(this.goldSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
            MoneyUtility.SpawnMoney(chestPrice / 2, enemy.transform.position);
            return;
        }
        if (enemy.__field_enemyData.enemyName != EEnemy.XpSkeleton) return;

        int xp = MyPlayer.Instance.inventory.playerXp.xp;
        int nextTotal = XpUtility.XpToNextLevelTotal(xp);
        int count = Math.Min(nextTotal, 10);
        float perPickupFloat = nextTotal / (float)count;
        UnityEngine.Object.Instantiate(this.xpSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
        int perPickup = (int)Math.Ceiling((double)perPickupFloat);
        if (count <= 0) return;
        for (int i = 0; i < count; i++)
        {
            Pickup pickup = PickupManager.Instance.SpawnPickup(EPickup.Xp, enemy.transform.position + Vector3.up, perPickup, true, 0.25f);
            if (pickup != null)
            {
                pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
            }
        }
    }

    public void OnMapGenerationComplete()
    {
        if (!MyAchievements.IsAchievementDone("a_monke") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 keyPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 0.5f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 keyNormal, 100, false, false, false, 44f, 0f);
            Vector3 cagePos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 4f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 cageNormal, 100, false, false, false, 1f, 0f);
            UnityEngine.Object.Instantiate(this.monkeCageKey, keyPos + Vector3.up * 2f, this.monkeCageKey.transform.rotation);
            GameObject cage = UnityEngine.Object.Instantiate(this.monkeCage, cagePos, this.monkeCage.transform.rotation);
            cage.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
            Vector3 toCenter = new Vector3(MapInfo.mapCenter.x - cagePos.x, 0f, MapInfo.mapCenter.z - cagePos.z);
            cage.transform.rotation = Quaternion.LookRotation(toCenter.normalized, Vector3.up) * WebPort.Raw.FromEulerRad(new Vector3(-Mathf.PI / 2f, 0f, 0f));
        }

        if (MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 bushPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 bushNormal, 100, false, false, false, 1f, 0f);
            GameObject bush = UnityEngine.Object.Instantiate(this.bushQuest, bushPos, this.bushQuest.transform.rotation);
            bush.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
        }

        if (MapController.__field_currentMap.eMap == EMap.Desert)
        {
            Vector3 banditPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 banditNormal, 100, false, false, false, 15f, 0f);
            GameObject bandit = UnityEngine.Object.Instantiate(this.banditQuest, banditPos, this.banditQuest.transform.rotation);
            bandit.transform.rotation = Quaternion.LookRotation(banditNormal, Vector3.up);
        }

        if (!MyAchievements.IsAchievementDone("a_boombox") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            int boomboxTarget = MyAchievements.GetAchievementTargetValue("a_boombox");
            for (int i = 0; i < boomboxTarget; i++)
            {
                Vector3 boomboxPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 boomboxNormal, 100, false, false, false, 40f, 0f);
                GameObject boombox = UnityEngine.Object.Instantiate(this.boomboxQuest, boomboxPos, this.boomboxQuest.transform.rotation);
                if (boombox == null) break;
                boombox.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
            }
        }

        if (CharacterMenu.selectedCharacter == ECharacter.Calcium && MapController.__field_currentMap.eMap == EMap.Desert && MapController.runConfig.mapTierIndex >= 1)
        {
            List<GameObject> graves = new List<GameObject>();
            for (int i = 0; i < this.desertGraves.Length; i++)
            {
                Vector3 gravePos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 graveNormal, 200, true, false, false, 40f, 0f);
                GameObject grave = UnityEngine.Object.Instantiate(this.desertGraves[i], gravePos, this.desertGraves[i].transform.rotation);
                grave.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
                graves.Add(grave);
                if (i != 0) grave.SetActive(false);
            }
            for (int j = 0; j < graves.Count; j++)
            {
                if (j >= this.desertGraves.Length - 1) continue;
                InteractableDesertGrave grave = graves[j].GetComponent<InteractableDesertGrave>();
                ShrineSpawnAnimation nextShrine = graves[j + 1].GetComponent<ShrineSpawnAnimation>();
                grave.nextShrine = nextShrine;
            }
        }

        if (!MyAchievements.IsAchievementDone("a_santaHat") && MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 presentPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 presentNormal, 100, false, false, false, 15f, 0f);
            GameObject present = UnityEngine.Object.Instantiate(this.presentQuest, presentPos, this.banditQuest.transform.rotation);
            present.transform.rotation = Quaternion.LookRotation(presentNormal, Vector3.up);
        }

        if (MapController.__field_currentMap.eMap == EMap.Forest)
        {
            Vector3 frogPos = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, (int)GameManager.Instance.whatIsGroundAndObjects, out Vector3 frogNormal, 100, false, false, false, 1f, 0f);
            GameObject frog = MapController.index == 0 ? this.frogQuest1 : MapController.index == 1 ? this.frogQuest2 : MapController.index == 2 ? this.frogQuest3 : null;
            if (frog != null)
            {
                UnityEngine.Object.Instantiate(frog, frogPos, frog.transform.rotation);
            }
        }
    }

    public void ZapEffect(Vector3 pos)
    {
        if (this.activeZapFx == null)
        {
            GameObject go = UnityEngine.Object.Instantiate(this.zapEffect, pos, Quaternion.identity);
            if (go != null) this.activeZapFx = go.GetComponent<EffectPlayer>();
        }
        else
        {
            this.activeZapFx.Play();
        }
        if (this.activeZapFx != null) this.activeZapFx.transform.position = pos;
    }

    public CircleWarning WarningSphere(Vector3 position, float radius, float time, Action completeAction)
    {
        UnityEngine.Pool.ObjectPool<GameObject> pool = PoolManager.Instance.warningSpherePool;
        if (pool == null) return null;
        GameObject go = pool.Get();
        if (go == null) return null;
        go.SetActive(true);
        CircleWarning warning = go.GetComponent<CircleWarning>();
        if (warning != null)
        {
            warning.Set(radius, time, completeAction);
            go.transform.position = position;
            return warning;
        }
        return warning;
    }

    public bool WarningTube(Vector3 position, Vector3 dir, float radius, float distance, float time, Action completeAction)
    {
        UnityEngine.Pool.ObjectPool<GameObject> pool = PoolManager.Instance.warningTubePool;
        if (pool == null) return false;
        GameObject go = pool.Get();
        if (go == null) return false;
        go.SetActive(true);
        TubeWarning warning = go.GetComponent<TubeWarning>();
        if (warning != null)
        {
            warning.Set(radius, distance, time, completeAction);
            go.transform.position = position;
            go.transform.rotation = Quaternion.LookRotation(dir);
            return true;
        }
        return false;
    }

    public void CheckChestSpawn(Enemy enemy)
    {
        GameObject chest = null;
        if (enemy.IsBoss() && !MapController.isFinalBossStage) chest = this.openChestNormal;

        if (chest == null)
        {
            if (!this.hasSpawnedFirstEliteChest && enemy.IsElite() && !enemy.IsChallenge() && MapController.IsFirstStage())
            {
                this.hasSpawnedFirstEliteChest = true;
                chest = this.openChestNormal;
            }
        }

        if (chest == null)
        {
            float timeFactor = Mathf.Clamp01(Mathf.Clamp01((MyTime.time - this.lastChestAtTime) / 420f));
            float eliteMultiplier = enemy.IsElite() ? 2f : 1f;
            double chance = PlayerStats.GetStat(EStat.PowerupChance) * this.baseChestDropChance * (timeFactor + timeFactor + 0f) * eliteMultiplier;
            if (chance > MyRandom.random.NextDouble())
            {
                this.lastChestAtTime = MyTime.time;
                chest = this.openChestNormal;
            }
        }
        if (chest == null) return;

        Vector3 pos = enemy.GetHeadPosition() + Vector3.up * 2f;
        if (ChallengesTracker.HasChallengeModifier("no_items")) return;
        Vector3 groundPos = RaycastUtility.RayToGround(pos, 9999f);
        Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(MyPlayer.Instance.transform.position - pos));
        UnityEngine.Object.Instantiate(chest, groundPos, rotation);
    }

    public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, string source, GameObject weaponHitEffect, bool useSfx)
    {
        this.attackHit = PoolManager.Instance.GetProjectileHit(source, weaponHitEffect);
        if (this.attackHit == null) return;
        this.attackHit.transform.position = hitPos;
        this.attackHit.transform.rotation = moveDir.sqrMagnitude < 1e-10f ? Quaternion.identity : Quaternion.LookRotation(-moveDir);
        this.attackHit.pool = PoolManager.Instance.projectileHitPools[source];
        this.attackHit.Play(hitEnemy, useSfx);
    }

    public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, EWeapon eWeapon, GameObject weaponHitEffect, bool useSfx)
    {
        this.EnemyHitEffect(hitPos, moveDir, hitEnemy, EffectManager.weaponNamesCache[eWeapon], weaponHitEffect, useSfx);
    }

    public void SpawnTumbleWeeds(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject go = PoolManager.Instance.tumbleweedPool.Get();
            if (go != null) go.SetActive(true);
        }
    }

    public void SpawnGhostProjectile(float damage, float duration, string damageSource)
    {
        GameObject go = PoolManager.Instance.ghostPool.Get();
        if (go == null)
        {
            int count = this.activeGhostProjectiles.Count;
            if (count <= 0) return;
            int index = MyRandom.random.Next(0, count);
            ItemProjectile existing = Enumerable.ElementAt(this.activeGhostProjectiles, index).Value;
            existing.AddDamage(damage);
            return;
        }
        if (!this.activeGhostProjectiles.ContainsKey(go))
        {
            this.activeGhostProjectiles[go] = go.GetComponent<ItemProjectile>();
        }
        go.SetActive(true);
        ItemProjectile projectile = this.activeGhostProjectiles[go];
        projectile.Set(MyPlayer.Instance.transform.position, damage, 1f, damageSource, PoolManager.Instance.ghostPool, 0, 1, duration, 30f);
    }

    // Iterator state machine for DoSpawnRockets (compiler-generated; MoveNext drives the inlined original body).
    public sealed partial class _DoSpawnRockets_d__93
    {
        bool IEnumerator.MoveNext()
        {
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this._i_5__2 = 0;
                int num2 = this.num;
                this.__1__state = -1;
                if (this._i_5__2 >= num2) return false;
            }
            else if (num1 == 1)
            {
                this.__1__state = -1;
            }
            else
            {
                if (num1 != 2) return false;
                this._i_5__2 = this._i_5__2 + 1;
                int num4 = this.num;
                this.__1__state = -1;
                if (this._i_5__2 >= num4) return false;
            }

            if (!MyTime.paused)
            {
                GameObject go = PoolManager.Instance.rocketPool.Get();
                if (go != null)
                {
                    Rocket rocket = go.GetComponent<Rocket>();
                    MyPlayer player = MyPlayer.Instance;
                    if (player != null && player.transform != null)
                    {
                        Vector3 pos = player.transform.position + Vector3.up * 2f;
                        if (rocket != null)
                        {
                            rocket.Set(pos, this.damage, this.procCoefficient, null, true, this.damageSource);
                            this.__2__current = new WaitForSeconds((float)MyRandom.random.NextDouble() * 0.07f + 0.07f);
                            this.__1__state = 2;
                            return true;
                        }
                    }
                }
            }
            this.__2__current = null;
            this.__1__state = 1;
            return true;
        }
    }

    // Iterator state machine for ExploderDeath (compiler-generated; MoveNext drives the inlined original body).
    public sealed partial class _ExploderDeath_d__71
    {
        bool IEnumerator.MoveNext()
        {
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                this.__1__state = -1;
                this.__4__this.currentlyExplodingEnemy.Add(this.enemy);
                this.enemy.MakeWhite();
                UnityEngine.Object.Instantiate(this.__4__this.americanExplosionEffectStart, this.enemy.GetFeetPosition(), Quaternion.identity);
                this._explosionRadius_5__2 = 8f;
                this._inflationTime_5__3 = 0.75f;
                this._timer_5__4 = default;
                this._rotationSpeed_5__5 = 400f;
                this._rotationSpeed_5__5 = (UnityEngine.Random.Range(0, 2) != 0 ? -1f : 1f) * 400f;

                GameObject warning = PoolManager.Instance.warningSpherePool.Get();
                if (warning != null)
                {
                    warning.SetActive(true);
                    warning.GetComponent<CircleWarning>().Set(this._explosionRadius_5__2, this._inflationTime_5__3, null);
                    warning.transform.position = this.enemy.GetFeetPosition();
                }

                this._defaultScale_5__6 = this.enemy.transform.localScale;
                this._rotationTimer_5__8 = 0f;
                this._desiredScale_5__7 = this._defaultScale_5__6 * 1.5f;
                return this.FxHC_Step();
            }
            if (num1 == 1)
            {
                this.__1__state = -1;
                return this.FxHC_Advance();
            }
            if (num1 != 2) return false;
            this.__1__state = -1;
            if (this._timer_5__4 >= 1f) return this.FxHC_Explode();
            return this.FxHC_Step();
        }

        private bool FxHC_Step()
        {
            if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
            {
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            return this.FxHC_Advance();
        }

        private bool FxHC_Advance()
        {
            this._timer_5__4 = this._timer_5__4 + MyTime.deltaTime / this._inflationTime_5__3;
            this._rotationTimer_5__8 = this._rotationTimer_5__8 + MyTime.deltaTime;
            if (this._rotationTimer_5__8 > 0.1f)
            {
                this.enemy.transform.Rotate(Vector3.up * this._rotationTimer_5__8 * this._rotationSpeed_5__5);
                this._rotationTimer_5__8 = 0f;
            }
            float t = Mathf.Clamp01(this._timer_5__4);
            this.enemy.transform.localScale = new Vector3(
                (this._desiredScale_5__7.x - this._defaultScale_5__6.x) * t + this._defaultScale_5__6.x,
                (this._desiredScale_5__7.y - this._defaultScale_5__6.y) * t + this._defaultScale_5__6.y,
                (this._desiredScale_5__7.z - this._defaultScale_5__6.z) * t + this._defaultScale_5__6.z);
            this.__2__current = null;
            this.__1__state = 2;
            return true;
        }

        private bool FxHC_Explode()
        {
            GameObject explosion = UnityEngine.Object.Instantiate(this.__4__this.americanExplosionEffect, this.enemy.transform.position, Quaternion.identity);
            CombatExplosion combatExplosion = explosion.GetComponent<CombatExplosion>();
            combatExplosion.radius = this._explosionRadius_5__2;
            combatExplosion.playerDamage = this.enemy.__field_enemyData.GetDamage();
            this.enemy.transform.localScale = this._defaultScale_5__6;
            this.enemy.ReleaseToPool();
            this.__4__this.currentlyExplodingEnemy.Remove(this.enemy);
            return false;
        }
    }
}

public partial class DamageNumbers
{
    public void DestroySelf()
    {
        PoolManager.Instance.damageNumbersPool.Release(this.gameObject);
        this.gameObject.SetActive(false);
    }

    public void SetDamage(string text, Color color, Vector3 position, int textSize = 24)
    {
        this.damageText.fontSize = (float)textSize;
        this.gameObject.SetActive(true);
        this.speed = 8f;
        this.desiredScale = 5f;
        if (this.defaultScale.sqrMagnitude < 1e-10f) this.defaultScale = this.transform.localScale;
        this.transform.localScale = this.defaultScale * 0.1f;
        this.transform.position = position;
        this.transform.LookAt(PlayerCamera.Instance.transform.position);
        this.randomDir = UnityEngine.Random.insideUnitSphere;
        this.moveDir = (this.transform.forward + this.randomDir) * this.moveMultiplier + Vector3.up;
        this.damageText.color = color;
        this.damageText.text = text;
        this.Invoke("StartFadeOut", this.startFadeoutTime);
        this.Invoke("DestroySelf", this.startFadeoutTime + this.fadeTime);
        this.started = true;
    }
}
