using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Pickups;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4797

using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PickupOrb : MonoBehaviour
{
    public GameObject hitEffect; // 0x20
    public TrailRenderer trail; // 0x28
    public ParticleSystem[] particleSystems; // 0x30
    public Rigidbody rb; // 0x38
    public EPickup ePickup; // 0x40
    [global::System.NonSerialized] public float timeoutAtTime; // 0x44
    [global::System.NonSerialized] public bool isDone; // 0x48
    // RVA: 0x4DF4B0 VA: 0x1804DF4B0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.timeoutAtTime = MyTime.time + 10.0f;
    }
    // RVA: 0x4DFA40 VA: 0x1804DFA40
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) >= (this.timeoutAtTime)) == false)
        {
            return;
        }
        this.isDone = true;
        if (this.trail != null)
        {
            goto L_1804dfb73;
        }
        TrailRenderer trailRenderer1 = this.trail;
        L_1804dfb6c:
        throw new NullReferenceException();
        L_1804dfb73:
        this.trail.emitting = false;
        if (this.particleSystems == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        ParticleSystem[] particleSystemArray2 = this.particleSystems;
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
            particleSystem1.Clear();
            particleSystem1.Stop();
            num1 += 1;
        }
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1, 0.1f);
        return;
        L_1804dfb72:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4DF6E0 VA: 0x1804DF6E0
    public void Set(EPickup ePickup)
    {
        this.ePickup = ePickup;
        if (this.particleSystems != null)
        {
            foreach (ParticleSystem ps in this.particleSystems)
                if (ps != null) ps.startColor = MyColorUtility.PickupToColor(ePickup);
        }
        if (this.trail != null)
        {
            this.trail.startColor = MyColorUtility.PickupToColor(ePickup);
            this.trail.endColor = this.trail.startColor;
        }
        Vector3 dir = (Vector3.up + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.2f).normalized;
        if (this.rb != null) this.rb.AddForce(dir * 15f, ForceMode.Impulse);
    }
    // RVA: 0x4DF520 VA: 0x1804DF520
    public void OnCollisionEnter(Collision collision)
    {
        if (this.isDone)
        {
            return;
        }
        this.isDone = true;
        if (this.trail != null)
        {
            goto L_1804df6db;
        }
        var obj7 = this.trail;
        L_1804df6d4:
        throw new NullReferenceException();
        L_1804df6db:
        this.trail.emitting = false;
        if (this.particleSystems == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        ParticleSystem[] particleSystemArray1 = this.particleSystems;
        while (!(num1 >= particleSystemArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(particleSystemArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            ParticleSystem particleSystem1 = particleSystemArray1[unchecked((long)(int)(num1))];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            particleSystem1.Clear();
            particleSystem1.Stop();
            num1 += 1;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
        PickupManager pickupManager1 = PickupManager.Instance;
        EPickup ePickup1 = this.ePickup;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        if (pickupManager1 == null)
        {
            throw new NullReferenceException();
        }
        float real10 = 0.2f;
        float real4 = vector31.z;
        float real5 = vector31.z;
        float real6 = vector31.y;
        float real7 = vector31.x;
        float real8 = vector31.x;
        float real9 = vector31.y;
        Pickup pickup1 = pickupManager1.SpawnPickup(ePickup1, new Vector3 { x = real7, y = real6, z = real5 }, 1, true, real10);
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1, 1.0f);
        if (this.hitEffect == null)
        {
            throw new NullReferenceException();
        }
        this.hitEffect.SetActive(true);
        return;
        L_1804df6da:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x4DF950 VA: 0x1804DF950
    public void Timeout()
    {
        this.isDone = true;
        if (this.trail != null)
        {
            goto L_1804dfa31;
        }
        TrailRenderer trailRenderer1 = this.trail;
        L_1804dfa2a:
        throw new NullReferenceException();
        L_1804dfa31:
        this.trail.emitting = false;
        if (this.particleSystems == null)
        {
            throw new NullReferenceException();
        }
        int num1 = 0;
        ParticleSystem[] particleSystemArray2 = this.particleSystems;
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
            particleSystem1.Clear();
            particleSystem1.Stop();
            num1 += 1;
        }
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        UnityEngine.Object.Destroy(gameObject1, 0.1f); return;
        L_1804dfa30:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PickupOrb() : base()
    {
        {} return;
    }
}
