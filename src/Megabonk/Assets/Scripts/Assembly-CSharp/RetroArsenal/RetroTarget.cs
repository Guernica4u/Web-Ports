using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5816

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace RetroArsenal
{

    public partial class RetroTarget : MonoBehaviour
    {
        public TargetEffects effects; // 0x20
        public int hitsToDestroy; // 0x28
        public float respawnTime; // 0x2c
        public bool enableSquashAndStretch; // 0x30
        public float duration; // 0x34
        public Vector3 squashScale; // 0x38
        public Vector3 stretchScale; // 0x44
        [global::System.NonSerialized] public Renderer targetRenderer; // 0x50
        [global::System.NonSerialized] public Collider targetCollider; // 0x58
        [global::System.NonSerialized] public AudioSource audioSource; // 0x60
        [global::System.NonSerialized] public int currentHits; // 0x68
        [global::System.NonSerialized] public Vector3 originalScale; // 0x6c
        // RVA: 0x4BC910 VA: 0x1804BC910
        public void Start()
        {
            Renderer renderer1 = (((Component)this)).GetComponent<Renderer>();
            this.targetRenderer = renderer1;
            Collider collider1 = (((Component)this)).GetComponent<Collider>();
            this.targetCollider = collider1;
            AudioSource audioSource1 = (((Component)this)).GetComponent<AudioSource>();
            this.audioSource = audioSource1;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.localScale;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.originalScale.x = real2;
            this.originalScale.y = real4;
            float real5 = vector31.z;
            this.originalScale.z = real5;
        }
        // RVA: 0x4BC6A0 VA: 0x1804BC6A0
        public void SpawnTarget()
        {
            object obj8;
            if (this.targetRenderer != null)
            {
                goto L_1804bc898;
            }
            var obj7 = this.targetRenderer;
            L_1804bc897:
            throw new NullReferenceException();
            L_1804bc898:
            this.targetRenderer.enabled = true;
            if (this.targetCollider == null)
            {
                throw new NullReferenceException();
            }
            this.targetCollider.enabled = true;
            if (this.effects == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.effects.respawnParticle;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if ((bool)((UnityEngine.Object)(gameObject1)))
            {
                if (this.effects == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = this.effects.respawnParticle;
                Transform transform1 = this.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.x;
                float real5 = vector31.y;
                Transform transform2 = this.transform;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                Quaternion quaternion1 = transform2.rotation;
                float real6 = quaternion1.w;
                float real7 = quaternion1.z;
                float real8 = quaternion1.y;
                float real9 = quaternion1.x;
                float real10 = quaternion1.x;
                float real11 = quaternion1.y;
                float real12 = quaternion1.z;
                float real13 = quaternion1.w;
                GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, new Vector3 { x = real2, y = real3, z = real1 }, new Quaternion { x = real10, y = real11, z = real12, w = real13 });
                UnityEngine.Object.Destroy(gameObject3, 3.5f);
            }
            if (this.effects == null)
            {
                throw new NullReferenceException();
            }
            AudioClip audioClip1 = this.effects.respawnSound;
            if ((bool)((UnityEngine.Object)(audioClip1)))
            {
                AudioSource audioSource1 = this.audioSource;
                if ((bool)((UnityEngine.Object)(audioSource1)))
                {
                    TargetEffects targetEffects1;
                    if (this.effects == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (this.audioSource == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.audioSource.PlayOneShot(this.effects.respawnSound);
                }
            }
            this.currentHits = 0;
        }
        // RVA: 0x4BC630 VA: 0x1804BC630
        public IEnumerator Respawn()
        {
            RetroTarget._Respawn_d__14 obj3 = new RetroTarget._Respawn_d__14(0);
            if (obj3 == null)
            {
                throw new NullReferenceException();
            }
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4BC460 VA: 0x1804BC460
        public void OnHit()
        {
            int num1 = this.currentHits;
            this.currentHits = num1 + 1;
            if (num1 + 1 >= this.hitsToDestroy)
            {
                this.DestroyTarget(); return;
            }
            else
            {
                if (this.effects != null)
                {
                    goto L_1804bc62b;
                }
                var obj7 = this.effects;
                L_1804bc62a:
                throw new NullReferenceException();
                L_1804bc62b:
                GameObject gameObject1 = this.effects.hitParticle;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if ((bool)((UnityEngine.Object)(gameObject1)))
                {
                    if (this.effects == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject2 = this.effects.hitParticle;
                    Transform transform1 = this.transform;
                    if (transform1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.z;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    Transform transform2 = this.transform;
                    if (transform2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Quaternion quaternion1 = transform2.rotation;
                    float real6 = quaternion1.w;
                    float real7 = quaternion1.z;
                    float real8 = quaternion1.y;
                    float real9 = quaternion1.x;
                    float real10 = quaternion1.x;
                    float real11 = quaternion1.y;
                    float real12 = quaternion1.z;
                    float real13 = quaternion1.w;
                    GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, new Vector3 { x = real2, y = real3, z = real1 }, new Quaternion { x = real10, y = real11, z = real12, w = real13 });
                    UnityEngine.Object.Destroy(gameObject3, 2.0f);
                }
                if (!this.enableSquashAndStretch)
                {
                    return;
                }
                RetroTarget._SquashAndStretch_d__16 obj19 = new RetroTarget._SquashAndStretch_d__16(0);
                if (obj19 == null)
                {
                    throw new NullReferenceException();
                }
                obj19.__4__this = this;
                Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj19)));
                return;
            }
        }
        // RVA: 0x4BC8A0 VA: 0x1804BC8A0
        public IEnumerator SquashAndStretch()
        {
            RetroTarget._SquashAndStretch_d__16 obj3 = new RetroTarget._SquashAndStretch_d__16(0);
            if (obj3 == null)
            {
                throw new NullReferenceException();
            }
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x4BC1B0 VA: 0x1804BC1B0
        public void DestroyTarget()
        {
            object obj14;
            if (this.effects != null)
            {
                goto L_1804bc459;
            }
            var obj9 = this.effects;
            L_1804bc458:
            throw new NullReferenceException();
            L_1804bc459:
            List<GameObject> list11 = this.effects.deathParticles;
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            if (global::WebPort.Raw.L(this.effects.deathParticles)._size <= 0)
            {
                TargetEffects targetEffects1 = this.effects;
            }
            else
            {
                List<GameObject> list12;
                int num1;
                if (global::WebPort.Raw.L(this.effects.deathParticles)._size == 1)
                {
                    if (list11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    var obj12 = this.effects;
                    list12 = list11;
                    num1 = 0;
                }
                else
                {
                    int num2 = global::WebPort.Raw.L(list11)._size;
                    int num3 = UnityEngine.Random.Range(0, num2) /* shared icall */;
                    if (this.effects == null)
                    {
                        throw new NullReferenceException();
                    }
                    List<GameObject> list13 = this.effects.deathParticles;
                    if (list13 == null)
                    {
                        throw new NullReferenceException();
                    }
                    list12 = list13;
                    num1 = num3;
                }
                GameObject gameObject1 = list12[num1];
                Transform transform1 = this.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.x;
                float real5 = vector31.y;
                Transform transform2 = this.transform;
                if (transform2 == null)
                {
                    throw new NullReferenceException();
                }
                Quaternion quaternion1 = transform2.rotation;
                float real6 = quaternion1.w;
                float real7 = quaternion1.z;
                float real8 = quaternion1.y;
                float real9 = quaternion1.x;
                float real10 = quaternion1.x;
                float real11 = quaternion1.y;
                float real12 = quaternion1.z;
                float real13 = quaternion1.w;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real2, y = real3, z = real1 }, new Quaternion { x = real10, y = real11, z = real12, w = real13 });
                UnityEngine.Object.Destroy(gameObject2, 2.0f);
            }
            if (this.targetRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.targetRenderer.enabled = false;
            if (this.targetCollider == null)
            {
                throw new NullReferenceException();
            }
            this.targetCollider.enabled = false;
            if (this.effects == null)
            {
                throw new NullReferenceException();
            }
            AudioClip audioClip1 = this.effects.destroySound;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if ((bool)((UnityEngine.Object)(audioClip1)))
            {
                AudioSource audioSource1 = this.audioSource;
                if ((bool)((UnityEngine.Object)(audioSource1)))
                {
                    TargetEffects targetEffects2;
                    if (this.effects == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (this.audioSource == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.audioSource.PlayOneShot(this.effects.destroySound);
                }
            }
            RetroTarget._Respawn_d__14 obj27 = new RetroTarget._Respawn_d__14(0);
            if (obj27 == null)
            {
                throw new NullReferenceException();
            }
            obj27.__4__this = this;
            ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj27)); return;
        }
        // RVA: 0x4BC9F0 VA: 0x1804BC9F0
        public RetroTarget() : base()
        {
            this.hitsToDestroy = 5;
            this.respawnTime = 3.0f;
            this.enableSquashAndStretch = true;
            this.duration = 0.07f;
            this.squashScale.x = 0.8f;
            this.squashScale.y = 1.2f;
            this.squashScale.z = 1.0f;
            this.stretchScale.x = 1.2f;
            this.stretchScale.y = 0.8f;
            this.stretchScale.z = 1.0f;
            {} return;
        }

        // iterator state machine for Respawn (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _Respawn_d__14 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public RetroTarget __4__this; // 0x20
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
            public _Respawn_d__14(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BF570 VA: 0x1804BF570 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__2__current = new WaitForSeconds(this.__4__this.respawnTime);
                    this.__1__state = 1;
                    return true;
                }
                if (state == 1)
                {
                    this.__1__state = -1;
                    this.__4__this.SpawnTarget();
                }
                return false;
            }
            // RVA: 0x4BF630 VA: 0x1804BF630 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }

        // iterator state machine for SquashAndStretch (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _SquashAndStretch_d__16 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public RetroTarget __4__this; // 0x20
            public float _timeElapsed_5__2; // 0x28
            public Vector3 _startScale_5__3; // 0x2c
            public Vector3 _endScale_5__4; // 0x38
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
            public _SquashAndStretch_d__16(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x4BF670 VA: 0x1804BF670 Slot: 6
            bool IEnumerator.MoveNext()
            {
                unsafe
                {
                    float real27;
                    float real28;
                    float real29;
                    int num2;
                    int num1 = this.__1__state;
                    if (num1 != 0)
                    {
                        goto L_1804bf958;
                    }
                    this.__1__state = -1;
                    this._timeElapsed_5__2 = 0.0f;
                    if (this.__4__this != null)
                    {
                        goto L_1804bf95a;
                    }
                    RetroTarget retroTarget1 = this.__4__this;
                    throw new NullReferenceException();
                    L_1804bf95a:
                    RetroTarget retroTarget2 = this.__4__this;
                    Transform transform1 = (this.__4__this).transform;
                    if (transform1 != null)
                    {
                        goto L_1804bf95c;
                    }
                    throw new NullReferenceException();
                    L_1804bf95c:
                    Vector3 vector31 = transform1.localScale;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    this._startScale_5__3.x = real2;
                    this._startScale_5__3.y = real4;
                    float real5 = vector31.z;
                    this._startScale_5__3.z = real5;
                    float real6 = retroTarget2.squashScale.x;
                    float real7 = retroTarget2.squashScale.y;
                    this._endScale_5__4.x = real6;
                    this._endScale_5__4.y = real7;
                    float real8 = retroTarget2.squashScale.z;
                    this._endScale_5__4.z = real8;
                    RetroTarget retroTarget3 = retroTarget2;
                    var obj14 = retroTarget2.squashScale.x;
                    L_1804bf740:
                    if (((retroTarget3.duration) > (this._timeElapsed_5__2)) != false)
                    {
                        goto L_1804bf95e;
                    }
                    float real9 = this._endScale_5__4.x;
                    float real10 = this._endScale_5__4.y;
                    this._startScale_5__3.x = real9;
                    this._startScale_5__3.y = real10;
                    float real11 = this._endScale_5__4.z;
                    this._startScale_5__3.z = real11;
                    this._timeElapsed_5__2 = 0.0f;
                    float real12 = retroTarget3.stretchScale.x;
                    float real13 = retroTarget3.stretchScale.y;
                    this._endScale_5__4.x = real12;
                    this._endScale_5__4.y = real13;
                    float real14 = retroTarget3.stretchScale.z;
                    this._endScale_5__4.z = real14;
                    RetroTarget retroTarget4 = retroTarget3;
                    var obj16 = retroTarget3.stretchScale.x;
                    L_1804bf857:
                    if (((retroTarget4.duration) > (this._timeElapsed_5__2)) != false)
                    {
                        goto L_1804bf960;
                    }
                    float real15 = this._endScale_5__4.x;
                    float real16 = this._endScale_5__4.y;
                    this._startScale_5__3.x = real15;
                    this._startScale_5__3.y = real16;
                    float real17 = this._endScale_5__4.z;
                    this._startScale_5__3.z = real17;
                    this._timeElapsed_5__2 = 0.0f;
                    float real18 = retroTarget4.originalScale.x;
                    float real19 = retroTarget4.originalScale.y;
                    this._endScale_5__4.x = real18;
                    this._endScale_5__4.y = real19;
                    float real20 = retroTarget4.originalScale.z;
                    this._endScale_5__4.z = real20;
                    RetroTarget retroTarget5 = retroTarget4;
                    var obj18 = retroTarget4.originalScale.x;
                    L_1804bf957:
                    if (((retroTarget5.duration) > (this._timeElapsed_5__2)) == false)
                    {
                        float real21 = retroTarget5.duration;
                    }
                    else
                    {
                        Transform transform2 = retroTarget5.transform;
                        float real22 = this._timeElapsed_5__2 / retroTarget5.duration;
                        float real23 = (0f > real22) == true ? 0f : ((real22) > (1.0f)) == false ? real22 : 1.0f;
                        float real24 = (this._endScale_5__4.x - this._startScale_5__3.x) * real23 + this._startScale_5__3.x;
                        float real25 = (this._endScale_5__4.y - this._startScale_5__3.y) * real23 + this._startScale_5__3.y;
                        float real26 = (this._endScale_5__4.z - this._startScale_5__3.z) * real23 + this._startScale_5__3.z;
                        if (transform2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real33 = this._startScale_5__3.y;
                        float real34 = this._startScale_5__3.z;
                        transform2.localScale = new Vector3 { x = real24, y = real25, z = real26 };
                        float real35 = this._timeElapsed_5__2;
                        float real36 = Time.deltaTime;
                        this.__2__current = null;
                        this._timeElapsed_5__2 = real36 + real35;
                        this.__1__state = 3;
                        num2 = 1;
                        return unchecked((byte)(num2)) != 0;
                    }
                    goto L_1804bf961;
                    L_1804bf960:
                    Transform transform3 = retroTarget4.transform;
                    float real37 = this._timeElapsed_5__2 / retroTarget4.duration;
                    float real38 = (0f > real37) == true ? 0f : ((real37) > (1.0f)) == false ? real37 : 1.0f;
                    float real39 = (this._endScale_5__4.x - this._startScale_5__3.x) * real38 + this._startScale_5__3.x;
                    float real40 = (this._endScale_5__4.y - this._startScale_5__3.y) * real38 + this._startScale_5__3.y;
                    float real41 = (this._endScale_5__4.z - this._startScale_5__3.z) * real38 + this._startScale_5__3.z;
                    if (transform3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real42 = this._startScale_5__3.y;
                    float real43 = this._startScale_5__3.z;
                    transform3.localScale = new Vector3 { x = real39, y = real40, z = real41 };
                    float real44 = this._timeElapsed_5__2;
                    float real45 = Time.deltaTime;
                    this.__2__current = null;
                    this._timeElapsed_5__2 = real45 + real44;
                    this.__1__state = 2;
                    num2 = 1;
                    return unchecked((byte)(num2)) != 0;
                    L_1804bf961:
                    goto L_1804bf95f;
                    L_1804bf95e:
                    Transform transform4 = retroTarget3.transform;
                    float real46 = this._timeElapsed_5__2 / retroTarget3.duration;
                    float real47 = (0f > real46) == true ? 0f : ((real46) > (1.0f)) == false ? real46 : 1.0f;
                    float real48 = (this._endScale_5__4.x - this._startScale_5__3.x) * real47 + this._startScale_5__3.x;
                    float real49 = (this._endScale_5__4.y - this._startScale_5__3.y) * real47 + this._startScale_5__3.y;
                    float real50 = (this._endScale_5__4.z - this._startScale_5__3.z) * real47 + this._startScale_5__3.z;
                    if (transform4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real51 = this._startScale_5__3.y;
                    float real52 = this._startScale_5__3.z;
                    transform4.localScale = new Vector3 { x = real48, y = real49, z = real50 };
                    float real53 = this._timeElapsed_5__2;
                    float real54 = Time.deltaTime;
                    this.__2__current = null;
                    this._timeElapsed_5__2 = real54 + real53;
                    this.__1__state = 1;
                    num2 = 1;
                    return unchecked((byte)(num2)) != 0;
                    L_1804bf95f:
                    goto L_1804bf959;
                    L_1804bf958:
                    if (num1 == 1)
                    {
                        this.__1__state = -1;
                        if (this.__4__this == null)
                        {
                            throw new NullReferenceException();
                        }
                        retroTarget3 = this.__4__this;
                        goto L_1804bf740;
                    }
                    if (num1 == 2)
                    {
                        this.__1__state = -1;
                        if (this.__4__this == null)
                        {
                            throw new NullReferenceException();
                        }
                        retroTarget4 = this.__4__this;
                        goto L_1804bf857;
                    }
                    if (num1 == 3)
                    {
                        this.__1__state = -1;
                        if (this.__4__this == null)
                        {
                            throw new NullReferenceException();
                        }
                        retroTarget5 = this.__4__this;
                        goto L_1804bf957;
                    }
                    RetroTarget retroTarget6 = this.__4__this;
                    L_1804bf959:
                    num2 = 0;
                    return unchecked((byte)(num2)) != 0;
                }
            }
            // RVA: 0x4BFA40 VA: 0x1804BFA40 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
