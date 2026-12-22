using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

// Hand-ported final-boss path (FinalFightController, GhostKingAttackDarkness).
// Bodies recovered from the decompiled source; constants read from the machine code
// (tools/disasm.py). Members already ported elsewhere (OnPlayerDied, OnEnemyReleasedFromPool,
// GhostKingAttackDarkness.FixedUpdate/FinishAttack) are intentionally not repeated here.
public partial class FinalFightController
{
    public void Awake()
    {
        FinalFightController.isFightingFinalBoss = true;
        BossPylon.A_Charged += this.OnPylonCharged;
        Enemy.A_Damage += this.OnEnemyDamage;
        Enemy.A_EnemyReleasedFromPool += this.OnEnemyReleasedFromPool;
        PlayerHealth.A_Died += this.OnPlayerDied;
    }

    public void OnDestroy()
    {
        FinalFightController.isFightingFinalBoss = false;
        BossPylon.A_Charged -= this.OnPylonCharged;
        Enemy.A_Damage -= this.OnEnemyDamage;
        Enemy.A_EnemyReleasedFromPool -= this.OnEnemyReleasedFromPool;
        PlayerHealth.A_Died -= this.OnPlayerDied;
    }

    public void SpawnBoss()
    {
        // boss data of the current stage, spawned on the ground below the spawn point
        EnemyData enemyData = MapController.__field_currentStage.stageTimeline.boss;
        Vector3 position = RaycastUtility.RayToGround(this.bossSpawnPoint.position + Vector3.up, 10f);
        this.boss = EnemyManager.Instance.SpawnBoss(enemyData.enemyName, 0, (EEnemyFlag)36, position, 1f);

        this.boss.teleportTime = 3.5f;
        this.numWeaponsToTake = MyPlayer.Instance.inventory.weaponInventory.GetNumWeapons();
        this.takeWeaponAtTime = MyTime.time + 4f;
        this.nextOrbsFollowingTime = MyTime.time + 30f;
        this.nextOrbsShootyTime = MyTime.time + 15f;
        this.nextOrbsBleedTime = MyTime.time + 45f;
        this.goonsDeadAtTime = MyTime.time;
        FinalFightController.isFightingFinalBoss = true;
    }

    public void FixedUpdate()
    {
        if (this.boss == null) return;
        if (this.boss.__field_hp <= 0f) return;
        this.PylonHealing();
        this.SpecialAttacks();
        this.TakeWeapons();
    }

    public void TakeWeapons()
    {
        if (this.numWeaponsTaken >= this.numWeaponsToTake) return;
        if (this.takeWeaponAtTime > MyTime.time) return;
        this.takeWeaponAtTime = MyTime.time + this.weaponTakeInterval;
        this.TakeWeapon();
        this.numWeaponsTaken += 1;
    }

    public void TakeWeapon()
    {
        // steals the last enabled weapon (index 0 is never taken, matching the binary)
        List<WeaponBase> weapons = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        for (int i = weapons.Count - 1; i > 0; i--)
        {
            if (!weapons[i].__field_enabled) continue;
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapons[i].weaponData.eWeapon, false);
            EffectManager.Instance.TakeItem(weapons[i].weaponData, this.boss.transform,
                this.boss.GetCenterPosition() - this.boss.transform.position, 3f, 1f, 1.5f);
            return;
        }
    }

    public void GiveWeaponBack()
    {
        List<WeaponBase> weapons = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i].__field_enabled) continue;
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapons[i].weaponData.eWeapon, true);
            EffectManager.Instance.GiveItem(weapons[i].weaponData);
            return;
        }
    }

    public void SpecialAttacks()
    {
        if (MyTime.time > this.nextOrbsFollowingTime)
        {
            this.SpawnOrbsFollowing();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsFollowingTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.nextOrbsShootyTime)
        {
            this.SpawnOrbsShooty();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsShootyTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.nextOrbsBleedTime)
        {
            this.SpawnOrbsBleed();
            float range = 45f - (float)this.__field_currentPhase * 6f;
            this.nextOrbsBleedTime = MyTime.time + UnityEngine.Random.Range(range * 0.6f, range * 1.4f);
        }
        if (MyTime.time > this.goonsDeadAtTime + this.goonSpawnInterval)
        {
            if (this.goons.Count > 0) return;
            this.SpawnGoons();
        }
    }

    public void SpawnOrbsFollowing()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbFollowing, this.boss.transform.position, Quaternion.identity);
            orb.GetComponent<BossOrb>().Set((float)i * 0.5f, this.__field_currentPhase, this.boss, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
    }

    public void SpawnOrbsShooty()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbShooty, this.boss.GetCenterPosition(), Quaternion.identity);
            orb.GetComponent<BossOrbShooty>().Set(this.boss, this.__field_currentPhase, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
    }

    public void SpawnOrbsBleed()
    {
        List<GameObject> orbs = new List<GameObject>();
        for (int i = 0; i < this.GetNumOrbs(); i++)
        {
            GameObject orb = UnityEngine.Object.Instantiate<GameObject>(this.orbBleed, this.boss.transform.position, Quaternion.identity);
            orb.GetComponent<BossOrbBleed>().Set(this.boss, this.__field_currentPhase, this.__field_currentPhase + 1, i);
            orbs.Add(orb);
        }
        this.IgnoreCollisions(orbs);
    }

    public void IgnoreCollisions(List<GameObject> orbs)
    {
        for (int i = 0; i < orbs.Count; i++)
        {
            Collider first = orbs[i].GetComponent<Collider>();
            if (first == null) continue;
            for (int j = i + 1; j < orbs.Count; j++)
            {
                Collider second = orbs[j].GetComponent<Collider>();
                if (second == null) continue;
                Physics.IgnoreCollision(first, second);
            }
        }
    }

    public void SpawnGoons()
    {
        this.goons = new List<Enemy>();
        int count = this.__field_currentPhase + 2;
        for (int i = 0; i < count; i++)
        {
            EnemyData enemyData = DataManager.Instance.GetEnemyData(MapController.__field_currentMap.stages[0].stageTimeline.boss.enemyName);
            Enemy goon = EnemyManager.Instance.SpawnEnemy(enemyData, 0, true, EEnemyFlag.None, true);
            if (goon == null) continue;
            goon.DisableSpecialAttacks();
            goon.speedMultiplier = 0.6f;
            float hp = this.boss.maxHp * 0.06f;
            goon.maxHp = hp;
            goon.SetMinibossGoon(hp);
            this.goons.Add(goon);
        }
    }

    public void OnPylonCharged(BossPylon pylon)
    {
        this.activePylons.Remove(pylon);
        if (this.activePylons.Count > 0) return;
        this.boss.MakeInvulnerable(false);
        this.GiveWeaponBack();
    }

    public void PylonsDone()
    {
        this.boss.MakeInvulnerable(false);
        this.GiveWeaponBack();
    }

    public void StartPylons()
    {
        this.boss.MakeInvulnerable(true);
        this.activePylons = new List<BossPylon>();
        List<int> remaining = new List<int>();
        for (int i = 0; i < this.pylons.Length; i++) remaining.Add(i);
        for (int i = 0; i < 3; i++)
        {
            int index = UnityEngine.Random.Range(0, remaining.Count);
            int pylonIndex = remaining[index];
            remaining.RemoveAt(index);
            this.activePylons.Add(this.pylons[pylonIndex]);
        }
        foreach (BossPylon pylon in this.activePylons) pylon.Set(this.boss);
        this.audioPylonsSpawn.Play();
        FinalFightController.A_PylonsStarted?.Invoke();
    }

    public void PylonHealing()
    {
        if (this.nextHealTime > MyTime.time) return;
        this.nextHealTime = MyTime.time + this.healInterval;
        if (this.activePylons == null || this.activePylons.Count <= 0) return;
        if (this.boss == null) return;
        if (this.boss.maxHp <= this.boss.__field_hp) return;
        int amount = Mathf.RoundToInt(this.boss.maxHp * 0.023f / 60f * this.healInterval * (float)this.pylons.Length);
        this.boss.Heal(amount);
    }

    public void OnEnemyDamage(Enemy enemy, DamageContainer dc)
    {
        if (enemy != this.boss) return;
        if (this.boss == null) return;
        if (this.boss.__field_hp <= 0f) return;
        float hpRatio = this.boss.__field_hp / this.boss.maxHp;
        if (hpRatio <= 0.25f)
        {
            if (this.__field_currentPhase > 2) return;
            this.__field_currentPhase = 3;
        }
        else if (hpRatio <= 0.5f)
        {
            if (this.__field_currentPhase > 1) return;
            this.__field_currentPhase = 2;
        }
        else if (hpRatio <= 0.75f)
        {
            if (this.__field_currentPhase > 0) return;
            this.__field_currentPhase = 1;
        }
        else
        {
            return;
        }
        this.StartPylons();
    }
}

public partial class GhostKingAttackDarkness
{
    public override void Init()
    {
        this.timer = 0f;
        this.explodeAtTime = this.__field_specialAttack.attackChargeTime;
        this.hasBlasted = false;
        this.hasDamaged = false;
        this.enemyDied = false;
        foreach (ParticleSystem particleSystem in this.chargeParticles) particleSystem.enableEmission = true;
        this.audioStart.Play();
        this.audioCharge.Play();
        GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget?.Invoke();
    }

    public void Blast()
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

    public void BlastDamage()
    {
        GhostKingAttackDarkness.A_Explode?.Invoke();
        this.hasDamaged = true;
        if (GraveyardBossRoom.isPlayerInsideLight)
        {
            this.audioLampSave.Play();
            return;
        }

        PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
        int maxHp = playerHealth.GetCombinedMaxHp();
        // below 75% boss hp the blast hits for twice the player's max hp, otherwise for 75%
        float damage = this.enemy.GetHpRatio() >= 0.75f ? (float)maxHp * 0.75f : (float)playerHealth.GetCombinedMaxHp() * 2f;

        Vector3 direction = MyPlayer.Instance.transform.position - this.enemy.transform.position;
        direction = VectorExtensions.XZVector(direction);
        direction = direction.normalized;
        direction = (direction + Vector3.up).normalized;
        playerHealth.DamagePlayerExternal(damage, 10f, direction, true, "Enemy", DcFlags.BypassAll, EDamageEffect.None, null);
    }

    public override void OnEnemyDied(Enemy enemy)
    {
        if (enemy != this.enemy) return;
        foreach (ParticleSystem particleSystem in this.chargeParticles) particleSystem.enableEmission = false;
        this.enemyDied = true;
    }
}
