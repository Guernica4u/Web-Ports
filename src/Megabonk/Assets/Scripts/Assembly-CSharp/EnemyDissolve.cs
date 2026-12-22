// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4619

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class EnemyDissolve : MonoBehaviour
{
    public Material dissolveMaterial; // 0x20
    [global::System.NonSerialized] public float dissolveDuration; // 0x28
    [global::System.NonSerialized] public float dissolveAmount; // 0x2c
    [global::System.NonSerialized] public float displaceAmount; // 0x30
    [global::System.NonSerialized] public float displaceTarget; // 0x34
    [global::System.NonSerialized] public bool isDissolving; // 0x38
    public Renderer enemyRenderer; // 0x40
    [global::System.NonSerialized] public MaterialPropertyBlock mpb; // 0x48
    public Enemy enemy; // 0x50
    public Action A_DissolveFinished; // 0x58
    // RVA: 0x334520 VA: 0x180334520
    public void Update()
    {
        unsafe
        {
            object obj3;
            if (!this.isDissolving)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            float real1;
            if (1 != 0)
            {
                real1 = this.dissolveAmount;
            }
            else
            {
                float real2 = this.dissolveAmount;
                real1 = real2;
            }
            float real3 = MyTime.deltaTime / this.dissolveDuration + real1;
            this.dissolveAmount = real3;
            if (this.mpb == null)
            {
                obj3 = this.mpb;
            }
            else
            {
                this.mpb.SetFloat("_DissolveAmount", real3);
                if (this.mpb == null)
                {
                    obj3 = this.mpb;
                }
                else
                {
                    this.mpb.SetFloat("_DisplacementStrength", this.displaceTarget * this.dissolveAmount);
                    if (this.enemyRenderer == null)
                    {
                        obj3 = this.enemyRenderer;
                    }
                    else
                    {
                        this.enemyRenderer.SetPropertyBlock(this.mpb, 0);
                        if (((this.dissolveAmount) >= (1.0f)) == false)
                        {
                            float real4 = this.dissolveAmount;
                            return;
                        }
                        this.isDissolving = false;
                        float real5 = this.dissolveAmount;
                        this.dissolveAmount = 1.0f;
                        if (this.A_DissolveFinished == null)
                        {
                            var obj4 = this.A_DissolveFinished;
                            return;
                        }
                        this.A_DissolveFinished.Invoke();
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x334440 VA: 0x180334440
    public void StartDissolve()
    {
        if (this.isDissolving)
        {
            return;
        }
        this.isDissolving = true;
        this.dissolveAmount = 0.0f;
        if (this.enemyRenderer != null)
        {
            goto L_18033451a;
        }
        var obj1 = this.enemyRenderer;
        L_180334519:
        throw new NullReferenceException();
        L_18033451a:
        Material material1 = (Material)(((Renderer)(object)(this.enemyRenderer)).sharedMaterial);
        Material material2 = this.dissolveMaterial;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (material1 != material2)
        {
            if (this.enemyRenderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.enemyRenderer)).material = (Material)(object)(this.dissolveMaterial);
        }
        if (this.mpb == null)
        {
            throw new NullReferenceException();
        }
        this.mpb.SetFloat("_DissolveAmount", this.dissolveAmount); return;
    }
    // RVA: 0x334370 VA: 0x180334370
    public void Reset()
    {
        unsafe
        {
            if (this.mpb == null)
            {
                MaterialPropertyBlock materialPropertyBlock1 = new MaterialPropertyBlock();
                this.mpb = materialPropertyBlock1;
            }
            this.isDissolving = false;
            { this.dissolveAmount = default; this.displaceAmount = default; }
            if (this.mpb != null)
            {
                this.mpb.SetFloat("_DissolveAmount", 0f);
                if (this.mpb != null)
                {
                    this.mpb.SetFloat("_DisplacementStrength", this.displaceTarget * this.dissolveAmount); return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x334670 VA: 0x180334670
    public EnemyDissolve() : base()
    {
        this.dissolveDuration = 0.3f;
        this.displaceTarget = 0.15f;
        {} return;
    }
}
