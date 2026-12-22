// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4616

using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

using static __SharedBodyStubs;
[RequireComponent(typeof(MeshFilter))] 
public partial class AnimatedMesh : MonoBehaviour
{
    public AnimatedMeshScriptableObject AnimationSO; // 0x20
    [global::System.NonSerialized] public MeshFilter Filter; // 0x28
    public int Tick; // 0x30
    public int AnimationIndex; // 0x34
    public string AnimationName; // 0x38
    [global::System.NonSerialized] public List<Mesh> AnimationMeshes; // 0x40
    public bool paused; // 0x48
    [global::System.NonSerialized] public AnimatedMesh.AnimationEndEvent __field_OnAnimationEnd; // 0x50
    [global::System.NonSerialized] public float LastTickTime; // 0x58
    [global::System.NonSerialized] public float tickInterval; // 0x5c
    public bool testing; // 0x60
    public event AnimatedMesh.AnimationEndEvent OnAnimationEnd
    {
        // RVA: 0x331FB0 VA: 0x180331FB0
        add
        {
            AnimatedMesh.AnimationEndEvent animationEndEvent1 = this.__field_OnAnimationEnd;
            while (true)
            {
                AnimatedMesh.AnimationEndEvent animationEndEvent2;
                Delegate delegate1 = Delegate.Combine(animationEndEvent1, value);
                if (delegate1 == null)
                {
                    animationEndEvent2 = null;
                }
                else
                {
                    AnimatedMesh.AnimationEndEvent animationEndEvent = delegate1 as AnimatedMesh.AnimationEndEvent;
                    if (animationEndEvent == null)
                    {
                        break;
                    }
                    animationEndEvent2 = animationEndEvent;
                }
                AnimatedMesh.AnimationEndEvent animationEndEvent3 = Interlocked.CompareExchange(ref this.__field_OnAnimationEnd, animationEndEvent2, animationEndEvent1);
                if (animationEndEvent3 == animationEndEvent1)
                {
                    return;
                }
                animationEndEvent1 = animationEndEvent3;
            }
            throw new InvalidCastException();
        }
        // RVA: 0x332050 VA: 0x180332050
        remove
        {
            AnimatedMesh.AnimationEndEvent animationEndEvent1 = this.__field_OnAnimationEnd;
            while (true)
            {
                AnimatedMesh.AnimationEndEvent animationEndEvent2;
                Delegate delegate1 = Delegate.Remove(animationEndEvent1, value);
                if (delegate1 == null)
                {
                    animationEndEvent2 = null;
                }
                else
                {
                    AnimatedMesh.AnimationEndEvent animationEndEvent = delegate1 as AnimatedMesh.AnimationEndEvent;
                    if (animationEndEvent == null)
                    {
                        break;
                    }
                    animationEndEvent2 = animationEndEvent;
                }
                AnimatedMesh.AnimationEndEvent animationEndEvent3 = Interlocked.CompareExchange(ref this.__field_OnAnimationEnd, animationEndEvent2, animationEndEvent1);
                if (animationEndEvent3 == animationEndEvent1)
                {
                    return;
                }
                animationEndEvent1 = animationEndEvent3;
            }
            throw new InvalidCastException();
        }
    }
    // RVA: 0x331D70 VA: 0x180331D70
    public void SetAnimation(AnimatedMeshScriptableObject animation)
    {
        this.Tick = 1;
        this.AnimationIndex = 0;
        this.AnimationSO = animation;
        if (animation != null)
        {
            if (animation.Animations == null)
            {
                List<AnimatedMeshScriptableObject.Animation> list11 = animation.Animations;
            }
            else
            {
                AnimatedMeshScriptableObject.Animation animation1 = animation.Animations[0];
                this.AnimationMeshes = animation1.Meshes;
                string text1 = animation1.Name;
                List<Mesh> list12 = animation1.Meshes;
                if (this.AnimationMeshes == null)
                {
                    List<Mesh> list13 = this.AnimationMeshes;
                }
                else
                {
                    MeshFilter meshFilter1 = this.Filter;
                    Mesh mesh1 = this.AnimationMeshes[0];
                    if (meshFilter1 != null)
                    {
                        meshFilter1.mesh = mesh1;
                        if (this.AnimationSO == null)
                        {
                            var obj10 = this.AnimationSO;
                        }
                        else
                        {
                            this.paused = false;
                            this.tickInterval = (float)(this.AnimationSO.AnimationFPS);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x331C30 VA: 0x180331C30
    public void Awake()
    {
        MeshFilter meshFilter1 = (((Component)this)).GetComponent<MeshFilter>();
        this.Filter = meshFilter1;
        if (!this.testing)
        {
            return;
        }
        this.Tick = 1;
        this.AnimationIndex = 0;
        AnimatedMeshScriptableObject animatedMeshScriptableObject1 = this.AnimationSO;
        this.AnimationSO = animatedMeshScriptableObject1;
        if (animatedMeshScriptableObject1 != null)
        {
            if (animatedMeshScriptableObject1.Animations == null)
            {
                List<AnimatedMeshScriptableObject.Animation> list11 = animatedMeshScriptableObject1.Animations;
            }
            else
            {
                AnimatedMeshScriptableObject.Animation animation1 = animatedMeshScriptableObject1.Animations[0];
                this.AnimationMeshes = animation1.Meshes;
                string text1 = animation1.Name;
                List<Mesh> list12 = animation1.Meshes;
                if (this.AnimationMeshes == null)
                {
                    List<Mesh> list13 = this.AnimationMeshes;
                }
                else
                {
                    MeshFilter meshFilter2 = this.Filter;
                    Mesh mesh1 = this.AnimationMeshes[0];
                    if (meshFilter2 != null)
                    {
                        meshFilter2.mesh = mesh1;
                        if (this.AnimationSO == null)
                        {
                            var obj12 = this.AnimationSO;
                        }
                        else
                        {
                            float real1 = (float)(this.AnimationSO.AnimationFPS);
                            this.paused = false;
                            this.tickInterval = real1;
                            AnimatedMeshScriptableObject animatedMeshScriptableObject2 = this.AnimationSO;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x331D60 VA: 0x180331D60
    public void Pause()
    {
        this.paused = true;
    }
    // RVA: 0x331E60 VA: 0x180331E60
    public void UnPause()
    {
        this.paused = false;
    }
    // RVA: 0x331E70 VA: 0x180331E70
    public void Update()
    {
        if (this.AnimationMeshes == null)
        {
            return;
        }
        if (this.paused)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        float real2 = 1.0f / this.tickInterval + this.LastTickTime;
        if (((real1) >= (real2)) != false)
        {
            List<Mesh> list11;
            if (this.AnimationMeshes == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.AnimationIndex;
            MeshFilter meshFilter1 = this.Filter;
            Mesh mesh1 = this.AnimationMeshes[num1];
            if (meshFilter1 == null)
            {
                throw new NullReferenceException();
            }
            meshFilter1.mesh = mesh1;
            int num2 = this.AnimationIndex;
            this.AnimationIndex = num2 + 1;
            if (this.AnimationMeshes == null)
            {
                throw new NullReferenceException();
            }
            if (!(num2 + 1 < global::WebPort.Raw.L(this.AnimationMeshes)._size))
            {
                this.AnimationIndex = 0;
            }
            float real3 = MyTime.time;
            this.LastTickTime = real3;
        }
        this.Tick += 1;
    }
    // RVA: 0x331FA0 VA: 0x180331FA0
    public AnimatedMesh() : base()
    {
        this.Tick = 1;
        {} return;
    }

    public delegate void AnimationEndEvent(string Name);
}
