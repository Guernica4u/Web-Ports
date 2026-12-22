using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4731

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DesertStorm : MonoBehaviour
{
    public MeshRenderer fogOfWarRenderer; // 0x20
    [global::System.NonSerialized] public Material fogOfWarMaterial; // 0x28
    public ParticleSystem[] stormParticles; // 0x30
    public AudioSource audio; // 0x38
    [global::System.NonSerialized] public float fadeOverTime; // 0x40
    [global::System.NonSerialized] public float fadeTime; // 0x44
    [global::System.NonSerialized] public bool isStorm; // 0x48
    [global::System.NonSerialized] public float audioVolume; // 0x4c
    [global::System.NonSerialized] public float oldFogValue; // 0x50
    [global::System.NonSerialized] public Color oldFogColor; // 0x54
    [global::System.NonSerialized] public Color stormColor; // 0x64
    [global::System.NonSerialized] public float stormFogIntensity; // 0x74
    // RVA: 0x48CE70 VA: 0x18048CE70
    public void TryInit()
    {
        object obj4;
        Material material1 = this.fogOfWarMaterial;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (material1 != null)
        {
            return;
        }
        if (this.fogOfWarRenderer == null)
        {
            obj4 = this.fogOfWarRenderer;
        }
        else
        {
            Material material2 = (Material)(((Renderer)(object)(this.fogOfWarRenderer)).material);
            this.fogOfWarMaterial = material2;
            if (this.audio == null)
            {
                obj4 = this.audio;
            }
            else
            {
                float real1 = this.audio.volume;
                this.audioVolume = real1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48CC00 VA: 0x18048CC00
    public void FadeIn()
    {
        if (this.fogOfWarMaterial == null)
        {
            this.fogOfWarMaterial = this.fogOfWarRenderer.material;
            this.audioVolume = this.audio.volume;
        }
        this.gameObject.SetActive(true);
        this.isStorm = true;
        this.fogOfWarRenderer.enabled = true;
        this.oldFogValue = RenderSettings.fogDensity;
        Color fogColor = RenderSettings.fogColor;
        this.oldFogColor = fogColor;
        this.fadeTime = 0f;
        this.stormColor = new Color(
            Mathf.Lerp(fogColor.r, 0f, 0.65f),
            Mathf.Lerp(fogColor.g, 0f, 0.65f),
            Mathf.Lerp(fogColor.b, 0f, 0.65f),
            Mathf.Lerp(fogColor.a, 1f, 0.65f));
        this.audio.volume = 0f;
        this.audio.Play();
        foreach (ParticleSystem particleSystem in this.stormParticles)
        {
            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.enabled = true;
        }
    }
    // RVA: 0x48CDF0 VA: 0x18048CDF0
    public void FadeOut()
    {
        this.fadeTime = 0f;
        this.isStorm = false;
        foreach (ParticleSystem particleSystem in this.stormParticles)
        {
            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.enabled = false;
        }
    }
    // RVA: 0x48CF10 VA: 0x18048CF10
    public void Update()
    {
        Transform transform1 = this.transform;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform2 = myPlayer1.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.position;
                if (transform1 == null)
                {
                    var obj13 = vector31.z;
                    var obj14 = vector31.y;
                    var obj15 = vector31.x;
                }
                else
                {
                    float real7;
                    float real11;
                    object obj17;
                    float real1 = vector31.z;
                    float real2 = vector31.z;
                    float real3 = vector31.y;
                    float real4 = vector31.x;
                    float real5 = vector31.x;
                    float real6 = vector31.y;
                    transform1.position = new Vector3 { x = real4, y = real3, z = real2 };
                    if (((this.fadeOverTime) > (this.fadeTime)) == false)
                    {
                        real7 = this.fadeOverTime;
                        return;
                    }
                    float real8 = this.fadeTime;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real9 = real8 + MyTime.deltaTime;
                    float real10;
                    if ((0f > real9) == true)
                    {
                        real10 = 0f;
                    }
                    else if (((real9) > (this.fadeOverTime)) == false)
                    {
                        real11 = this.fadeOverTime;
                        real10 = real9;
                    }
                    else
                    {
                        real11 = this.fadeOverTime;
                        real10 = this.fadeOverTime;
                    }
                    bool flag1 = this.isStorm;
                    this.fadeTime = real10;
                    float real12 = flag1 ? real10 / this.fadeOverTime : 1.0f - real10 / this.fadeOverTime;
                    if (this.fogOfWarMaterial == null)
                    {
                        obj17 = this.fogOfWarMaterial;
                        float real13 = real10 / this.fadeOverTime;
                    }
                    else
                    {
                        float real15 = real10 / this.fadeOverTime;
                        this.fogOfWarMaterial.SetColor("_Color", new Color { r = 1.0f, g = 1.0f, b = 1.0f, a = real12 });
                        if (this.audio == null)
                        {
                            obj17 = this.audio;
                        }
                        else
                        {
                            float real19;
                            float real20;
                            float real21;
                            float real22;
                            float real23;
                            float real24;
                            float real16 = this.isStorm ? real15 : 1.0f - real15;
                            this.audio.volume = real16 * this.audioVolume;
                            bool flag2 = this.isStorm;
                            float real25;
                            if (flag2)
                            {
                                float real17 = (0f > real15) == true ? 0f : (real15 > 1.0f) == true ? 1.0f : real15;
                                RenderSettings.fogDensity = (this.stormFogIntensity - this.oldFogValue) * real17 + this.oldFogValue;
                                float real18 = (0f > real15) == true ? 0f : ((real15) > (1.0f)) == false ? real15 : 1.0f;
                                real19 = this.stormColor.r;
                                real20 = this.stormColor.g;
                                real21 = (this.stormColor.b - this.oldFogColor.b) * real18 + this.oldFogColor.b;
                                real22 = (this.stormColor.a - this.oldFogColor.a) * real18 + this.oldFogColor.a;
                                real23 = this.oldFogColor.r;
                                real24 = this.oldFogColor.g;
                                real25 = real18;
                            }
                            else
                            {
                                float real26 = (0f > real15) == true ? 0f : (real15 > 1.0f) == true ? 1.0f : real15;
                                RenderSettings.fogDensity = (this.oldFogValue - this.stormFogIntensity) * real26 + this.stormFogIntensity;
                                float real27 = (0f > real15) == true ? 0f : ((real15) > (1.0f)) == false ? real15 : 1.0f;
                                real19 = this.oldFogColor.r;
                                real20 = this.oldFogColor.g;
                                real21 = (this.oldFogColor.b - this.stormColor.b) * real27 + this.stormColor.b;
                                real22 = (this.oldFogColor.a - this.stormColor.a) * real27 + this.stormColor.a;
                                real23 = this.stormColor.r;
                                real24 = this.stormColor.g;
                                real25 = real27;
                            }
                            float real28 = (real19 - real23) * real25 + real23;
                            float real29 = (real20 - real24) * real25 + real24;
                            RenderSettings.fogColor = new Color { r = real28, g = real29, b = real21, a = real22 };
                            if (((this.fadeTime) >= (this.fadeOverTime)) == false)
                            {
                                real7 = this.fadeTime;
                                return;
                            }
                            if (this.isStorm)
                            {
                                real7 = this.fadeTime;
                                return;
                            }
                            GameObject gameObject1 = this.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(false);
                                if (this.audio == null)
                                {
                                    obj17 = this.audio;
                                }
                                else
                                {
                                    this.audio.Stop();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48D280 VA: 0x18048D280
    public DesertStorm() : base()
    {
        this.fadeOverTime = 3.0f;
        this.stormFogIntensity = 0.03f;
        {} return;
    }
}
