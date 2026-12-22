using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Utility;
using System.Collections;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4711

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __RawAddr;

public partial class GhostKingAttackDarkness : EnemySpecialAttackPrefab
{
    public GameObject blastSphere; // 0x50
    public AudioSource audioStart; // 0x58
    public AudioSource audioCharge; // 0x60
    public AudioSource audioBlast; // 0x68
    public AudioSource audioLampSave; // 0x70
    public ParticleSystem[] chargeParticles; // 0x78
    public ParticleSystem blastParticles; // 0x80
    public ShakePreset shakePreset; // 0x88
    public static Action<float> A_LightIntensity; // static @0x0
    public static Action A_DarknessAttackSetEnemyTarget; // static @0x8
    public static Action A_Explode; // static @0x10
    [global::System.NonSerialized] public float timer; // 0x90
    [global::System.NonSerialized] public float explodeAtTime; // 0x94
    [global::System.NonSerialized] public float unchargeTime; // 0x98
    [global::System.NonSerialized] public float sphereScaleBeforeBlast; // 0x9c
    [global::System.NonSerialized] public bool hasBlasted; // 0xa0
    [global::System.NonSerialized] public bool hasDamaged; // 0xa1
    [global::System.NonSerialized] public float blastToDamageDelay; // 0xa4
    [global::System.NonSerialized] public bool enemyDied; // 0xa8
    // RVA: 0x497500 VA: 0x180497500 Slot: 4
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
    // RVA: 0x496E80 VA: 0x180496E80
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
    // RVA: 0x496CA0 VA: 0x180496CA0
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
    // RVA: 0x4968D0 VA: 0x1804968D0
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
    // RVA: 0x496DE0 VA: 0x180496DE0
    public void FinishAttack()
    {
        Action<float> action = GhostKingAttackDarkness.A_LightIntensity;
        if (action != null) action(1f);
        this.blastSphere.SetActive(false);
        this.gameObject.SetActive(false);
        this.ReturnToPool();
    }
    // RVA: 0x497600 VA: 0x180497600 Slot: 5
    public override void OnEnemyDied(Enemy enemy)
    {
        if (enemy != this.enemy) return;
        foreach (ParticleSystem particleSystem in this.chargeParticles) particleSystem.enableEmission = false;
        this.enemyDied = true;
    }
    // RVA: 0x4976C0 VA: 0x1804976C0
    public GhostKingAttackDarkness() : base()
    {
        this.unchargeTime = 1.5f;
        this.sphereScaleBeforeBlast = 10.0f;
        this.blastToDamageDelay = 0.1f;
    }
}
