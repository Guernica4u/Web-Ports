using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Utility;

// Hand-ported: damage, spawn timeline, weapon ticking and the outline mesh helper.
public partial class FinalFightController
{
    public void OnPlayerDied()
    {
        if (MyPlayer.Instance == null) return;
        WeaponInventory inv = MyPlayer.Instance.inventory.weaponInventory;
        foreach (WeaponBase w in inv.weapons.Values.ToList()) inv.ToggleWeapon(w.weaponData.eWeapon, true);
    }
}

public partial class InventoryItemPrefabUI
{
    public void SetItem(UnlockableBase item)
    {
        this.item = item;
        this.lockedOverlay.SetActive(false);
        if (this.banishedIcon != null) this.banishedIcon.SetActive(false);
        this.icon.color = Color.white;
        this.icon.enabled = item != null;
        if (item == null) { this.t_level.text = ""; return; }
        this.icon.texture = item.GetIcon();
        int level = this.GetLevel(item);
        this.t_level.text = level > 99 ? level.ToString()
            : LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", new Dictionary<string, string> { { "level", level.ToString() } });
        if (this.toolTipObject != null) this.toolTipObject.text = "<size=120%>" + item.GetName() + ":</size> " + item.GetDescription();
        if (!(item is WeaponData w)) return;
        this.RefreshEnabled(!MyPlayer.Instance.inventory.weaponInventory.weapons.TryGetValue(w.eWeapon, out WeaponBase owned) || owned.__field_enabled);
    }
}

public partial class KillEnemyTrigger
{
    public void OnTriggerEnter(Collider collider)
    {
        if (EnemyManager.Instance == null || !EnemyManager.Instance.GetEnemy(collider, out Enemy e) || e == null || !e.CanTakeDamage()) return;
        bool redGhost = !this.canOneshotRedGhost && (int)e.__field_enemyData.enemyName == 39;
        if (!e.IsBoss() && !(redGhost && UnityEngine.Random.Range(0f, 1f) > this.chanceToOneshotRedGhosts))
        {
            e.Kill(this.GetDamageSource());
            return;
        }
        var dc = new DamageContainer(0f, this.GetDamageSource());
        dc.damage = e.maxHp * this.bossPercentage;
        dc.enemy = e;
        dc.knockback = this.knockback;
        dc.direction = (e.transform.position - this.transform.position + Vector3.up).normalized;
        dc.flags = DcFlags.BypassAll;
        e.DamageExternal(dc);
        if (e.IsDead() && this.isBossLamp) MyAchievements.TryUnlock("a_bobsLantern");
    }
}

public partial class ProjectileMelee
{
    public void SpawnEffect()
    {
        foreach (MeleeHit h in this.effectHits) { this.weaponAttack.ProjectileHit(h.pos, h.dir, true, this.useAudio); this.useAudio = false; }
    }
}

public partial class ProjectileScythe
{
    public void SpawnEffect()
    {
        foreach (MeleeHit h in this.effectHits) { this.weaponAttack.ProjectileHit(h.pos, h.dir, true, this.useAudio); this.useAudio = false; }
    }
}

public partial class Outline
{
    // averages the normals of vertices that share a position, for the outline extrusion
    public List<Vector3> SmoothNormals(Mesh mesh)
    {
        Vector3[] v = mesh.vertices;
        var smooth = new List<Vector3>(mesh.normals);
        foreach (var g in Enumerable.Range(0, v.Length).GroupBy(i => v[i]))
        {
            if (g.Count() == 1) continue;
            Vector3 n = Vector3.zero;
            foreach (int i in g) n += smooth[i];
            n.Normalize();
            foreach (int i in g) smooth[i] = n;
        }
        return smooth;
    }

    public void Bake()
    {
        var seen = new HashSet<Mesh>();
        foreach (MeshFilter f in this.GetComponentsInChildren<MeshFilter>())
        {
            if (!seen.Add(f.sharedMesh)) continue;
            this.bakeKeys.Add(f.sharedMesh);
            this.bakeValues.Add(new ListVector3 { data = this.SmoothNormals(f.sharedMesh) });
        }
    }

    private static void CombineSubmeshes(Mesh mesh, Material[] materials)
    {
        if (mesh.subMeshCount == 1 || mesh.subMeshCount > materials.Length) return;
        mesh.subMeshCount++;
        mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
    }

    public void LoadSmoothNormals()
    {
        foreach (MeshFilter f in this.GetComponentsInChildren<MeshFilter>())
        {
            if (f.sharedMesh == null || f.gameObject.CompareTag("NoOutline") || !Outline.registeredMeshes.Add(f.sharedMesh)) continue;
            int i = this.bakeKeys.IndexOf(f.sharedMesh);
            if (i < 0 && !f.sharedMesh.isReadable) continue;
            f.sharedMesh.SetUVs(3, i >= 0 ? this.bakeValues[i].data : this.SmoothNormals(f.sharedMesh));
            Renderer r = f.GetComponent<Renderer>();
            if (r != null) CombineSubmeshes(f.sharedMesh, r.sharedMaterials);
        }
        foreach (SkinnedMeshRenderer s in this.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (s.sharedMesh == null || s.gameObject.CompareTag("NoOutline") || !Outline.registeredMeshes.Add(s.sharedMesh) || !s.sharedMesh.isReadable) continue;
            s.sharedMesh.uv4 = new Vector2[s.sharedMesh.vertexCount];
            CombineSubmeshes(s.sharedMesh, s.sharedMaterials);
        }
    }
}

namespace Assets.Scripts.Actors.Enemies
{
    public partial class Enemy
    {
        public void Damage(DamageContainer dc)
        {
            if (this.__field_hp <= 0f || this.state == EEnemyState.Teleporting || this.isInvulnerable) return;
            if (Mathf.Abs(this.controlHp - this.__field_hp) > 2f) Enemy.A_HpTamper?.Invoke();
            if (((int)this.enemyFlag & 1) != 0) dc.damage *= PlayerStats.GetStat(EStat.EliteDamageMultiplier);
            if (this.debuffs.ContainsKey(EDebuff.Echo)) this.echoDamage += dc.damage;
            if (this.armor > 0f && ((int)dc.flags & 5) != 5) dc.damage *= 1f - this.armor;
            float hp = Mathf.Max(0f, this.__field_hp - dc.damage);
            this.__field_hp = hp;
            this.controlHp = hp;
            if (hp <= 0f) this.EnemyDied(dc);
            else
            {
                if (SaveManager.__field_Instance.config.cfVisualsSettings.damage_flash == 1 && MyTime.time > this.readyToFlashTime)
                {
                    if (this.renderer != null) this.renderer.material = this.whiteMaterial;
                    this.flashing = true;
                    this.stopFlashTime = MyTime.time + this.flashTime;
                    this.readyToFlashTime = this.stopFlashTime + this.flashInterval;
                }
                if (this.__field_enemyData.despawnTime > 0f && this.despawnAtTime <= 0f) this.despawnAtTime = MyTime.time + this.__field_enemyData.despawnTime;
            }
            EffectManager.Instance.NewDamageNumbers(dc, this);
            if (dc.knockback > 0f) this.enemyMovement.Knockback(dc);
            Enemy.A_Damage?.Invoke(this, dc);
            this.A_DamageNonStatic?.Invoke(this, dc);
        }
    }
}

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
    public partial class AegisAttack
    {
        public void FixedUpdate()
        {
            if (!this.isActive && MyTime.time > this.shieldReadyAtTime) this.RegenShield();
            if (MyTime.time > this.nextAmountTime) this.AmplifyShield();
        }
    }
}

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
    public partial class SpecialSkeletonSummoner
    {
        public override List<EEnemy> GetEnemies() => new List<EEnemy> { (EEnemy)1, (EEnemy)2 };
    }
}

namespace Assets.Scripts.Game.Spawning.New
{
    public partial class SummonerController
    {
        public void StartFinalSwarm()
        {
            if (this.isFinalSwarmStarted) return;
            this.isFinalSwarmStarted = true;
            this.TryStopSummoners();
            this.finalSwarmSummoner = new SwarmSummoner(this.id++, new List<EEnemy> { (EEnemy)16 });
            this.AddSummoner(this.finalSwarmSummoner);
            SummonerController.A_FinalSwarmStarted?.Invoke();
        }

        public void TickTimeline()
        {
            this.hadEventThisTick = false;
            float end = GameManager.Instance.HasEnteredBossRoom() ? 600f : this.timeline.GetStageTime();
            if (MyTime.stageTimer >= end && !this.isFinalSwarmStarted) this.StartFinalSwarm();
            if (MapController.isFinalBossStage || GameManager.Instance.HasEnteredBossRoom() || this.isFinalSwarmStarted || this.isFinalBossDead) return;
            if (this.swarmSummoner != null && MyTime.stageTimer >= this.swarmOverAtTime)
            {
                BaseSummoner s = this.swarmSummoner;
                this.summoners.Remove(s);
                s.Cleanup();
                this.swarmSummoner = null;
            }
            int next = this.currentTimelineEvent + 1;
            if (next < this.timeline.events.Count && MyTime.stageTimer >= Mathf.RoundToInt(this.timeline.events[next].timeMinutes * 60f))
            {
                this.StartEvent(next);
                this.hadEventThisTick = true;
            }
            if (MyTime.stageTimer >= this.timeline.checkNewEnemyInterval + this.lastAddedNewEnemyTime) this.TryAddNewEnemyCard();
        }

        public void EventMiniboss(TimelineEvent timelineEvent)
        {
            if (this.minibossPool.Count <= 0) this.minibossPool.AddRange(this.timeline.minibosses);
            int k = MyRandom.random.Next(0, this.minibossPool.Count);
            EnemyData data = DataManager.Instance.GetEnemyData(this.minibossPool[k]);
            this.minibossPool.RemoveAt(k);
            for (int i = 0; i < GameManager.Instance.bossCurses + 1; i++)
            {
                Vector3 pos = SpawnPositions.GetEnemySpawnPositionBiased(null, MyPlayer.Instance.GetSpawnDirectionBias(), 50, 15f);
                if (pos == SpawnPositions.INVALID_POS) pos = MyPlayer.Instance.transform.position;
                if (EnemyManager.Instance.SpawnBoss(data.enemyName, this.id, EEnemyFlag.SummonerMiniboss, pos, 1f) == null)
                    Debug.LogError("Boss is null, failed to spawn mini boss");
            }
            this.stageSummoner.slowmodeMultiplier = 0.25f;
            this.stageSummoner.slowmode = true;
            this.stageSummoner.slowmodeOverAtTime = MyTime.time + 20f;
            this.__field_minibossCount++;
            SummonerController.A_MiniBoss?.Invoke();
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
    public partial class ProjectileBasic
    {
        public void OnCollisionEnter(Collision collision)
        {
            this.CheckCollision(collision.collider, collision.contactCount > 0 ? collision.GetContact(0).normal : Vector3.zero);
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
    public partial class WeaponInventory
    {
        public int GetWeaponLevel(EWeapon eWeapon) => this.weapons.TryGetValue(eWeapon, out WeaponBase w) ? w.level : 0;

        public void ToggleWeapon(EWeapon eWeapon, bool enable)
        {
            if (!this.weapons.TryGetValue(eWeapon, out WeaponBase w)) return;
            w.__field_enabled = enable;
            WeaponInventory.A_WeaponToggled?.Invoke(w);
        }

        public void Tick()
        {
            foreach (WeaponBase w in this.weapons.Values)
            {
                if (!w.__field_enabled || w.usedWeaponAtTime + WeaponUtility.GetWeaponCooldown(w) >= MyTime.time) continue;
                WeaponUtility.WeaponAttack(w);
                w.usedWeaponAtTime = MyTime.time;
            }
        }
    }
}
