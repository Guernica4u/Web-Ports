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
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        PlayerMovement movement = player.playerMovement;
        if (movement == null) return;

        // pitch follows horizontal speed: target = clamp01(speed / 60) * 6 + 1
        float speedFactor = Mathf.Clamp01(movement.GetSpeedHorizontal() / 60f);
        this.currentPitch = Mathf.Lerp(this.currentPitch, speedFactor * 6f + 1f, Mathf.Clamp01(MyTime.deltaTime * 2f));

        // 0.6 Hz triangle wave over a 0.3 s period drives the hover-loop pitch
        float t = MyTime.time * 0.6f;
        t -= Mathf.Floor(t / 0.3f) * 0.3f;
        if (this.audioHoverLoop == null) return;
        this.audioHoverLoop.pitch = 0.15f - Mathf.Abs(t - 0.15f) + this.currentPitch;

        player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null) return;
        if (this.audioSpin == null) return;
        float target = !player.playerMovement.grounded && !player.playerMovement.IsCrouching() ? 0.09f : 0f;
        this.audioSpin.volume = Mathf.Lerp(this.audioSpin.volume, target, Mathf.Clamp01(MyTime.deltaTime * 7f));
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
        float sin = Mathf.Sin(MyTime.time * this.sinSpeed);
        float bob = (sin * 0.5f + 0.5f) * this.height;
        if (this.player == null) return;
        Transform t = this.player.transform;
        if (t == null) return;
        t.localPosition = this.defaultPos + Vector3.up * bob + Vector3.down * this.currentLandingOffset;
        this.landingOffset = Mathf.Lerp(this.landingOffset, 0f, Mathf.Clamp01(MyTime.deltaTime * this.landingResetSpeed));
        this.currentLandingOffset = Mathf.Lerp(this.currentLandingOffset, this.landingOffset, Mathf.Clamp01(MyTime.deltaTime * this.landingSpeed));
        this.LeanRotation();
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
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null) return;
        Vector3 velocity = player.playerMovement.GetVelocity();
        float fallSpeed = velocity.y - this.lastVelY;
        if (fallSpeed > this.minLandingSpeed || fallSpeed < -this.minLandingSpeed)
        {
            if (this.nextLandingReadyTime <= MyTime.time)
            {
                this.nextLandingReadyTime = MyTime.time + this.landingInterval;
                // only a hard landing (positive speed) squashes the character
                if (fallSpeed >= this.minLandingSpeed)
                {
                    float amount = Mathf.Clamp01((fallSpeed - this.minLandingSpeed) / (this.maxLandingSpeed - this.minLandingSpeed));
                    this.landingOffset = Mathf.Lerp(this.minLandingOffset, this.maxLandingOffset, amount);
                    this.currentPitch -= Mathf.Max(amount * 0.5f, 0.2f);
                }
            }
        }
        this.lastVelY = velocity.y;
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
