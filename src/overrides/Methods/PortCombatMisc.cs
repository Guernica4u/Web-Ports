using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
    public static partial class DebuffFactory
    {
        public static EnemyDebuff CreateDebuff(EDebuff eDebuff)
        {
            switch (eDebuff)
            {
                case EDebuff.Poison: return new DebuffPoison();
                case EDebuff.Freeze: return new DebuffIce();
                case EDebuff.Burn: return new DebuffFire();
                case EDebuff.Stun: return new DebuffStun();
                case EDebuff.Echo: return new DebuffEcho();
                case EDebuff.Bloodmark: return new DebuffBloodmark();
                default:
                    throw new Exception("Debuff factory not implemented for: " + eDebuff.ToString());
            }
        }

        public static EnemyDebuff GetDebuff(EDebuff eDebuff, Enemy enemy, DamageContainer dc, float duration, int stacks)
        {
            if (!DebuffFactory.debuffPools.ContainsKey(eDebuff))
            {
                DebuffFactory.debuffPools.Add(eDebuff, DebuffFactory.CreatePool(eDebuff, EnemyManager.maxNumEnemiesPooled * 2));
            }
            EnemyDebuff enemyDebuff = DebuffFactory.debuffPools[eDebuff].Get();
            if (enemyDebuff == null)
            {
                MyLogger.LogError("Failed to get debuff, maybe pool limit reached: " + eDebuff.ToString());
                return null;
            }
            enemyDebuff.Set(enemy, dc, duration, stacks);
            return enemyDebuff;
        }
    }

    public partial class EnemyDebuff
    {
        public int GetTicks(float duration)
        {
            int ticksPerSecond = DebuffUtility.debuffTicksPerSecond;
            float durationMultiplier = PlayerStats.GetStat(EStat.DurationMultiplier);
            return (int)Math.Round((double)(durationMultiplier * ((float)ticksPerSecond * duration)));
        }
    }
}

public partial class CoolGhostsAttack
{
    public void EnsureAngles(int count)
    {
        if (count <= this.angles.Count) return;
        if (this.angles.Count == 0)
        {
            if (count >= 1) this.angles.Add(0f);
            if (count >= 2) this.angles.Add(180f);
        }
        while (this.angles.Count < count)
        {
            this.angles.Sort();
            int index = -1;
            float maxGap = -1f;
            for (int i = 0; i < this.angles.Count; i++)
            {
                float a = this.angles[i];
                float b = i + 1 >= this.angles.Count ? this.angles[0] + 360f : this.angles[i + 1];
                float gap = b - a;
                if (gap > maxGap)
                {
                    maxGap = gap;
                    index = i;
                }
            }
            float start = this.angles[index];
            float end = index + 1 >= this.angles.Count ? this.angles[0] + 360f : this.angles[index + 1];
            this.angles.Add(Mathf.Repeat((end - start) * 0.5f + start, 360f));
            this.angles.Sort();
        }
    }
}

public partial class DamagePlayerCollider
{
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        if (this.readyAtTime > MyTime.time) return;
        Vector3 direction = (collision.transform.position - this.transform.position + Vector3.up * 0.25f).normalized;
        MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(this.damage, this.knockbackForce, direction, false, "Cactus", DcFlags.None, EDamageEffect.None, null);
        this.readyAtTime = MyTime.time + this.refreshTime;
    }
}

public partial class ExplodeEnemyTrigger
{
    public void Start()
    {
        Collider[] colliders = Physics.OverlapSphere(this.transform.position, this.radius, (int)GameManager.Instance.whatIsEnemy);
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider collider = colliders[i];
            if (collider.gameObject.layer != LayerMask.NameToLayer("Enemy")) continue;
            if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
            float distance = Vector3.Distance(collider.transform.position, this.transform.position);
            float falloff = Mathf.Clamp((distance - 1f) / this.radius, 0.3f, 1f);
            DamageContainer dc = new DamageContainer(0f, "ExplodeEnemyTrigger (Bug probably)");
            dc.direction = (collider.transform.position - this.transform.position).normalized + Vector3.up * 0.4f;
            dc.knockback = (1f - falloff) * 60f;
            enemy.enemyMovement.Knockback(dc);
        }
    }
}

public partial class EnemyStatusSymbols
{
    public void Set(bool isElite, bool isBoss, bool isChallenge)
    {
        this.elite.SetActive(isElite);
        this.boss.SetActive(isBoss);
        this.challenge.SetActive(isChallenge);
        this.bossMinimapIcon.SetActive(isBoss);
        List<Transform> list = new List<Transform>();
        if (isElite) list.Add(this.elite.transform);
        if (isBoss) list.Add(this.boss.transform);
        if (isChallenge) list.Add(this.challenge.transform);
        float step = this.padding + this.size;
        for (int i = 0; i < list.Count; i++)
        {
            list[i].localPosition = new Vector3(((float)i - (float)(list.Count - 1) * 0.5f) * step, 0f, 0f);
        }
    }
}

public partial class EnemyDisplay
{
    public void EncapsulateEnemyRenderer()
    {
        Bounds bounds = this.meshRenderer.bounds;
        float largest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        float distance = largest * this.cameraDistance / (Mathf.Tan(this.camera.fieldOfView * 0.008726646f) * 2f) + largest * 0.5f;
        this.camera.transform.position = bounds.center - this.camera.transform.forward * distance;
    }
}

public partial class EnemyRenderer
{
    public void GetDebuffColor(out Color specular, out Color albedo)
    {
        specular = Color.black;
        albedo = Color.white;
        if (this.enemy.debuffs.Count <= 0) return;
        if (this.enemy.debuffs.ContainsKey(EDebuff.Echo))
        {
            specular = this.echoColorSpecular;
            albedo = this.echoColorAlbedo;
        }
        foreach (EDebuff debuff in this.enemy.debuffs.Keys)
        {
            if (debuff == EDebuff.Freeze)
            {
                specular = this.freezeColorSpecular;
                albedo = this.freezeColorAlbedo;
                return;
            }
            if (debuff == EDebuff.Stun)
            {
                specular = this.stunColorSpecular;
                albedo = this.stunColorAlbedo;
                return;
            }
            return;
        }
    }
}

public partial class LogsDisplayEnemy
{
    public void SetEnemy(EEnemy eEnemy)
    {
        this.eEnemy = eEnemy;
        bool unlocked = LogUtility.IsEntryUnlocked(eEnemy);
        bool claimedAll = LogUtility.HasClaimedAllRewards(eEnemy);
        if (!unlocked)
        {
            this.t_enemyName.text = "------";
            this.t_enemyDescription.text = "------";
            this.t_enemyStats.text = "------";
            this.t_enemyMaps.text = "------";
            this.enemyRenderer.texture = this.unknownTexture;
            this.barProgress.transform.localScale = new Vector3(0f, 1f, 1f);
            this.t_challengeCounter.text = "";
            this.t_killsCounter.text = "Kills: 0";
            this.t_reward.text = "";
            this.i_rewardCoin.gameObject.SetActive(false);
            foreach (RawImage rawImage in this.challengeProgress)
            {
                rawImage.color = this.dotColorIncomplete;
            }
            return;
        }
        EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
        if (enemyData == null)
        {
            this.t_enemyName.text = "ERROR: Enemy data not found for: " + eEnemy.ToString();
            return;
        }
        this.t_enemyName.text = enemyData.GetName();
        this.enemyRenderer.texture = this.renderTexture;
        if (claimedAll)
        {
            this.t_reward.text = "";
            this.i_rewardCoin.gameObject.SetActive(false);
        }
        else
        {
            this.t_reward.text = string.Format("{0}", LogUtility.GetReward(eEnemy));
            this.i_rewardCoin.gameObject.SetActive(true);
        }
        LogUtility.GetChallengeProgress(eEnemy, out float progress, out int numChallengesClaimed, out int numKills, out int numKillsForNextChallengeTier);
        for (int i = 0; i < this.challengeProgress.Count; i++)
        {
            this.challengeProgress[i].color = i >= numChallengesClaimed ? this.dotColorIncomplete : this.dotColorComplete;
        }
        this.barProgress.transform.localScale = new Vector3(progress, 1f, 1f);
        this.barProgress.material = progress >= 1f && !claimedAll ? this.rainbow : null;
        this.t_challengeCounter.text = string.Format("{0}/{1}", numKills >= numKillsForNextChallengeTier ? numKillsForNextChallengeTier : numKills, numKillsForNextChallengeTier);
        this.t_killsCounter.text = string.Format("Kills: {0}", numKills);
    }
}

public partial class ReturnToPool
{
    public void Update()
    {
        if (MyTime.time < this.returnTime) return;
        this.gameObject.SetActive(false);
        this.pool.Release(this.gameObject);
    }
}

public partial class WorldColliderTrigger
{
    public void OnCollisionStay(Collision collision)
    {
        if (collision.contacts.Length == 0) return;
        int layer = collision.gameObject.layer;
        if (layer != LayerMask.NameToLayer("Player") && layer != LayerMask.NameToLayer("Enemy")) return;
        if (collision.contactCount <= 0) return;
        ContactPoint[] contacts = collision.contacts;
        for (int i = 0; i < contacts.Length; i++)
        {
            if (!this.IsFloor(contacts[i].normal)) continue;
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                MyPlayer myPlayer = MyPlayer.Instance;
                Vector3 spawnPosition = SpawnPositions.GetEnemySpawnPositionAroundPoint(myPlayer.playerMovement.__field_lastGroundedPosition, 0f, 20f, 50, true, 5f);
                if (spawnPosition == SpawnPositions.INVALID_POS) return;
                MyPlayer.Instance.playerMovement.TeleportPlayerBackToBounds(spawnPosition);
                return;
            }
            if (collision.gameObject.layer != LayerMask.NameToLayer("Enemy")) return;
            if (EnemyManager.Instance.GetEnemy(collision.collider, out Enemy enemy))
            {
                enemy.TeleportToPlayer();
            }
            return;
        }
    }
}
