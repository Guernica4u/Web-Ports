using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4680

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SkatingAnimations : MonoBehaviour
{
    public Animator animator; // 0x20
    [global::System.NonSerialized] public PlayerMovement playerMovement; // 0x28
    public AudioSource skateSfx; // 0x30
    [global::System.NonSerialized] public string lastAnimationName; // 0x38
    [global::System.NonSerialized] public float maxVolume; // 0x40
    [global::System.NonSerialized] public float skateVolumeBoost; // 0x44
    [global::System.NonSerialized] public float idleThreshold; // 0x48
    [global::System.NonSerialized] public Queue<float> speedChangeQueue; // 0x50
    [global::System.NonSerialized] public Queue<float> rotationChangeQueue; // 0x58
    [global::System.NonSerialized] public float previousSpeed; // 0x60
    [global::System.NonSerialized] public Vector3 previousForward; // 0x64
    [global::System.NonSerialized] public int averageFrameCount; // 0x70
    [global::System.NonSerialized] public float speedChangeThreshold; // 0x74
    [global::System.NonSerialized] public float rotationChangeThreshold; // 0x78
    [global::System.NonSerialized] public float nextKickTime; // 0x7c
    [global::System.NonSerialized] public float minKickInterval; // 0x80
    [global::System.NonSerialized] public float maxKickInterval; // 0x84
    // RVA: 0x360270 VA: 0x180360270
    public void Awake()
    {
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Transform transform2 = (Transform)(transform1.root);
            if (transform2 != null)
            {
                PlayerMovement playerMovement1 = transform2.GetComponent<PlayerMovement>();
                this.playerMovement = playerMovement1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x360BD0 VA: 0x180360BD0
    public void Update()
    {
        PlayerMovement playerMovement1 = this.playerMovement;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (playerMovement1 == null)
        {
            return;
        }
        if (this.playerMovement != null)
        {
            goto L_180360e8f;
        }
        var obj12 = this.playerMovement;
        L_180360e8e:
        throw new NullReferenceException();
        L_180360e8f:
        bool flag2 = this.playerMovement.IsTouchingGround();
        if (this.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.playerMovement.GetVelocity();
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = new Vector3 { x = real2, y = real3, z = real4 };
        float real7 = vector32.magnitude;
        if (flag2)
        {
            goto L_180360e91;
        }
        L_180360d89:
        if (this.skateSfx == null)
        {
            throw new NullReferenceException();
        }
        if (this.skateSfx.isPlaying)
        {
            if (this.skateSfx == null)
            {
                throw new NullReferenceException();
            }
            AudioSource audioSource1 = this.skateSfx;
            float real8 = this.skateSfx.volume;
            float real9 = Time.deltaTime;
            float real10 = (0f > real9 * 15.0f) == true ? 0f : ((real9 * 15.0f) > (1.0f)) == false ? real9 * 15.0f : 1.0f;
            audioSource1.volume = (0f - real8) * real10 + real8;
            if (this.skateSfx == null)
            {
                throw new NullReferenceException();
            }
            float real11 = this.skateSfx.volume;
            if (((0.005f) >= (real11)) != false)
            {
                if (this.skateSfx == null)
                {
                    throw new NullReferenceException();
                }
                this.skateSfx.Stop();
            }
        }
        goto L_180360e92;
        L_180360e91:
        if (((real7) > (this.idleThreshold)) == false)
        {
            goto L_180360d89;
        }
        if (this.skateSfx == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.skateSfx.isPlaying))
        {
            if (this.skateSfx == null)
            {
                throw new NullReferenceException();
            }
            this.skateSfx.volume = 0f;
            if (this.skateSfx == null)
            {
                throw new NullReferenceException();
            }
            this.skateSfx.Play();
        }
        float real12 = (15.0f > real7) == false ? this.maxVolume : (real7 - 1.0f) / 15.0f * this.maxVolume;
        if (this.skateSfx == null)
        {
            throw new NullReferenceException();
        }
        AudioSource audioSource2 = this.skateSfx;
        float real14 = this.skateSfx.volume;
        float real15 = real12 * this.skateVolumeBoost;
        float real16 = Time.deltaTime;
        float real17 = (0f > real16 * 15.0f) == true ? 0f : ((real16 * 15.0f) > (1.0f)) == false ? real16 * 15.0f : 1.0f;
        audioSource2.volume = (real15 - real14) * real17 + real14;
        L_180360e92:
        float real18 = this.skateVolumeBoost;
        float real19 = Time.deltaTime;
        float real20 = (0f > real19 * 8.0f) == true ? 0f : ((real19 * 8.0f) > (1.0f)) == false ? real19 * 8.0f : 1.0f;
        this.skateVolumeBoost = (1.0f - real18) * real20 + real18;
    }
    // RVA: 0x360BC0 VA: 0x180360BC0
    public void Kick()
    {
        this.skateVolumeBoost = 3.0f;
    }
    // RVA: 0x3602E0 VA: 0x1803602E0
    public void FixedUpdate()
    {
        if (this.playerMovement == null) return;
        Rigidbody rigidbody = this.playerMovement.rb;
        float magnitude = rigidbody.velocity.magnitude;
        this.speedChangeQueue.Enqueue(magnitude - this.previousSpeed);
        if (this.speedChangeQueue.Count > this.averageFrameCount) this.speedChangeQueue.Dequeue();
        float num = 0f;
        foreach (float item in this.speedChangeQueue) num += item;
        float num2 = num / (float)this.speedChangeQueue.Count;
        bool flag = num2 > this.speedChangeThreshold;
        if (num2 > -0.02f)
        {
            Vector3 origin = this.transform.position + Vector3.up;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit raycastHit, 1.5f, GameManager.Instance.whatIsGround)
                && Vector3.Angle(Vector3.up, raycastHit.normal) > 5f && rigidbody.velocity.y > 1f)
            {
                flag = true;
            }
        }
        this.previousSpeed = magnitude;
        Vector3 forward = this.transform.forward;
        this.rotationChangeQueue.Enqueue(Vector3.Angle(this.previousForward, forward));
        if (this.rotationChangeQueue.Count > this.averageFrameCount) this.rotationChangeQueue.Dequeue();
        float num3 = 0f;
        foreach (float item2 in this.rotationChangeQueue) num3 += item2;
        float num4 = num3 / (float)this.rotationChangeQueue.Count;
        if (num4 > this.rotationChangeThreshold) flag = true;
        this.previousForward = forward;
        if (Time.time >= this.nextKickTime && this.playerMovement.GetWishDir().sqrMagnitude > 1e-10f)
        {
            this.nextKickTime = Time.time + UnityEngine.Random.Range(this.minKickInterval, this.maxKickInterval);
            flag = true;
        }
        bool flag2 = this.playerMovement.GetWishDir().sqrMagnitude < 1e-10f && rigidbody.velocity.magnitude < this.idleThreshold;
        this.animator.SetBool("idle", flag2);
        this.animator.SetBool("kicking", flag);
    }
    // RVA: 0x360EA0 VA: 0x180360EA0
    public SkatingAnimations() : base()
    {
        this.maxVolume = 0.15f;
        this.skateVolumeBoost = 1.0f;
        this.idleThreshold = 1.0f;
        Queue<float> queue11 = new Queue<float>();
        this.speedChangeQueue = queue11;
        Queue<float> queue12 = new Queue<float>();
        this.rotationChangeQueue = queue12;
        this.averageFrameCount = 10;
        this.speedChangeThreshold = 0.06f;
        this.rotationChangeThreshold = 2.0f;
        this.minKickInterval = 0.5f;
        this.maxKickInterval = 1.5f;
        {} return;
    }
}
