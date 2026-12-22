using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Menu.Shop;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4690

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RotatingProjectiles : MonoBehaviour
{
    public GameObject prefab; // 0x20
    public float baseProjectileRadius; // 0x28
    public AudioSource audioSpawn; // 0x30
    public AudioSource audioLoop; // 0x38
    [global::System.NonSerialized] public float baseLoopVolume; // 0x40
    [global::System.NonSerialized] public List<ParticleSystem> prefabs; // 0x48
    [global::System.NonSerialized] public int amount; // 0x50
    [global::System.NonSerialized] public float projectileRadius; // 0x54
    [global::System.NonSerialized] public float rotationSpeed; // 0x58
    public const int maxQuantity = 50;
    [global::System.NonSerialized] public float maxRotationSpeed; // 0x5c
    [global::System.NonSerialized] public Vector3[] rockPositions; // 0x60
    [global::System.NonSerialized] public List<RaycastUtility.ConeSphere> debugSpheres; // 0x68
    [global::System.NonSerialized] public Dictionary<int, Dictionary<Collider, float>> projectileEnemiesCooldowns; // 0x70
    [global::System.NonSerialized] public float enemyHitCooldown; // 0x78
    public WeaponBase weaponBase; // 0x80
    [global::System.NonSerialized] public float fadeTimer; // 0x88
    [global::System.NonSerialized] public float fadeTime; // 0x8c
    [global::System.NonSerialized] public bool isActive; // 0x90
    [global::System.NonSerialized] public float startTime; // 0x94
    [global::System.NonSerialized] public float endTime; // 0x98
    [global::System.NonSerialized] public float duration; // 0x9c
    public float baseDistance; // 0xa0
    [global::System.NonSerialized] public Vector3 defaultScale; // 0xa4
    [global::System.NonSerialized] public Vector3 projectileScale; // 0xb0
    [global::System.NonSerialized] public float scaleMultiplier; // 0xbc
    [global::System.NonSerialized] public float distance; // 0xc0
    // RVA: 0x35F320 VA: 0x18035F320
    public void SetWeapon(WeaponBase weaponBase)
    {
        this.weaponBase = weaponBase;
        this.TryInit(); return;
    }
    // RVA: 0x35F6E0 VA: 0x18035F6E0
    public void TryInit()
    {
        object obj4;
        if (this.prefabs != null)
        {
            return;
        }
        List<ParticleSystem> list11 = new List<ParticleSystem>();
        this.prefabs = list11;
        if (this.prefab == null)
        {
            obj4 = this.prefab;
        }
        else
        {
            List<ParticleSystem> list12 = this.prefabs;
            ParticleSystem particleSystem1 = this.prefab.GetComponent<ParticleSystem>();
            if (list12 != null)
            {
                object obj7 = (global::WebPort.Raw.Add(list12, particleSystem1));
                if (this.prefab == null)
                {
                    obj4 = this.prefab;
                }
                else
                {
                    Transform transform1 = this.prefab.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = transform1.localScale;
                        float real1 = vector31.x;
                        float real2 = vector31.x;
                        float real3 = vector31.y;
                        float real4 = vector31.y;
                        float real5 = this.baseProjectileRadius;
                        this.defaultScale.x = real2;
                        this.defaultScale.y = real4;
                        float real6 = vector31.z;
                        this.defaultScale.z = real6;
                        this.projectileRadius = real5;
                        if (this.audioLoop == null)
                        {
                            obj4 = this.audioLoop;
                        }
                        else
                        {
                            float real7 = this.audioLoop.volume;
                            this.baseLoopVolume = real7;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35F810 VA: 0x18035F810
    public void Update()
    {
        this.TryInit();
        if (this.fadeTime > this.fadeTimer)
        {
            this.fadeTimer = Mathf.Clamp01(this.fadeTimer + MyTime.deltaTime);
        }

        float fadeRatio = this.fadeTimer / this.fadeTime;
        float alpha = this.isActive ? Mathf.Clamp01(fadeRatio) : 1f - Mathf.Clamp01(fadeRatio);

        this.audioLoop.volume = alpha * this.baseLoopVolume;

        float timeRatio = Mathf.Clamp01((MyTime.time - this.startTime) / (this.endTime - this.startTime));
        if (this.amount > 0)
        {
            float angleStep = 360f / (float)this.amount;
            float distance = timeRatio * this.distance;
            for (int i = 0; i < this.amount; i++)
            {
                ParticleSystem particle = this.prefabs[i];
                Quaternion rotation = Quaternion.Euler(0f, (float)i * angleStep, 0f);
                Vector3 forward = rotation * Vector3.forward;
                float radius = MyPlayer.Instance.width + 2f + distance;
                particle.transform.localPosition = radius * forward;
                particle.transform.localScale = alpha * this.projectileScale;
            }
        }

        this.transform.Rotate(Vector3.up, this.rotationSpeed * MyTime.deltaTime, Space.Self);
    }
    // RVA: 0x35EAC0 VA: 0x18035EAC0
    public bool CanHitbox()
    {
        if (!(this.isActive))
        {
            return (this.fadeTime > this.fadeTimer) == true;
        }
        return true;
    }
    // RVA: 0x35EAE0 VA: 0x18035EAE0
    public void FixedUpdate()
    {
        this.StepHitboxes(); return;
    }
    // RVA: 0x35F440 VA: 0x18035F440
    public void StepHitboxes()
    {
        if (!this.isActive && this.fadeTime <= this.fadeTimer) return;

        this.debugSpheres.Clear();
        for (int i = 0; i < this.prefabs.Count; i++)
        {
            if (!this.prefabs[i].gameObject.activeInHierarchy) continue;

            Vector3 position = this.prefabs[i].transform.position;
            Collider[] colliders;
            int count = EnemyTargeting.GetEnemiesInRadiusSafe(this, position, this.projectileRadius, out colliders);
            for (int j = 0; j < count; j++)
            {
                this.HitEnemy(i, colliders[j]);
            }
            this.rockPositions[i] = this.prefabs[i].transform.position;
        }
    }
    // RVA: 0x35EB10 VA: 0x18035EB10
    public bool HitEnemy(int projectileIndex, Collider collider)
    {
        if (collider == null) return false;

        if (!this.projectileEnemiesCooldowns.ContainsKey(projectileIndex))
            this.projectileEnemiesCooldowns.Add(projectileIndex, new Dictionary<Collider, float>());

        float lastHit;
        if (this.projectileEnemiesCooldowns[projectileIndex].TryGetValue(collider, out lastHit))
        {
            if (this.enemyHitCooldown > MyTime.time - lastHit) return false;
        }

        Enemy enemy;
        if (!EnemyManager.Instance.GetEnemy(collider, out enemy)) return false;
        if (enemy.IsDead()) return false;

        Vector3 direction = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
        DamageContainer damageContainer = WeaponUtility.GetDamageContainer(this.weaponBase, null, enemy, direction, -1f);
        enemy.DamageFromPlayerWeapon(damageContainer);

        Vector3 closestPoint = collider.ClosestPoint(this.transform.position);
        EffectManager.Instance.EnemyHitEffect(closestPoint, direction, enemy != null, this.weaponBase.weaponData.eWeapon, null, true);
        this.projectileEnemiesCooldowns[projectileIndex][collider] = MyTime.time;
        return true;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnDrawGizmosSelected()
    {
    }
    // RVA: 0x35F350 VA: 0x18035F350
    public void Show()
    {
        AudioSource audioSource1;
        this.fadeTimer = 0.0f;
        this.isActive = true;
        if (this.audioSpawn == null)
        {
            audioSource1 = this.audioSpawn;
        }
        else
        {
            this.audioSpawn.Play();
            if (this.audioLoop == null)
            {
                audioSource1 = this.audioLoop;
            }
            else
            {
                this.audioLoop.Play();
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                this.startTime = real1;
                this.endTime = real1 + this.duration;
                GameObject gameObject1 = this.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    GameObject gameObject2 = this.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35EAF0 VA: 0x18035EAF0
    public void Hide()
    {
        this.fadeTimer = 0.0f;
        this.isActive = false;
    }
    // RVA: 0x35F060 VA: 0x18035F060
    public void SetAmount(int newAmount)
    {
        object obj9;
        object obj11;
        this.TryInit();
        if (!(newAmount < 50))
        {
            goto L_18035f1d7;
        }
        int num1 = ((newAmount < 0) ? 0 : newAmount);
        this.amount = num1;
        if (!(num1 <= 0))
        {
            goto L_18035f1d9;
        }
        L_18035f1d6:
        if (this.prefabs == null)
        {
            obj9 = this.prefabs;
        }
        else
        {
            int num2 = 0;
            while (true)
            {
                if (num2 >= global::WebPort.Raw.L(this.prefabs)._size)
                {
                    return;
                }
                if (num2 < this.amount)
                {
                    List<ParticleSystem> list11 = this.prefabs;
                }
                else
                {
                    if (this.prefabs == null)
                    {
                        obj9 = this.prefabs;
                        obj11 = this.prefabs;
                        break;
                    }
                    ParticleSystem particleSystem1 = this.prefabs[num2];
                    if (particleSystem1 == null)
                    {
                        break;
                    }
                    GameObject gameObject1 = particleSystem1.gameObject;
                    if (gameObject1 == null)
                    {
                        break;
                    }
                    gameObject1.SetActive(false);
                }
                if (this.prefabs == null)
                {
                    obj9 = this.prefabs;
                    break;
                }
                num2 += 1;
            }
        }
        throw new NullReferenceException();
        L_18035f1d9:
        int num3 = 0;
        L_18035f110:
        while (true)
        {
            if (this.prefabs == null)
            {
                obj9 = this.prefabs;
                break;
            }
            if (num3 < global::WebPort.Raw.L(this.prefabs)._size)
            {
                List<ParticleSystem> list12 = this.prefabs;
            }
            else
            {
                List<ParticleSystem> list13 = this.prefabs;
                GameObject gameObject2 = this.prefab;
                Transform transform1 = this.transform;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, transform1);
                if (gameObject3 == null)
                {
                    break;
                }
                ParticleSystem particleSystem2 = gameObject3.GetComponent<ParticleSystem>();
                object obj20 = (global::WebPort.Raw.Add(list13, particleSystem2));
            }
            if (this.prefabs == null)
            {
                obj11 = this.prefabs;
                break;
            }
            ParticleSystem particleSystem3 = this.prefabs[num3];
            if (particleSystem3 == null)
            {
                break;
            }
            GameObject gameObject4 = particleSystem3.gameObject;
            if (gameObject4 == null)
            {
                break;
            }
            gameObject4.SetActive(true);
            if (!(num3 + 1 < this.amount))
            {
                goto L_18035f1d6;
            }
            num3 += 1;
        }
        L_18035f1da:
        throw new NullReferenceException();
        L_18035f1d7:
        this.amount = 49;
        num3 = 0;
        goto L_18035f110;
    }
    // RVA: 0x35F270 VA: 0x18035F270
    public void SetSize(float multiplier)
    {
        this.TryInit();
        this.scaleMultiplier = multiplier;
        float real1 = multiplier * this.baseProjectileRadius;
        this.projectileRadius = real1;
        float real2 = multiplier * this.defaultScale.x;
        float real3 = multiplier * this.defaultScale.y;
        this.projectileScale.x = real2;
        this.projectileScale.y = real3;
        float real4 = multiplier * this.defaultScale.z;
        this.projectileScale.z = real4;
        this.distance = real1 + this.baseDistance + multiplier * 0.33f;
    }
    // RVA: 0x35F300 VA: 0x18035F300
    public void SetSpeed(float speed)
    {
        float real1;
        if ((0f > speed) == true)
        {
            real1 = 0f;
        }
        else if ((speed > this.maxRotationSpeed) == true)
        {
            real1 = this.maxRotationSpeed;
        }
        else
        {
            this.rotationSpeed = speed;
            return;
        }
        this.rotationSpeed = real1;
    }
    // RVA: 0x35F260 VA: 0x18035F260
    public void SetDuration(float duration)
    {
        this.duration = duration;
    }
    // RVA: 0x35FD30 VA: 0x18035FD30
    public RotatingProjectiles() : base()
    {
        this.baseProjectileRadius = 1.0f;
        this.rotationSpeed = 50.0f;
        this.maxRotationSpeed = 450.0f;
        Vector3[] vector3Array1 = new Vector3[50];
        this.rockPositions = vector3Array1;
        List<RaycastUtility.ConeSphere> list11 = new List<RaycastUtility.ConeSphere>();
        this.debugSpheres = list11;
        Dictionary<int, Dictionary<Collider, float>> dictionary21 = new Dictionary<int, Dictionary<Collider, float>>();
        this.projectileEnemiesCooldowns = dictionary21;
        this.enemyHitCooldown = 0.4f;
        this.fadeTime = 0.25f;
        this.baseDistance = 4.0f;
        this.scaleMultiplier = 1.0f;
        {} return;
    }
}
