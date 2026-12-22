
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5802

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

namespace RetroArsenal
{

    public partial class RetroEffectCycler : MonoBehaviour
    {
        public List<GameObject> listOfEffects; // 0x20
        [global::System.NonSerialized] public int effectIndex; // 0x28
        public float loopLength; // 0x2c
        public float startDelay; // 0x30
        public bool disableLights; // 0x34
        public bool disableSound; // 0x35
        public bool autoMode; // 0x36
        public Text effectNameText; // 0x38
        [global::System.NonSerialized] public GameObject currentEffect; // 0x40
        // RVA: 0x4B8010 VA: 0x1804B8010
        public void Start()
        {
            Text text1 = this.effectNameText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (text1 == null)
            {
                {} return;
            }
            else
            {
                this.PlayEffect(); return;
            }
        }
        // RVA: 0x4B7E80 VA: 0x1804B7E80
        public void PlayEffect()
        {
            RetroEffectCycler._EffectLoop_d__15 obj3 = (global::RetroArsenal.RetroEffectCycler._EffectLoop_d__15)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RetroArsenal.RetroEffectCycler._EffectLoop_d__15));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)));
            this.UpdateEffectUI(); return;
        }
        // RVA: 0x4B7E10 VA: 0x1804B7E10
        public void NextEffect()
        {
            if (this.listOfEffects == null)
            {
                throw new NullReferenceException();
            }
            int num1 = global::WebPort.Raw.L(this.listOfEffects)._size;
            if (this.effectIndex < num1 - 1)
            {
                this.effectIndex += 1;
                this.RestartEffect(); return;
            }
            else
            {
                this.effectIndex = 0;
                this.RestartEffect(); return;
            }
        }
        // RVA: 0x4B7F00 VA: 0x1804B7F00
        public void PreviousEffect()
        {
            if (this.effectIndex > 0)
            {
                this.effectIndex -= 1;
                this.RestartEffect(); return;
            }
            else
            {
                if (this.listOfEffects == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = global::WebPort.Raw.L(this.listOfEffects)._size;
                this.effectIndex = num1 - 1;
                this.RestartEffect(); return;
            }
        }
        // RVA: 0x4B80A0 VA: 0x1804B80A0
        public void ToggleAutoMode()
        {
            bool flag1 = this.autoMode;
            this.autoMode = !flag1;
            this.UpdateEffectUI(); return;
        }
        // RVA: 0x4B7F70 VA: 0x1804B7F70
        public void RestartEffect()
        {
            this.StopAllCoroutines();
            GameObject gameObject1 = this.currentEffect;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameObject1 != null)
            {
                GameObject gameObject2 = this.currentEffect;
                UnityEngine.Object.Destroy(gameObject2);
            }
            this.PlayEffect(); return;
        }
        // RVA: 0x4B7DA0 VA: 0x1804B7DA0
        public IEnumerator EffectLoop()
        {
            RetroEffectCycler._EffectLoop_d__15 obj3 = (global::RetroArsenal.RetroEffectCycler._EffectLoop_d__15)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RetroArsenal.RetroEffectCycler._EffectLoop_d__15));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4B80C0 VA: 0x1804B80C0
        public void UpdateEffectUI()
        {
            List<GameObject> list11;
            Text text1 = this.effectNameText;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(text1 != null))
            {
                return;
            }
            if (this.listOfEffects == null)
            {
                list11 = this.listOfEffects;
            }
            else
            {
                int num1 = this.effectIndex;
                Text text2 = this.effectNameText;
                GameObject gameObject1 = this.listOfEffects[num1];
                if (gameObject1 != null)
                {
                    string text3 = gameObject1.name;
                    int num2 = this.effectIndex;
                    int num3 = num2 + 1;
                    object obj10 = (object)(num3);
                    if (this.listOfEffects == null)
                    {
                        list11 = this.listOfEffects;
                    }
                    else
                    {
                        int num4 = global::WebPort.Raw.L(this.listOfEffects)._size;
                        object obj11 = (object)(num4);
                        string text4 = string.Format("{0} ({1} of {2})", text3, obj10, obj11);
                        if (text2 != null)
                        {
                            text2.text = text4;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void Update()
        {
        }
        // RVA: 0x4B8210 VA: 0x1804B8210
        public RetroEffectCycler() : base()
        {
            this.loopLength = 1.0f;
            this.startDelay = 1.0f;
            this.disableLights = true;
            this.disableSound = true;
            this.autoMode = true;
            {} return;
        }

        // iterator state machine for EffectLoop (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _EffectLoop_d__15 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public RetroEffectCycler __4__this; // 0x20
            object IEnumerator<object>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public _EffectLoop_d__15(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BD6E0 VA: 0x1804BD6E0 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    RetroEffectCycler cycler = this.__4__this;
                    cycler.currentEffect = UnityEngine.Object.Instantiate<GameObject>(
                        cycler.listOfEffects[cycler.effectIndex], cycler.transform.position, cycler.transform.rotation);

                    if (cycler.disableLights)
                    {
                        Light light = cycler.currentEffect.GetComponent<Light>();
                        if (light != null) light.enabled = false;
                    }
                    if (cycler.disableSound)
                    {
                        AudioSource audioSource = cycler.currentEffect.GetComponent<AudioSource>();
                        if (audioSource != null) audioSource.enabled = false;
                    }

                    ParticleSystem[] particleSystems = cycler.currentEffect.GetComponentsInChildren<ParticleSystem>();
                    for (int i = 0; i < particleSystems.Length; i++) particleSystems[i].Play();

                    this.__2__current = new WaitForSeconds(cycler.loopLength);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    RetroEffectCycler cycler = this.__4__this;
                    UnityEngine.Object.Destroy(cycler.currentEffect);
                    if (cycler.autoMode)
                    {
                        if (cycler.effectIndex < cycler.listOfEffects.Count - 1) cycler.effectIndex++;
                        else cycler.effectIndex = 0;
                        cycler.RestartEffect();
                    }
                    else
                    {
                        cycler.PlayEffect();
                    }
                }
                return false;
            }
            // RVA: 0x4BDA80 VA: 0x1804BDA80 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
