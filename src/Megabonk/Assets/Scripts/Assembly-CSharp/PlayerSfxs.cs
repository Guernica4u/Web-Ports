using System.Collections;
using System.Collections.Generic;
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
        Rigidbody rigidbody1;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if (MyTime.paused)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            rigidbody1 = null;
        }
        else
        {
            if (myPlayer1.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            var obj5 = myPlayer1.playerMovement;
            rigidbody1 = obj5.rb;
        }
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (rigidbody1 == null)
        {
            return;
        }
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
        if (this.sourceFlex == null)
        {
            throw new NullReferenceException();
        }
        this.sourceFlex.Play(0f, 1.0f); return;
    }
    // RVA: 0x50B7D0 VA: 0x18050B7D0
    public void StartGrind()
    {
        RandomSfx randomSfx1 = this.sourceGrindAction;
        AudioClip[] audioClipArray1 = new AudioClip[1];
        if (audioClipArray1 != null)
        {
            if (unchecked((uint)(audioClipArray1.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            audioClipArray1[0x0] = this.grindStart;
            if (randomSfx1 != null)
            {
                object obj7;
                randomSfx1.sounds = audioClipArray1;
                if (this.sourceGrindAction == null)
                {
                    obj7 = this.sourceGrindAction;
                }
                else
                {
                    this.sourceGrindAction.Play(0f, 1.0f);
                    if (this.sourceGrindLoop == null)
                    {
                        obj7 = this.sourceGrindLoop;
                    }
                    else
                    {
                        this.sourceGrindLoop.Play(0f, 1.0f);
                        if (this.grindFx == null)
                        {
                            obj7 = this.grindFx;
                        }
                        else
                        {
                            this.grindFx.SetActive(true); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50BA10 VA: 0x18050BA10
    public void StopGrind()
    {
        RandomSfx randomSfx1 = this.sourceGrindAction;
        AudioClip[] audioClipArray1 = new AudioClip[1];
        if (audioClipArray1 != null)
        {
            if (unchecked((uint)(audioClipArray1.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            audioClipArray1[0x0] = this.grindStop;
            if (randomSfx1 != null)
            {
                object obj7;
                randomSfx1.sounds = audioClipArray1;
                if (this.sourceGrindAction == null)
                {
                    obj7 = this.sourceGrindAction;
                }
                else
                {
                    this.sourceGrindAction.Play(0f, 1.0f);
                    if (this.sourceGrindLoop == null)
                    {
                        obj7 = this.sourceGrindLoop;
                    }
                    else
                    {
                        this.sourceGrindLoop.Stop();
                        if (this.grindFx == null)
                        {
                            obj7 = this.grindFx;
                        }
                        else
                        {
                            this.grindFx.SetActive(false); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50BAF0 VA: 0x18050BAF0
    public void UpdateSliding()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 == null)
        {
            return;
        }
        if (MyPlayer.Instance.inventory == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            goto L_18050bda8;
        }
        L_18050bda7:
        throw new NullReferenceException();
        L_18050bda8:
        if (MyPlayer.Instance.character != ECharacter.TonyMcZoom)
        {
            int num1;
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (!(myPlayer3.IsDead()))
            {
                goto L_18050bdaa;
            }
            if (this.slideLoop != null)
            {
                goto L_18050bdac;
            }
            var obj10 = this.slideLoop;
            throw new NullReferenceException();
            L_18050bdac:
            if (this.slideLoop.isPlaying)
            {
                goto L_18050bdae;
            }
            goto L_18050bdaf;
            L_18050bdae:
            L_18050bd95:
            if (this.slideLoop == null)
            {
                throw new NullReferenceException();
            }
            this.slideLoop.Stop();
            L_18050bdaf:
            goto L_18050bdab;
            L_18050bdaa:
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            EMovementState eMovementState1 = myPlayer4.playerMovement.GetMovementState();
            if ((unchecked((sbyte)(unchecked((int)(eMovementState1)))) & 8) != 0)
            {
                MyPlayer myPlayer5 = MyPlayer.Instance;
                if (myPlayer5 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer5.playerMovement == null)
                {
                    throw new NullReferenceException();
                }
                EMovementState eMovementState2 = myPlayer5.playerMovement.GetMovementState();
                num1 = ~unchecked((int)((uint)(unchecked((int)(eMovementState2))) >> (int)(4))) & 1;
            }
            else
            {
                num1 = 0;
            }
            float real1 = unchecked((sbyte)(num1)) == 0 ? 0f : 0.35f;
            if (this.slideLoop == null)
            {
                throw new NullReferenceException();
            }
            AudioSource audioSource1 = this.slideLoop;
            float real2 = this.slideLoop.volume;
            float real3 = Time.deltaTime;
            float real4 = (0f > real3 * 12.0f) == true ? 0f : ((real3 * 12.0f) > (1.0f)) == false ? real3 * 12.0f : 1.0f;
            audioSource1.volume = (real1 - real2) * real4 + real2;
            if (this.slideLoop == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((sbyte)(num1)) == 0)
            {
                float real5 = this.slideLoop.volume;
                if (((0.05f) >= (real5)) != false)
                {
                    if (this.slideLoop == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.slideLoop.volume = 0f;
                    goto L_18050bd95;
                }
            }
            else if (this.slideLoop.isPlaying)
            {
            }
            else
            {
                if (this.slideStart == null)
                {
                    throw new NullReferenceException();
                }
                this.slideStart.Play(0f, 1.0f);
                if (this.slideLoop == null)
                {
                    throw new NullReferenceException();
                }
                this.slideLoop.Play();
            }
            L_18050bdab: ;
        }
    }
    // RVA: 0x50BDB0 VA: 0x18050BDB0
    public void UpdateWind()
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
            if (myPlayer2.playerMovement == null)
            {
                PlayerMovement playerMovement1 = myPlayer2.playerMovement;
            }
            else
            {
                object obj15;
                object obj16;
                Vector3 vector31 = myPlayer2.playerMovement.GetVelocity();
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real4 = (double)(real2 * real2 + real3 * real3 + real1 * real1);
                double real5 = (0f > real4) == true ? Math.Sqrt(real4) : Math.Sqrt(real4);
                float real6 = (float)(real5) - this.minSpeed;
                float real7;
                if ((0f > real6) == true)
                {
                    real7 = 0f;
                }
                else if (((real6) > (this.maxSpeed)) == false)
                {
                    obj15 = this.maxSpeed;
                    real7 = real6;
                }
                else
                {
                    obj15 = this.maxSpeed;
                    real7 = this.maxSpeed;
                }
                float real8 = this.avgSpeed;
                float real9 = Time.deltaTime;
                float real10 = (0f > real9 * 4.0f) == true ? 0f : ((real9 * 4.0f) > (1.0f)) == false ? real9 * 4.0f : 1.0f;
                float real11 = (real7 - real8) * real10 + real8;
                this.avgSpeed = real11;
                if (this.windAudio == null)
                {
                    obj16 = this.windAudio;
                    float real12 = real11 / this.maxSpeed;
                }
                else
                {
                    float real13 = real11 / this.maxSpeed;
                    this.windAudio.volume = real11 / this.maxSpeed * this.maxVolume;
                    if (this.windAudio == null)
                    {
                        obj16 = this.windAudio;
                    }
                    else
                    {
                        float real14 = real13 * this.maxPitch + 1.0f;
                        this.windAudio.pitch = real13 * this.maxPitch + 1.0f;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x50B760 VA: 0x18050B760
    public void OnPause(bool pause)
    {
        RandomSfx randomSfx1;
        object obj2;
        if (this.sourceGrindLoop == null)
        {
            randomSfx1 = this.sourceGrindLoop;
        }
        else if (pause)
        {
            if (this.sourceGrindLoop.s == null)
            {
                randomSfx1 = this.sourceGrindLoop;
                obj2 = this.sourceGrindLoop.s;
            }
            else
            {
                this.sourceGrindLoop.s.Pause();
                if (this.windAudio == null)
                {
                    obj2 = this.windAudio;
                }
                else
                {
                    this.windAudio.Pause(); return;
                }
            }
        }
        else
        {
            if (this.sourceGrindLoop.s == null)
            {
                randomSfx1 = this.sourceGrindLoop;
                obj2 = this.sourceGrindLoop.s;
            }
            else
            {
                this.sourceGrindLoop.s.UnPause();
                if (this.windAudio == null)
                {
                    obj2 = this.windAudio;
                }
                else
                {
                    this.windAudio.UnPause(); return;
                }
            }
        }
        throw new NullReferenceException();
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
