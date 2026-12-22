// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4982

using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class DeathScreenBlocksUI : MonoBehaviour
{
    public Material material; // 0x20
    public AudioSource audio; // 0x28
    [global::System.NonSerialized] public bool started; // 0x30
    [global::System.NonSerialized] public float transitionTime; // 0x34
    [global::System.NonSerialized] public float timer; // 0x38
    // RVA: 0x5318D0 VA: 0x1805318D0
    public void StartTransition(float transitionTime)
    {
        this.transitionTime = transitionTime;
        this.started = true;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            object obj4;
            gameObject1.SetActive(true);
            if (this.material == null)
            {
                obj4 = this.material;
            }
            else
            {
                this.material.SetFloat("_Progress", 0f);
                if (this.audio == null)
                {
                    obj4 = this.audio;
                }
                else
                {
                    this.audio.Play(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x531960 VA: 0x180531960
    public void Update()
    {
        if (!this.started)
        {
            return;
        }
        float real1 = this.timer;
        float real2 = Time.deltaTime;
        float real3 = real2 / this.transitionTime + real1;
        this.timer = real3;
        Material material1 = this.material;
        float real4 = Easing.InQuad(real3);
        if (material1 == null)
        {
            throw new NullReferenceException();
        }
        material1.SetFloat("_Progress", real4); return;
    }
    // RVA: 0x5319F0 VA: 0x1805319F0
    public DeathScreenBlocksUI() : base()
    {
        this.transitionTime = 3.0f;
        {} return;
    }
}
