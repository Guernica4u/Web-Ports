using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4976

using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class ChallengeCompletedUi : MonoBehaviour
{
    public AudioSource sfx; // 0x20
    public GameObject content; // 0x28
    public GameObject text; // 0x30
    public GameObject challengeBox; // 0x38
    public TextMeshProUGUI t_header; // 0x40
    public TextMeshProUGUI t_description; // 0x48
    public TextSizer textSizer; // 0x50
    public CanvasGroup canvasGroup; // 0x58
    public GameObject particles; // 0x60
    public RawImage shadow; // 0x68
    [global::System.NonSerialized] public float fadeInTime; // 0x70
    [global::System.NonSerialized] public float fadeOutTime; // 0x74
    [global::System.NonSerialized] public float cardDesiredScale; // 0x78
    [global::System.NonSerialized] public float textDesiredScale; // 0x7c
    [global::System.NonSerialized] public float desiredAlpha; // 0x80
    [global::System.NonSerialized] public float animatorTime; // 0x84
    [global::System.NonSerialized] public float animatorSpeed; // 0x88
    public Image background; // 0x90
    // RVA: 0x52E550 VA: 0x18052E550
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        Action<ChallengeData> action11 = ChallengesTracker.A_ChallengeCompleted;
        Action<ChallengeData> action12 = new Action<ChallengeData>(this.OnAchievementUnlocked);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<ChallengeData> action13 = delegate1 as Action<ChallengeData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ChallengesTracker.A_ChallengeCompleted = action13;
            Action<ChallengeData> action14 = delegate1 as Action<ChallengeData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChallengesTracker.A_ChallengeCompleted = null;
        }
    }
    // RVA: 0x52E760 VA: 0x18052E760
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        Action<ChallengeData> action11 = ChallengesTracker.A_ChallengeCompleted;
        Action<ChallengeData> action12 = new Action<ChallengeData>(this.OnAchievementUnlocked);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<ChallengeData> action13 = delegate1 as Action<ChallengeData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ChallengesTracker.A_ChallengeCompleted = action13;
            Action<ChallengeData> action14 = delegate1 as Action<ChallengeData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChallengesTracker.A_ChallengeCompleted = null;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Test()
    {
    }
    // RVA: 0x52E6A0 VA: 0x18052E6A0
    public void OnAchievementUnlocked(ChallengeData challenge)
    {
        if (challenge != null)
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_header;
            string text1 = challenge.GetDisplayName();
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text1;
                ChallengeCompletedUi._StartAnimate_d__24 obj5 = (global::ChallengeCompletedUi._StartAnimate_d__24)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChallengeCompletedUi._StartAnimate_d__24));
                obj5.__1__state = 0;
                obj5.__4__this = this;
                ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x52E920 VA: 0x18052E920
    public void Update()
    {
        this.Animate(); return;
    }
    // RVA: 0x52E190 VA: 0x18052E190
    public void Animate()
    {
        if (!this.content.activeSelf) return;
        float real1 = Mathf.Clamp01((this.animatorTime - 0.1f) * 0.5f);
        float real5 = Mathf.Clamp01(this.animatorTime - 0.5f);
        float real6 = Easing.OutPower(real1, 20);
        float real7 = Easing.OutElastic(real1);
        this.text.transform.localScale = real6 * Vector3.one;
        this.text.transform.localRotation = Quaternion.Euler(0f, 0f, (real7 - 1f) * 5f);
        float real27 = Easing.OutPower(real5, 10);
        this.challengeBox.transform.localScale = real27 * Vector3.one;
        this.animatorTime += MyTime.deltaTime * this.animatorSpeed;
        if (this.animatorTime > 1.5f) this.animatorSpeed = -0.8f;
        if (this.animatorSpeed < 0f)
        {
            if (this.animatorTime < 0.55f) this.background.CrossFadeAlpha(0f, 0.3f, false);
        }
        if (this.animatorTime < 0f)
        {
            this.animatorTime = 0f;
            this.content.SetActive(false);
            this.particles.gameObject.SetActive(false);
        }
    }
    // RVA: 0x52E8B0 VA: 0x18052E8B0
    public IEnumerator StartAnimate()
    {
        ChallengeCompletedUi._StartAnimate_d__24 obj3 = (global::ChallengeCompletedUi._StartAnimate_d__24)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChallengeCompletedUi._StartAnimate_d__24));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x52E930 VA: 0x18052E930
    public ChallengeCompletedUi() : base()
    {
        this.fadeInTime = 0.6f;
        this.fadeOutTime = 0.2f;
        this.desiredAlpha = 0.98f;
        this.animatorSpeed = 0.8f;
        {} return;
    }

    // iterator state machine for StartAnimate (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _StartAnimate_d__24 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ChallengeCompletedUi __4__this; // 0x20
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
        public _StartAnimate_d__24(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x546240 VA: 0x180546240 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (unchecked((uint)(this.__1__state)) > 1)
            {
                return false;
            }
            this.__1__state = -1;
            ChallengeCompletedUi challengeCompletedUi1 = this.__4__this;
            RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
            if (Application.isFocused)
            {
                if (challengeCompletedUi1 != null)
                {
                    object obj4;
                    if (challengeCompletedUi1.content == null)
                    {
                        obj4 = challengeCompletedUi1.content;
                    }
                    else
                    {
                        challengeCompletedUi1.content.SetActive(true);
                        if (challengeCompletedUi1.canvasGroup == null)
                        {
                            obj4 = challengeCompletedUi1.canvasGroup;
                        }
                        else
                        {
                            challengeCompletedUi1.canvasGroup.alpha = 1.0f;
                            if (challengeCompletedUi1.background == null)
                            {
                                obj4 = challengeCompletedUi1.background;
                            }
                            else
                            {
                                challengeCompletedUi1.background.CrossFadeAlpha(0f, 0f, true);
                                if (challengeCompletedUi1.background == null)
                                {
                                    obj4 = challengeCompletedUi1.background;
                                }
                                else
                                {
                                    challengeCompletedUi1.background.CrossFadeAlpha(challengeCompletedUi1.desiredAlpha, challengeCompletedUi1.fadeInTime, false);
                                    if (challengeCompletedUi1.sfx == null)
                                    {
                                        obj4 = challengeCompletedUi1.sfx;
                                    }
                                    else
                                    {
                                        challengeCompletedUi1.sfx.Play();
                                        if (challengeCompletedUi1.text == null)
                                        {
                                            obj4 = challengeCompletedUi1.text;
                                        }
                                        else
                                        {
                                            Transform transform1 = challengeCompletedUi1.text.transform;
                                            if (transform1 != null)
                                            {
                                                Vector3 vector31 = Vector3.zero;
                                                float real1 = vector31.z;
                                                float real2 = Vector3.zero.x;
                                                float real3 = Vector3.zero.y;
                                                Vector3 vector32 = Vector3.zero;
                                                transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                                                if (challengeCompletedUi1.challengeBox == null)
                                                {
                                                    obj4 = challengeCompletedUi1.challengeBox;
                                                }
                                                else
                                                {
                                                    Transform transform2 = challengeCompletedUi1.challengeBox.transform;
                                                    if (transform2 != null)
                                                    {
                                                        Vector3 vector33 = Vector3.zero;
                                                        real1 = vector33.z;
                                                        float real4 = Vector3.zero.x;
                                                        float real5 = Vector3.zero.y;
                                                        Vector3 vector34 = Vector3.zero;
                                                        transform2.localScale = new Vector3 { x = real4, y = real5, z = real1 };
                                                        challengeCompletedUi1.animatorTime = 0.0f;
                                                        challengeCompletedUi1.animatorSpeed = 0.8f;
                                                        if (challengeCompletedUi1.particles == null)
                                                        {
                                                            obj4 = challengeCompletedUi1.particles;
                                                        }
                                                        else
                                                        {
                                                            GameObject gameObject1 = challengeCompletedUi1.particles.gameObject;
                                                            if (gameObject1 != null)
                                                            {
                                                                gameObject1.SetActive(true);
                                                                return false;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real6 = MyTime.deltaTime;
            WaitForSeconds waitForSeconds1 = new WaitForSeconds(real6);
            this.__2__current = waitForSeconds1;
            this.__1__state = 1;
            return true;
        }
        // RVA: 0x546510 VA: 0x180546510 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
