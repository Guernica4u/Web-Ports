// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4642

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AmbienceController : MonoBehaviour
{
    public AudioClip dungeonAmbience; // 0x20
    public AudioSource audioSource; // 0x28
    // RVA: 0x34B520 VA: 0x18034B520
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 != null)
        {
            object obj2;
            if (this.audioSource == null)
            {
                obj2 = this.audioSource;
            }
            else
            {
                this.audioSource.clip = mapData1.ambience;
                if (this.audioSource == null)
                {
                    obj2 = this.audioSource;
                }
                else
                {
                    object obj6;
                    this.audioSource.Play();
                    GameManager gameManager1 = GameManager.Instance;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(gameManager1 != null))
                    {
                        return;
                    }
                    if (GameManager.Instance == null)
                    {
                        obj6 = GameManager.Instance;
                    }
                    else
                    {
                        if (!(GameManager.Instance.__field_isCrypt))
                        {
                            var obj7 = GameManager.Instance;
                            return;
                        }
                        if (this.audioSource == null)
                        {
                            obj6 = GameManager.Instance;
                            obj2 = this.audioSource;
                        }
                        else
                        {
                            this.audioSource.clip = this.dungeonAmbience;
                            if (this.audioSource == null)
                            {
                                obj2 = this.audioSource;
                            }
                            else
                            {
                                this.audioSource.Play(); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34AFF0 VA: 0x18034AFF0
    public void Awake()
    {
        Action action1 = GameManager.A_DungeonStarted;
        Action action2 = new Action(this.OnDungeonStarted);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonStarted = null;
        }
        Action action4 = GameManager.A_DungeonEnded;
        Action action5 = new Action(this.OnDungeonEnded);
        Delegate delegate2 = Delegate.Combine(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x34B200 VA: 0x18034B200
    public void OnDestroy()
    {
        Action action1 = GameManager.A_DungeonStarted;
        Action action2 = new Action(this.OnDungeonStarted);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonStarted = null;
        }
        Action action4 = GameManager.A_DungeonEnded;
        Action action5 = new Action(this.OnDungeonEnded);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x34B4E0 VA: 0x18034B4E0
    public void OnDungeonStarted()
    {
        AudioSource audioSource1;
        if (this.audioSource == null)
        {
            audioSource1 = this.audioSource;
        }
        else
        {
            this.audioSource.clip = this.dungeonAmbience;
            if (this.audioSource == null)
            {
                audioSource1 = this.audioSource;
            }
            else
            {
                this.audioSource.Play(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x34B410 VA: 0x18034B410
    public void OnDungeonEnded()
    {
        AudioSource audioSource1 = this.audioSource;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 != null)
        {
            if (audioSource1 != null)
            {
                audioSource1.clip = mapData1.ambience;
                if (this.audioSource == null)
                {
                    AudioSource audioSource2 = this.audioSource;
                }
                else
                {
                    this.audioSource.Play(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AmbienceController() : base()
    {
        {} return;
    }
}
