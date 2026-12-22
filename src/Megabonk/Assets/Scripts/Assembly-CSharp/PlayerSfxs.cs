using System.Collections.Generic;
using UnityEngine.Audio;
using System.Collections;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4849

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Movement;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PlayerSfxs : MonoBehaviour
{
    public static PlayerSfxs Instance; // static @0x0
    public RandomSfx sourceEvade; // 0x20
    public RandomSfx sourceFlex; // 0x28
    public RandomSfx slideStart; // 0x30
    public AudioSource slideLoop; // 0x38
    public AudioClip evade; // 0x40
    public AudioClip evadePhantom; // 0x48
    public AudioSource windAudio; // 0x50
    [global::System.NonSerialized] public float maxVolume; // 0x58
    [global::System.NonSerialized] public float maxPitch; // 0x5c
    [global::System.NonSerialized] public float minSpeed; // 0x60
    [global::System.NonSerialized] public float maxSpeed; // 0x64
    public GameObject grindFx; // 0x68
    public RandomSfx sourceGrindAction; // 0x70
    public RandomSfx sourceGrindLoop; // 0x78
    public AudioClip grindStart; // 0x80
    public AudioClip grindStop; // 0x88
    [global::System.NonSerialized] public float avgSpeed; // 0x90
    [global::System.NonSerialized] public bool wasPlayingGrind; // 0x94
    // RVA: 0x50B8C0 VA: 0x18050B8C0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x50B610 VA: 0x18050B610
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
    }
    // RVA: 0x50BFF0 VA: 0x18050BFF0
    public void Update()
    {
        if (MyTime.paused) return;
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null || player.playerMovement.rb == null) return;
        this.UpdateSliding();
        this.UpdateWind();
    }
    // RVA: 0x50B500 VA: 0x18050B500
    public void Evade(bool phantom)
    {
        this.sourceEvade.sounds = new AudioClip[] { phantom ? this.evadePhantom : this.evade };
        this.sourceEvade.Play(0f, 1f);
    }
    // RVA: 0x50B5E0 VA: 0x18050B5E0
    public void Flex()
    {
        if (this.sourceFlex != null) this.sourceFlex.Play(0f, 1f);
    }
    // RVA: 0x50B7D0 VA: 0x18050B7D0
    public void StartGrind()
    {
        if (this.sourceGrindAction != null)
        {
            this.sourceGrindAction.sounds = new AudioClip[] { this.grindStart };
            this.sourceGrindAction.Play(0f, 1f);
        }
        if (this.sourceGrindLoop != null) this.sourceGrindLoop.Play(0f, 1f);
        if (this.grindFx != null) this.grindFx.SetActive(true);
    }
    // RVA: 0x50BA10 VA: 0x18050BA10
    public void StopGrind()
    {
        if (this.sourceGrindAction != null)
        {
            this.sourceGrindAction.sounds = new AudioClip[] { this.grindStop };
            this.sourceGrindAction.Play(0f, 1f);
        }
        if (this.sourceGrindLoop != null) this.sourceGrindLoop.Stop();
        if (this.grindFx != null) this.grindFx.SetActive(false);
    }
    // RVA: 0x50BAF0 VA: 0x18050BAF0
    public void UpdateSliding()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.inventory == null) return;
        if (player.character == ECharacter.TonyMcZoom) return;

        if (player.IsDead())
        {
            if (this.slideLoop != null && this.slideLoop.isPlaying) this.slideLoop.Stop();
            return;
        }

        if (player.playerMovement == null) return;
        int state = (int)player.playerMovement.GetMovementState();
        // sliding = bit 8 set and bit 4 clear (recovered bit test, 0x50BC65..0x50BC6A)
        int sliding = (state & 8) != 0 ? (~(state >> 4) & 1) : 0;
        float target = sliding == 0 ? 0f : 0.35f; // 0.35f from 0x50BC74

        if (this.slideLoop == null) return;
        this.slideLoop.volume = Mathf.Lerp(this.slideLoop.volume, target, Mathf.Clamp01(Time.deltaTime * 12f)); // 12f from 0x50BCAE
        if (sliding == 0)
        {
            if (0.05f >= this.slideLoop.volume) // 0.05f from 0x50BD5E
            {
                this.slideLoop.volume = 0f;
                this.slideLoop.Stop();
            }
        }
        else if (!this.slideLoop.isPlaying)
        {
            if (this.slideStart != null) this.slideStart.Play(0f, 1f);
            this.slideLoop.Play();
        }
    }
    // RVA: 0x50BDB0 VA: 0x18050BDB0
    public void UpdateWind()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        if (player.playerMovement == null || this.windAudio == null) return;

        Vector3 velocity = player.playerMovement.GetVelocity();
        float speed = (float)Math.Sqrt(velocity.x * velocity.x + velocity.y * velocity.y + velocity.z * velocity.z);
        float over = speed - this.minSpeed;
        float target = over < 0f ? 0f : (over > this.maxSpeed ? this.maxSpeed : over);
        this.avgSpeed = Mathf.Lerp(this.avgSpeed, target, Mathf.Clamp01(Time.deltaTime * 4f)); // 4f from 0x50BF4E

        float ratio = this.avgSpeed / this.maxSpeed;
        this.windAudio.volume = ratio * this.maxVolume;
        this.windAudio.pitch = ratio * this.maxPitch + 1f;
    }
    // RVA: 0x50B760 VA: 0x18050B760
    public void OnPause(bool pause)
    {
        if (this.sourceGrindLoop != null && this.sourceGrindLoop.s != null)
        {
            if (pause) this.sourceGrindLoop.s.Pause();
            else this.sourceGrindLoop.s.UnPause();
        }
        if (this.windAudio != null)
        {
            if (pause) this.windAudio.Pause();
            else this.windAudio.UnPause();
        }
    }
    // RVA: 0x50C0F0 VA: 0x18050C0F0
    public PlayerSfxs() : base()
    {
        this.maxVolume = 0.32f;
        this.maxPitch = 1.8f;
        this.minSpeed = 7.0f;
        this.maxSpeed = 55.0f;
        {} return;
    }
}
