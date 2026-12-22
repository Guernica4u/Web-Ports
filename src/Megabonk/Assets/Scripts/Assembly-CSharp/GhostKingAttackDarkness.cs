using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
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
        unsafe
        {
            object obj10;
            EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
            this.timer = 0.0f;
            if (enemySpecialAttack1 != null)
            {
                goto L_1804975f0;
            }
            L_1804975e9:
            throw new NullReferenceException();
            L_1804975f0:
            this.explodeAtTime = enemySpecialAttack1.attackChargeTime;
            this.hasBlasted = false;
            this.hasDamaged = false;
            this.enemyDied = false;
            if (this.chargeParticles == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            ParticleSystem[] particleSystemArray2 = this.chargeParticles;
            while (!(num1 >= particleSystemArray2.Length))
            {
                if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                long num2 = unchecked((long)(int)(num1));
                ParticleSystem particleSystem1 = particleSystemArray2[num2];
                if (particleSystem1 == null)
                {
                    throw new NullReferenceException();
                }
                particleSystem1.enableEmission = true;
                num1 += 1;
            }
            if (this.audioStart == null)
            {
                throw new NullReferenceException();
            }
            this.audioStart.Play();
            if (this.audioCharge == null)
            {
                throw new NullReferenceException();
            }
            this.audioCharge.Play();
            Action action1 = GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget;
            if (action1 != null)
            {
                action1.Invoke();
            }
            return;
            L_1804975ef:
            throw new IndexOutOfRangeException();
        }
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
        object obj10;
        this.hasBlasted = true;
        this.timer = 0.0f;
        if (this.chargeParticles != null)
        {
            goto L_180496dd6;
        }
        ParticleSystem[] particleSystemArray1 = this.chargeParticles;
        L_180496dcf:
        throw new NullReferenceException();
        L_180496dd6:
        int num1 = 0;
        ParticleSystem[] particleSystemArray2 = this.chargeParticles;
        while (!(num1 >= particleSystemArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem1 = particleSystemArray2[unchecked((long)(int)(num1))];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            particleSystem1.enableEmission = false;
            particleSystem1.Stop();
            num1 += 1;
        }
        if (this.blastParticles == null)
        {
            throw new NullReferenceException();
        }
        this.blastParticles.Play();
        if (this.blastSphere == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.blastSphere.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true);
        if (this.audioCharge == null)
        {
            throw new NullReferenceException();
        }
        this.audioCharge.Stop();
        if (this.audioBlast == null)
        {
            throw new NullReferenceException();
        }
        this.audioBlast.Play();
        if (PlayerCamera.Instance == null)
        {
            throw new NullReferenceException();
        }
        Shaker shaker1 = PlayerCamera.Instance.shaker;
        if (shaker1 == null)
        {
            throw new NullReferenceException();
        }
        shaker1.Shake(this.shakePreset, 0); return;
        L_180496dd5:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4968D0 VA: 0x1804968D0
    public void BlastDamage()
    {
        unsafe
        {
            object obj13;
            float real1;
            float real3;
            float real30;
            float real31;
            float real32;
            Action action1 = GhostKingAttackDarkness.A_Explode;
            if (action1 != null)
            {
                action1.Invoke();
            }
            this.hasDamaged = true;
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            if (!(GraveyardBossRoom.isPlayerInsideLight))
            {
                goto L_180496c95;
            }
            if (this.audioLampSave != null)
            {
                goto L_180496c97;
            }
            object obj11 = this.audioLampSave;
            L_180496c94:
            throw new NullReferenceException();
            L_180496c97:
            this.audioLampSave.Play();
            return;
            goto L_180496c96;
            L_180496c95:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
            if (playerHealth1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = playerHealth1.GetCombinedMaxHp();
            if (this.enemy == null)
            {
                obj11 = this.enemy;
                real1 = (float)(num1);
                throw new NullReferenceException();
            }
            float real2 = this.enemy.GetHpRatio();
            if (((0.75f) > (real2)) == false)
            {
                real3 = (float)(num1) * 0.75f;
            }
            else
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    real1 = (float)(num1);
                    throw new NullReferenceException();
                }
                if (myPlayer2.inventory == null)
                {
                    obj13 = myPlayer2.inventory;
                    real1 = (float)(num1);
                    throw new NullReferenceException();
                }
                PlayerHealth playerHealth2 = myPlayer2.inventory.playerHealth;
                if (playerHealth2 == null)
                {
                    obj13 = myPlayer2.inventory;
                    real1 = (float)(num1);
                    throw new NullReferenceException();
                }
                int num2 = playerHealth2.GetCombinedMaxHp();
                real3 = (float)(num2 + num2);
            }
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = myPlayer3.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            if (this.enemy == null)
            {
                throw new NullReferenceException();
            }
            float real7 = vector31.y;
            float real8 = vector31.x;
            float real9 = vector31.z;
            Transform transform2 = this.enemy.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector32 = transform2.position;
            float real10 = real8 - vector32.x;
            float real11 = real7 - vector32.y;
            float real12 = real9 - vector32.z;
            float real13 = real8 - vector32.x;
            float real14 = real7 - vector32.y;
            float real15 = real9 - vector32.z;
            float real16 = vector32.x;
            float real17 = vector32.y;
            float real18 = vector32.z;
            vector32 = VectorExtensions.XZVector(new Vector3 { x = real10, y = real11, z = real12 });
            real10 = vector32.x;
            real12 = vector32.z;
            float real19 = vector32.x;
            float real20 = vector32.y;
            float real21 = vector32.z;
            float real22 = vector32.x;
            float real23 = vector32.y;
            Vector3 vector33 = new Vector3 { x = real19, y = real20, z = real21 };
            vector32 = vector33.normalized;
            real10 = vector32.x + Vector3.up.x;
            real11 = vector32.y + Vector3.up.y;
            real12 = vector32.z + Vector3.up.z;
            float real24 = vector32.z;
            float real25 = vector32.y;
            float real26 = vector32.x;
            float real27 = vector32.x + Vector3.up.x;
            float real28 = vector32.y + Vector3.up.y;
            float real29 = vector32.z + Vector3.up.z;
            Vector3 vector34 = new Vector3 { x = real10, y = real11, z = real12 };
            vector32 = vector34.normalized;
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth3 = myPlayer4.inventory.playerHealth;
            if (playerHealth3 == null)
            {
                throw new NullReferenceException();
            }
            real12 = vector32.z;
            float real33 = vector32.z;
            float real34 = vector32.y;
            float real35 = vector32.x;
            float real36 = vector32.x;
            float real37 = vector32.y;
            (playerHealth3).DamagePlayerExternal(real3, 10.0f, new Vector3 { x = real35, y = real34, z = real33 }, true, "Enemy", DcFlags.BypassAll, EDamageEffect.None, null);
            return;
            L_180496c96: ;
        }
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
        Enemy enemy1 = this.enemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy != enemy1)
        {
            return;
        }
        if (this.chargeParticles != null)
        {
            goto L_1804976b5;
        }
        ParticleSystem[] particleSystemArray1 = this.chargeParticles;
        L_1804976ae:
        throw new NullReferenceException();
        L_1804976b5:
        int num1 = 0;
        ParticleSystem[] particleSystemArray2 = this.chargeParticles;
        while (!(num1 >= particleSystemArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem1 = particleSystemArray2[unchecked((long)(int)(num1))];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            particleSystem1.enableEmission = false;
            num1 += 1;
        }
        this.enemyDied = true;
        return;
        L_1804976b4:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4976C0 VA: 0x1804976C0
    public GhostKingAttackDarkness() : base()
    {
        this.unchargeTime = 1.5f;
        this.sphereScaleBeforeBlast = 10.0f;
        this.blastToDamageDelay = 0.1f;
    }
}
