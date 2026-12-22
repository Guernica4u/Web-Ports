using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Game.Combat.ConstantAttacks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4678

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class HoverAnimations : MonoBehaviour
{
    public Transform player; // 0x20
    public AudioSource audioHoverLoop; // 0x28
    public AudioSource audioSpin; // 0x30
    public Animator animator; // 0x38
    [global::System.NonSerialized] public Vector3 defaultPos; // 0x40
    [global::System.NonSerialized] public Vector3 defaultRotation; // 0x4c
    [global::System.NonSerialized] public float currentPitch; // 0x58
    [global::System.NonSerialized] public float nextLandingReadyTime; // 0x5c
    [global::System.NonSerialized] public float landingInterval; // 0x60
    [global::System.NonSerialized] public float minLandingSpeed; // 0x64
    [global::System.NonSerialized] public float maxLandingSpeed; // 0x68
    public float sinSpeed; // 0x6c
    public float height; // 0x70
    [global::System.NonSerialized] public float currentLandingOffset; // 0x74
    [global::System.NonSerialized] public float landingOffset; // 0x78
    [global::System.NonSerialized] public float minLandingOffset; // 0x7c
    [global::System.NonSerialized] public float maxLandingOffset; // 0x80
    public float landingResetSpeed; // 0x84
    public float landingSpeed; // 0x88
    [global::System.NonSerialized] public float lastVelY; // 0x8c
    [global::System.NonSerialized] public float currentLean; // 0x90
    [global::System.NonSerialized] public float targetLean; // 0x94
    public float maxLeanAngle; // 0x98
    public float leanSpeed; // 0x9c
    public float maxSpeedForLean; // 0xa0
    [global::System.NonSerialized] public float newLean; // 0xa4
    // RVA: 0x3561D0 VA: 0x1803561D0
    public void Start()
    {
        this.defaultPos = this.player.localPosition;
        this.defaultRotation = this.player.localRotation.eulerAngles;
    }
    // RVA: 0x3562A0 VA: 0x1803562A0
    public void Update()
    {
        object obj13;
        object obj20;
        AudioSource audioSource3;
        float real16;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            goto L_180356665;
        }
        L_180356664:
        throw new NullReferenceException();
        L_180356665:
        if (myPlayer2.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        float real1 = myPlayer2.playerMovement.GetSpeedHorizontal();
        float real2 = (0f > real1 / 60.0f) == true ? 0f : ((real1 / 60.0f) > (1.0f)) == false ? real1 / 60.0f : 1.0f;
        float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
        float real4;
        if (1 != 0)
        {
            real4 = this.currentPitch;
        }
        else
        {
            float real5 = this.currentPitch;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            real4 = real5;
        }
        float real6 = MyTime.deltaTime + MyTime.deltaTime;
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        float real8 = (real3 * 6.0f + 1.0f - real4) * real7 + real4;
        this.currentPitch = real8;
        AudioSource audioSource1 = this.audioHoverLoop;
        float real9 = MyTime.time * 0.6f;
        float real10 = Mathf.Floor(MyTime.time * 0.6f / 0.3f);
        float real11 = (0f > real9 - real10 * 0.3f) == true ? 0f : ((real9 - real10 * 0.3f) > (0.3f)) == false ? real9 - real10 * 0.3f : 0.3f;
        if (audioSource1 == null)
        {
            throw new NullReferenceException();
        }
        float real12 = global::WebPort.Raw.Abs(real11 - 0.15f);
        audioSource1.pitch = 0.15f - (global::WebPort.Raw.Abs(real11 - 0.15f)) + real8;
        MyPlayer myPlayer3 = MyPlayer.Instance;
        if (myPlayer3 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.playerMovement.grounded)
        {
            goto L_180356667;
        }
        MyPlayer myPlayer4 = MyPlayer.Instance;
        if (myPlayer4 != null)
        {
            goto L_180356669;
        }
        throw new NullReferenceException();
        L_180356669:
        if (myPlayer4.playerMovement != null)
        {
            goto L_18035666b;
        }
        obj13 = myPlayer4.playerMovement;
        throw new NullReferenceException();
        L_18035666b:
        bool flag2 = myPlayer4.playerMovement.IsCrouching();
        bool flag3 = !(flag2);
        if ((flag3) == false)
        {
            goto L_18035666d;
        }
        if (this.audioSpin == null)
        {
            throw new NullReferenceException();
        }
        AudioSource audioSource2 = this.audioSpin;
        float real13 = this.audioSpin.volume;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real14 = MyTime.deltaTime * 7.0f;
        float real15 = (0f > real14) == true ? 0f : ((real14) > (1.0f)) == false ? real14 : 1.0f;
        audioSource3 = audioSource2;
        real16 = (0.09f - real13) * real15 + real13;
        goto L_18035666e;
        L_18035666d:
        L_18035655a:
        if (this.audioSpin == null)
        {
            throw new NullReferenceException();
        }
        AudioSource audioSource4 = this.audioSpin;
        float real17 = this.audioSpin.volume;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real18 = MyTime.deltaTime * 7.0f;
        float real19 = (0f > real18) == true ? 0f : ((real18) > (1.0f)) == false ? real18 : 1.0f;
        audioSource3 = audioSource4;
        real16 = (0f - real17) * real19 + real17;
        L_18035666e:
        audioSource3.volume = real16;
        return;
        goto L_180356668;
        L_180356667:
        var obj24 = myPlayer3.playerMovement;
        goto L_18035655a;
        L_180356668: ;
    }
    // RVA: 0x3560B0 VA: 0x1803560B0
    public void OnLanded(float speed)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = this.nextLandingReadyTime;
        if ((real1 > MyTime.time) != true)
        {
            this.nextLandingReadyTime = MyTime.time + this.landingInterval;
            if ((this.minLandingSpeed > speed) == true)
            {
                float real2 = this.minLandingSpeed;
            }
            else
            {
                float real3 = (speed - this.minLandingSpeed) / (this.maxLandingSpeed - this.minLandingSpeed);
                float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                float real5 = (0f > real4) == true ? 0f : (real4 > 1.0f) == true ? 1.0f : real4;
                float real6 = (this.maxLandingOffset - this.minLandingOffset) * real5 + this.minLandingOffset;
                this.landingOffset = real6;
                float real7 = this.currentPitch - (real4 * 0.5f > 0.2f ? real4 * 0.5f : 0.2f);
                this.currentPitch = real7;
                float real8 = this.minLandingOffset;
            }
        }
    }
    // RVA: 0x355B70 VA: 0x180355B70
    public void LateUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = Mathf.Sin(MyTime.time * this.sinSpeed);
        if (this.player == null)
        {
            Transform transform1 = this.player;
        }
        else
        {
            float real2 = (real1 * 0.5f + 0.5f) * this.height;
            Transform transform2 = this.player.transform;
            float real3 = real2 * Vector3.up.z + this.defaultPos.z;
            Vector3 vector31 = Vector3.down;
            float real4 = this.currentLandingOffset;
            float real6 = real4 * Vector3.down.y + (real2 * Vector3.up.y + this.defaultPos.y);
            float real7 = real4 * Vector3.down.z + (real2 * Vector3.up.z + this.defaultPos.z);
            float real8 = (this.currentLandingOffset * vector31).x + ((real2 * Vector3.up).x + this.defaultPos.x);
            if (transform2 == null)
            {
                float real9 = Vector3.down.y;
                float real10 = Vector3.down.x;
            }
            else
            {
                float real13 = real2 * Vector3.up.z + this.defaultPos.z;
                transform2.localPosition = new Vector3 { x = real8, y = real6, z = real7 };
                float real14 = MyTime.deltaTime * this.landingResetSpeed;
                float real15 = (0f > real14) == true ? 0f : ((real14) > (1.0f)) == false ? real14 : 1.0f;
                float real16 = (0f - this.landingOffset) * real15 + this.landingOffset;
                float real17 = this.currentLandingOffset;
                this.landingOffset = real16;
                float real18 = MyTime.deltaTime * this.landingSpeed;
                float real19 = (0f > real18) == true ? 0f : ((real18) > (1.0f)) == false ? real18 : 1.0f;
                float real20 = (real16 - this.currentLandingOffset) * real19 + real17;
                this.currentLandingOffset = real20;
                this.LeanRotation(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x355DE0 VA: 0x180355DE0
    public void LeanRotation()
    {
        MyPlayer myPlayer = MyPlayer.Instance;
        if (myPlayer == null) return;
        Vector3 velocity = myPlayer.playerMovement.GetVelocity();
        Vector3 vector = new Vector3(velocity.x, 0f, velocity.z);
        float magnitude = vector.magnitude;
        if (magnitude < 0.01f)
        {
            this.targetLean = 0f;
        }
        else
        {
            Vector3 vector2 = this.player.InverseTransformDirection(vector.normalized);
            this.targetLean = vector2.x * this.maxLeanAngle * Mathf.Clamp01(magnitude / this.maxSpeedForLean);
        }
        this.currentLean = Mathf.Lerp(this.currentLean, this.targetLean, Mathf.Clamp01(MyTime.deltaTime * this.leanSpeed));
        this.player.localRotation = Quaternion.Euler(this.defaultRotation.x, this.defaultRotation.y, this.currentLean + this.defaultRotation.z);
    }
    // RVA: 0x355900 VA: 0x180355900
    public void FixedUpdate()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            PlayerMovement playerMovement1;
            if (myPlayer2.playerMovement == null)
            {
                playerMovement1 = myPlayer2.playerMovement;
            }
            else
            {
                float real6;
                Vector3 vector31 = myPlayer2.playerMovement.GetVelocity();
                if ((vector31.y - this.lastVelY > this.minLandingSpeed) == true)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    float real4 = vector31.y - this.lastVelY;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real5 = this.nextLandingReadyTime;
                    if ((real5 > MyTime.time) != true)
                    {
                        this.nextLandingReadyTime = MyTime.time + this.landingInterval;
                        if ((this.minLandingSpeed > real4) == true)
                        {
                            real6 = this.minLandingSpeed;
                        }
                        else
                        {
                            float real7 = (real4 - this.minLandingSpeed) / (this.maxLandingSpeed - this.minLandingSpeed);
                            float real8 = (0f > real7) == true ? 0f : ((real7) > (1.0f)) == false ? real7 : 1.0f;
                            float real9 = (0f > real8) == true ? 0f : (real8 > 1.0f) == true ? 1.0f : real8;
                            float real10 = (this.maxLandingOffset - this.minLandingOffset) * real9 + this.minLandingOffset;
                            float real11 = (real8 * 0.5f > 0.2f ? real8 * 0.5f : 0.2f);
                            this.landingOffset = real10;
                            float real12 = this.currentPitch - real11;
                            this.currentPitch = real12;
                            float real13 = this.minLandingOffset;
                        }
                    }
                }
                else
                {
                    float real14 = (-(this.minLandingSpeed));
                    if (((real14) > (vector31.y - this.lastVelY)) == false)
                    {
                        float real15 = vector31.z;
                        float real16 = vector31.y;
                        float real17 = vector31.x;
                        float real18 = vector31.y - this.lastVelY;
                    }
                    else
                    {
                        float real19 = vector31.z;
                        float real20 = vector31.y;
                        float real21 = vector31.x;
                        float real22 = vector31.y - this.lastVelY;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real23 = this.nextLandingReadyTime;
                        if ((real23 > MyTime.time) != true)
                        {
                            this.nextLandingReadyTime = MyTime.time + this.landingInterval;
                            if ((this.minLandingSpeed > real22) == true)
                            {
                                real6 = this.minLandingSpeed;
                            }
                            else
                            {
                                float real24 = (real22 - this.minLandingSpeed) / (this.maxLandingSpeed - this.minLandingSpeed);
                                float real25 = (0f > real24) == true ? 0f : ((real24) > (1.0f)) == false ? real24 : 1.0f;
                                float real26 = (0f > real25) == true ? 0f : (real25 > 1.0f) == true ? 1.0f : real25;
                                float real27 = (this.maxLandingOffset - this.minLandingOffset) * real26 + this.minLandingOffset;
                                float real28 = (real25 * 0.5f > 0.2f ? real25 * 0.5f : 0.2f);
                                this.landingOffset = real27;
                                float real29 = this.currentPitch - real28;
                                this.currentPitch = real29;
                                float real30 = this.minLandingOffset;
                            }
                        }
                    }
                }
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    if (myPlayer3.playerMovement == null)
                    {
                        playerMovement1 = myPlayer3.playerMovement;
                    }
                    else
                    {
                        vector31 = myPlayer3.playerMovement.GetVelocity();
                        this.lastVelY = vector31.y;
                        float real31 = vector31.z;
                        float real32 = vector31.y;
                        float real33 = vector31.x;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x356670 VA: 0x180356670
    public HoverAnimations() : base()
    {
        this.landingInterval = 0.25f;
        this.minLandingSpeed = 4.0f;
        this.maxLandingSpeed = 20.0f;
        this.sinSpeed = 5.0f;
        this.height = 0.5f;
        this.minLandingOffset = 1.0f;
        this.maxLandingOffset = 2.3f;
        this.landingResetSpeed = 5.0f;
        this.landingSpeed = 8.0f;
        this.maxLeanAngle = 25.0f;
        this.leanSpeed = 5.0f;
        this.maxSpeedForLean = 40.0f;
        {} return;
    }
}
