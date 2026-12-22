using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4898

using System;
using UnityEngine;

using static __SharedBodyStubs;

public partial class VelocityParticles : MonoBehaviour
{
    public ParticleSystem[] particleSystems; // 0x20
    [global::System.NonSerialized] public ParticleSystem.VelocityOverLifetimeModule[] velocityModules; // 0x28
    [global::System.NonSerialized] public Vector3 velocity; // 0x30
    [global::System.NonSerialized] public Vector3 previousPos; // 0x3c
    // RVA: 0x52D980 VA: 0x18052D980
    public void Start()
    {
        object obj9;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            goto L_18052da95;
        }
        L_18052da8e:
        throw new NullReferenceException();
        L_18052da95:
        Vector3 vector31 = transform1.position;
        float real1 = vector31.x;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.y;
        this.previousPos.x = real2;
        this.previousPos.y = real4;
        float real5 = vector31.z;
        this.previousPos.z = real5;
        if (this.particleSystems == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.particleSystems.Length;
        ParticleSystem.VelocityOverLifetimeModule[] velocityOverLifetimeModuleArray1 = new ParticleSystem.VelocityOverLifetimeModule[num1];
        this.velocityModules = velocityOverLifetimeModuleArray1;
        if (this.particleSystems == null)
        {
            throw new NullReferenceException();
        }
        ParticleSystem[] particleSystemArray2 = this.particleSystems;
        int num2 = 0;
        while (!(num2 >= particleSystemArray2.Length))
        {
            if (this.particleSystems == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num2)) >= unchecked((uint)(this.particleSystems.Length)))
            {
                ParticleSystem[] particleSystemArray3 = this.particleSystems;
                throw new IndexOutOfRangeException();
            }
            long num3 = unchecked((long)(int)(num2));
            ParticleSystem particleSystem1 = this.particleSystems[num3];
            if (particleSystem1 == null)
            {
                throw new NullReferenceException();
            }
            ParticleSystem.VelocityOverLifetimeModule[] velocityOverLifetimeModuleArray2 = this.velocityModules;
            ParticleSystem.VelocityOverLifetimeModule velocityOverLifetimeModule1 = (ParticleSystem.VelocityOverLifetimeModule)(particleSystem1.velocityOverLifetime);
            if (velocityOverLifetimeModuleArray2 == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num2)) >= unchecked((uint)(velocityOverLifetimeModuleArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            velocityOverLifetimeModuleArray2[unchecked((long)(int)(num2))] = velocityOverLifetimeModule1;
            if (this.particleSystems == null)
            {
                throw new NullReferenceException();
            }
            particleSystemArray2 = this.particleSystems;
            num2 += 1;
        }
        return;
        L_18052da94:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x52DAA0 VA: 0x18052DAA0
    public void Update()
    {
        Vector3 position = this.transform.position;
        Vector3 vector = (position - this.previousPos) / Time.deltaTime;
        float num = Mathf.Clamp01(Time.deltaTime * 20f);
        this.velocity = Vector3.Lerp(this.velocity, vector, num);
        for (int i = 0; i < this.velocityModules.Length; i++)
        {
            this.velocityModules[i].x = this.velocity.x;
            this.velocityModules[i].y = this.velocity.y;
            this.velocityModules[i].z = this.velocity.z;
        }
        this.previousPos = position;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public VelocityParticles() : base()
    {
        {} return;
    }
}
