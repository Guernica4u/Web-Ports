using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4709

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemySpecialAttackSpinningLasers : EnemySpecialAttackPrefab
{
    public Rigidbody rb; // 0x50
    public Transform disk; // 0x58
    public Transform laserParent; // 0x60
    [global::System.NonSerialized] public Transform[] lasers; // 0x68
    [global::System.NonSerialized] public float overAtTime; // 0x70
    [global::System.NonSerialized] public float startedAtTime; // 0x74
    [global::System.NonSerialized] public float laserLength; // 0x78
    [global::System.NonSerialized] public float maxLaserLength; // 0x7c
    [global::System.NonSerialized] public Vector3 defaultScale; // 0x80
    [global::System.NonSerialized] public float defaultVolume; // 0x8c
    public AudioSource audio; // 0x90
    [global::System.NonSerialized] public float audioFadeTime; // 0x98
    [global::System.NonSerialized] public float damageCooldown; // 0x9c
    [global::System.NonSerialized] public float nextDamageReadyTime; // 0xa0
    public float defaultSpinSpeed; // 0xa4
    public float diskRotationSpeed; // 0xa8
    [global::System.NonSerialized] public float spinSpeed; // 0xac
    [global::System.NonSerialized] public float spinAngle; // 0xb0
    [global::System.NonSerialized] public float spinPhaseOffset; // 0xb4
    // RVA: 0x48F570 VA: 0x18048F570 Slot: 4
    public override void Init()
    {
        float real1 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
        float real2 = (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
        float real3 = (this.defaultScale.y - Vector3.zero.y) * (this.defaultScale.y - Vector3.zero.y) + real1 + real2;
        if (((9.9999994e-11f) > (real3)) != false)
        {
            float real4 = (this.defaultScale.x - Vector3.zero.x) * (this.defaultScale.x - Vector3.zero.x);
            float real5 = (this.defaultScale.z - Vector3.zero.z) * (this.defaultScale.z - Vector3.zero.z);
            this.OnceInit();
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real6 = MyTime.time;
        EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
        this.startedAtTime = real6;
        if (enemySpecialAttack1 != null)
        {
            this.overAtTime = real6 + enemySpecialAttack1.duration;
            float real7 = MyTime.time + 0.75f;
            this.laserLength = 1.0f;
            this.nextDamageReadyTime = real7;
            if (this.audio == null)
            {
                AudioSource audioSource1 = this.audio;
            }
            else
            {
                this.audio.volume = 0f;
                this.spinSpeed = this.defaultSpinSpeed;
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                if (!(MapController.index <= 0))
                {
                    float real8;
                    if (1 != 0)
                    {
                        real8 = this.spinSpeed;
                    }
                    else
                    {
                        float real9 = this.spinSpeed;
                        real8 = real9;
                    }
                    float real10 = ((float)(MapController.index) * 0.4f + 1.0f) * real8;
                    this.spinSpeed = real10;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48F990 VA: 0x18048F990
    public void OnceInit()
    {
        unsafe
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                object obj9;
                Vector3 vector31 = transform1.localScale;
                float real1 = vector31.x;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.y;
                this.defaultScale.x = real2;
                this.defaultScale.y = real4;
                float real5 = vector31.z;
                this.defaultScale.z = real5;
                if (this.audio == null)
                {
                    obj9 = this.audio;
                }
                else
                {
                    float real6 = this.audio.volume;
                    this.defaultVolume = real6;
                    if (this.laserParent == null)
                    {
                        obj9 = this.laserParent;
                    }
                    else
                    {
                        Transform transform2 = this.laserParent.transform;
                        if (transform2 != null)
                        {
                            object obj12;
                            int num1 = transform2.childCount;
                            Transform[] transformArray1 = new Transform[num1];
                            this.lasers = transformArray1;
                            if (this.laserParent == null)
                            {
                                obj12 = this.laserParent;
                            }
                            else
                            {
                                Transform transform3 = this.laserParent;
                                int num2 = 0;
                                while (true)
                                {
                                    Transform transform4 = transform3.transform;
                                    if (transform4 == null)
                                    {
                                        break;
                                    }
                                    int num3 = transform4.childCount;
                                    if (num2 >= num3)
                                    {
                                        return;
                                    }
                                    if (this.laserParent == null)
                                    {
                                        obj9 = this.laserParent;
                                        break;
                                    }
                                    Transform[] transformArray2 = this.lasers;
                                    Transform transform5 = this.laserParent.transform;
                                    if (transform5 == null)
                                    {
                                        break;
                                    }
                                    Transform transform6 = transform5.GetChild(num2);
                                    if (transformArray2 == null)
                                    {
                                        break;
                                    }
                                    if (transform6 != null)
                                    {
                                        var obj18 = transform6;
                                        if (obj18 == null)
                                        {
                                            throw new System.ArrayTypeMismatchException();
                                        }
                                    }
                                    if (unchecked((uint)(num2)) >= unchecked((uint)(transformArray2.Length)))
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    transformArray2[unchecked((long)(int)(num2))] = transform6;
                                    if (this.laserParent == null)
                                    {
                                        obj12 = this.laserParent;
                                        break;
                                    }
                                    transform3 = this.laserParent;
                                    num2 += 1;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_18048fb2a:
            throw new System.ArrayTypeMismatchException();
            L_18048fb3a:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x48EF50 VA: 0x18048EF50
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
    // RVA: 0x48F7C0 VA: 0x18048F7C0
    public void OnTriggerStay(Collider other)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = this.nextDamageReadyTime;
        if ((real1 > MyTime.time) == true)
        {
            return;
        }
        EnemySpecialAttack enemySpecialAttack1 = this.__field_specialAttack;
        float real2 = MyTime.time + this.damageCooldown;
        this.nextDamageReadyTime = real2;
        if (enemySpecialAttack1 != null)
        {
            float real3 = enemySpecialAttack1.GetDamage(this.enemy);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj11 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    float real4 = Vector3.up.z;
                    Vector3 vector31 = Vector3.up;
                    DcFlags dcFlags1 = this.GetDamageFlags();
                    if (playerHealth1 != null)
                    {
                        float real6 = vector31.x;
                        float real7 = vector31.y;
                        (playerHealth1).DamagePlayerExternal(real3, 0f, new Vector3 { x = real6, y = real7, z = real4 }, false, "Enemy", dcFlags1, EDamageEffect.None, null);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48FB40 VA: 0x18048FB40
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
    // RVA: 0x490260 VA: 0x180490260
    public EnemySpecialAttackSpinningLasers() : base()
    {
        this.laserLength = 250.0f;
        this.maxLaserLength = 250.0f;
        this.audioFadeTime = 1.0f;
        this.damageCooldown = 0.1f;
    }
}
