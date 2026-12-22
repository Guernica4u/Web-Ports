using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5808

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroLoopScript : MonoBehaviour
    {
        public GameObject chosenEffect; // 0x20
        public float loopTimeLimit; // 0x28
        public bool disableLights; // 0x2c
        public bool disableSound; // 0x2d
        public float spawnScale; // 0x30
        // RVA: 0x4BA6A0 VA: 0x1804BA6A0
        public void Start()
        {
            this.StartCoroutine("EffectLoop"); return;
        }
        // RVA: 0x4BA6A0 VA: 0x1804BA6A0
        public void PlayEffect()
        {
            this.StartCoroutine("EffectLoop"); return;
        }
        // RVA: 0x4BA630 VA: 0x1804BA630
        public IEnumerator EffectLoop()
        {
            RetroLoopScript._EffectLoop_d__7 obj3 = (global::RetroArsenal.RetroLoopScript._EffectLoop_d__7)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::RetroArsenal.RetroLoopScript._EffectLoop_d__7));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4BA6E0 VA: 0x1804BA6E0
        public RetroLoopScript() : base()
        {
            this.loopTimeLimit = 2.0f;
            this.disableLights = true;
            this.disableSound = true;
            this.spawnScale = 1.0f;
            {} return;
        }

        // iterator state machine for EffectLoop (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _EffectLoop_d__7 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public RetroLoopScript __4__this; // 0x20
            public GameObject _effectPlayer_5__2; // 0x28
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
            public _EffectLoop_d__7(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BDAC0 VA: 0x1804BDAC0 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    RetroLoopScript script = this.__4__this;
                    this._effectPlayer_5__2 = UnityEngine.Object.Instantiate<GameObject>(
                        script.chosenEffect, script.transform.position, script.transform.rotation);
                    this._effectPlayer_5__2.transform.localScale =
                        new Vector3(script.spawnScale, script.spawnScale, script.spawnScale);

                    if (script.disableLights)
                    {
                        Light light = this._effectPlayer_5__2.GetComponent<Light>();
                        if (light != null) light.enabled = false;
                    }
                    if (script.disableSound)
                    {
                        AudioSource audioSource = this._effectPlayer_5__2.GetComponent<AudioSource>();
                        if (audioSource != null) audioSource.enabled = false;
                    }

                    this.__2__current = new WaitForSeconds(script.loopTimeLimit);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    UnityEngine.Object.Destroy(this._effectPlayer_5__2);
                    this.__4__this.StartCoroutine("EffectLoop");
                }
                return false;
            }
            // RVA: 0x4BDDF0 VA: 0x1804BDDF0 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
