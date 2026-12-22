using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5061

using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class VictoryScreen : MonoBehaviour
{
    public GameObject content; // 0x20
    public RawImage background; // 0x28
    public RawImage itemDisplay; // 0x30
    public TextMeshProUGUI itemNameText; // 0x38
    public TextMeshProUGUI extraText; // 0x40
    public TextMeshProUGUI t_score; // 0x48
    public ParticleSystem ps; // 0x50
    public GameObject btnContinue; // 0x58
    public GameObject coinFx; // 0x60
    public UiAnimation buttonAnimation; // 0x68
    [global::System.NonSerialized] public float fadeInTime; // 0x70
    [global::System.NonSerialized] public float fadeOutTime; // 0x74
    [global::System.NonSerialized] public float cardDesiredScale; // 0x78
    [global::System.NonSerialized] public float textDesiredScale; // 0x7c
    [global::System.NonSerialized] public float desiredAlpha; // 0x80
    [global::System.NonSerialized] public float yRotation; // 0x84
    public AudioSource silverSfx; // 0x88
    public AudioSource silverSfxFinish; // 0x90
    [global::System.NonSerialized] public float animatorTime; // 0x98
    [global::System.NonSerialized] public float animatorSpeed; // 0x9c
    public AudioSource sfx; // 0xa0
    [global::System.NonSerialized] public bool silverStarted; // 0xa8
    [global::System.NonSerialized] public int maxSilver; // 0xac
    [global::System.NonSerialized] public float silverTimer; // 0xb0
    [global::System.NonSerialized] public float silverAnimateTime; // 0xb4
    // RVA: 0x57C320 VA: 0x18057C320
    public void Start()
    {
        RawImage rawImage1 = this.background;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        RunConfig runConfig1 = MapController.runConfig;
        if (runConfig1 != null)
        {
            int num1 = runConfig1.mapTierIndex;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            Color color1 = MyColorUtility.GetTierColor(num1);
            float real1 = (0.0f - color1.g) * 0.85f + color1.g;
            float real2 = (0.0f - color1.b) * 0.85f + color1.b;
            float real3 = (1.0f - color1.a) * 0.85f + color1.a;
            float real4 = (0.0f - color1.r) * 0.85f + color1.r;
            if (rawImage1 == null)
            {
                float real5 = color1.a;
                float real6 = color1.b;
                float real7 = color1.g;
                float real8 = color1.r;
            }
            else
            {
                object obj8;
                float real11 = real2;
                float real13 = (0.0f - color1.r) * 0.85f + color1.r;
                float real14 = (0.0f - color1.g) * 0.85f + color1.g;
                float real15 = (0.0f - color1.b) * 0.85f + color1.b;
                float real16 = (0.0f - color1.r) * 0.85f + color1.r;
                float real17 = (0.0f - color1.g) * 0.85f + color1.g;
                float real18 = (0.0f - color1.b) * 0.85f + color1.b;
                rawImage1.color = new Color { r = real13, g = real14, b = real15, a = real3 };
                if (this.background == null)
                {
                    obj8 = this.background;
                }
                else
                {
                    this.background.CrossFadeAlpha(0f, 0f, true);
                    if (this.background == null)
                    {
                        obj8 = this.background;
                    }
                    else
                    {
                        this.background.CrossFadeAlpha(this.desiredAlpha, this.fadeInTime, false);
                        if (this.itemNameText == null)
                        {
                            obj8 = this.itemNameText;
                        }
                        else
                        {
                            Transform transform1 = this.itemNameText.transform;
                            if (transform1 != null)
                            {
                                Vector3 vector31 = Vector3.zero;
                                real11 = vector31.z;
                                float real19 = Vector3.zero.x;
                                float real20 = Vector3.zero.y;
                                Vector3 vector32 = Vector3.zero;
                                transform1.localScale = new Vector3 { x = real19, y = real20, z = real11 };
                                if (this.btnContinue == null)
                                {
                                    obj8 = this.btnContinue;
                                }
                                else
                                {
                                    GameObject gameObject1 = this.btnContinue.gameObject;
                                    if (gameObject1 != null)
                                    {
                                        gameObject1.SetActive(false);
                                        VictoryScreen._ShowNewItem_d__27 obj13 = (global::VictoryScreen._ShowNewItem_d__27)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::VictoryScreen._ShowNewItem_d__27));
                                        obj13.__1__state = 0;
                                        obj13.__4__this = this;
                                        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj13)); return;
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
    // RVA: 0x57C5A0 VA: 0x18057C5A0
    public void Update()
    {
        this.Animate(); return;
    }
    // RVA: 0x57C0F0 VA: 0x18057C0F0
    public Color GetBackgroundColor()
    {
        Color __ret = default;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        RunConfig runConfig1 = MapController.runConfig;
        if (runConfig1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = runConfig1.mapTierIndex;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = MyColorUtility.GetTierColor(num1);
        float real1 = color1.r;
        float real2 = (0.0f - color1.r) * 0.85f + color1.r;
        __ret.r = real2;
        float real3 = color1.b;
        float real4 = (0.0f - color1.b) * 0.85f + color1.b;
        __ret.b = real4;
        float real5 = color1.g;
        float real6 = (0.0f - color1.g) * 0.85f + color1.g;
        __ret.g = real6;
        float real7 = color1.a;
        float real8 = (1.0f - color1.a) * 0.85f + color1.a;
        __ret.a = real8;
        return __ret;
    }
    // RVA: 0x57B690 VA: 0x18057B690
    public void Animate()
    {
        float real1 = Mathf.Clamp01(this.animatorTime * 0.85f);
        float real3 = Mathf.Clamp01(this.animatorTime * 0.5f);
        float real5 = Mathf.Clamp01((this.animatorTime - 0.1f) * 0.5f);
        float real8 = Easing.OutElastic(real1);
        float real9 = Easing.OutElastic(real3);
        this.itemDisplay.transform.localScale = real8 * Vector3.one;
        this.itemDisplay.transform.localRotation = Quaternion.Euler(0f, 0f, (real9 - 1f) * 10f);
        this.yRotation = Mathf.Lerp(this.yRotation, 0f, Mathf.Clamp01(Time.deltaTime * 3f));
        float real34 = Easing.OutPower(real5, 20);
        float real35 = Easing.OutElastic(real5);
        this.itemNameText.transform.localScale = real34 * Vector3.one;
        this.itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (real35 - 1f) * 10f);

        if (this.extraText.gameObject.activeInHierarchy)
        {
            this.extraText.transform.localScale = Vector3.Lerp(this.extraText.transform.localScale, Vector3.one, Mathf.Clamp01(Time.deltaTime * 6f));
        }

        this.animatorTime += Time.deltaTime * this.animatorSpeed;

        if (this.silverStarted && this.silverAnimateTime > this.silverTimer)
        {
            this.silverTimer = Mathf.Clamp(this.silverTimer + Time.deltaTime, 0f, this.silverAnimateTime);
            float progress = Mathf.Clamp01(this.silverTimer / this.silverAnimateTime);
            float multiplier = this.maxSilver * progress;
            double rounded = Math.Round((double)multiplier);
            double floored = Math.Floor(this.silverTimer / 0.12f);
            int shown = Math.Max((int)rounded, (int)floored);
            this.extraText.text = string.Format("<sprite name=silver> {0}", shown) + "\n<size=60%>Silver Earned";
            if (this.silverSfx != null)
            {
                this.silverSfx.pitch = progress * 0.25f + 1f;
                this.silverSfx.volume = progress * 0.2f + 0.3f;
            }
            if (this.silverTimer >= this.silverAnimateTime || shown >= this.maxSilver) this.FinishSilverCounter();
        }

        if (this.silverTimer > 0f && this.silverAnimateTime > this.silverTimer)
        {
            if (SaveManager.__field_Instance != null && SaveManager.__field_Instance.config != null && MyInputManager.GetButtonDown(MyInputManager.Interact))
            {
                this.FinishSilverCounter();
            }
        }
    }
    // RVA: 0x57BF10 VA: 0x18057BF10
    public void FinishSilverCounter()
    {
        object obj4;
        this.silverTimer = this.silverAnimateTime;
        if (this.silverSfxFinish == null)
        {
            var obj3 = this.silverAnimateTime;
            obj4 = this.silverSfxFinish;
        }
        else
        {
            this.silverSfxFinish.Play();
            if (this.silverSfx == null)
            {
                obj4 = this.silverSfx;
            }
            else
            {
                this.silverSfx.Stop();
                if (this.extraText == null)
                {
                    obj4 = this.extraText;
                }
                else
                {
                    Transform transform1 = this.extraText.transform;
                    Vector3 vector31 = Vector3.one * 1.6f;
                    float real1 = Vector3.one.y * 1.6f;
                    float real2 = Vector3.one.z * 1.6f;
                    if (transform1 != null)
                    {
                        float real5 = (Vector3.one * 1.6f).x;
                        Vector3 vector32 = Vector3.one * 1.6f;
                        transform1.localScale = new Vector3 { x = real5, y = real1, z = real2 };
                        this.Invoke("ShowButton", 0.25f);
                        if (this.coinFx == null)
                        {
                            obj4 = this.coinFx;
                        }
                        else
                        {
                            this.coinFx.SetActive(true);
                            int num1 = this.maxSilver;
                            object obj9 = (object)(num1);
                            TextMeshProUGUI textMeshProUgui1 = this.extraText;
                            string text1 = string.Format("<sprite name=silver> {0}", obj9);
                            string text2 = LocalizationUtility.GetLocalizedString("Game_RoundOver", "VICTORY_SILVER");
                            string text3 = string.Concat(text1, "\n<size=60%>", text2);
                            if (textMeshProUgui1 != null)
                            {
                                textMeshProUgui1.text = text3;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x57C200 VA: 0x18057C200
    public void ShowButton()
    {
        object obj1;
        if (this.btnContinue == null)
        {
            obj1 = this.btnContinue;
        }
        else
        {
            this.btnContinue.SetActive(true);
            if (this.buttonAnimation == null)
            {
                obj1 = this.buttonAnimation;
            }
            else
            {
                this.buttonAnimation.CrossFadeAndScaleIn(0.5f, EEasing.InOutCirc);
                GameObject gameObject1 = this.btnContinue;
                if (gameObject1 != null)
                {
                    MyButton myButton1 = gameObject1.GetComponent<MyButton>();
                    RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                    ButtonManager.ForceHoverButton(myButton1); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x57C2B0 VA: 0x18057C2B0
    public IEnumerator ShowNewItem()
    {
        VictoryScreen._ShowNewItem_d__27 obj3 = (global::VictoryScreen._ShowNewItem_d__27)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::VictoryScreen._ShowNewItem_d__27));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x57C5B0 VA: 0x18057C5B0
    public VictoryScreen() : base()
    {
        this.fadeInTime = 0.6f;
        this.fadeOutTime = 0.2f;
        this.desiredAlpha = 0.99f;
        this.yRotation = 1000.0f;
        this.animatorSpeed = 0.8f;
        this.silverAnimateTime = 1.75f;
        {} return;
    }

    // iterator state machine for ShowNewItem (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowNewItem_d__27 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public VictoryScreen __4__this; // 0x20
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
        public _ShowNewItem_d__27(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x57AF20 VA: 0x18057AF20 Slot: 6
        bool IEnumerator.MoveNext()
        {
            unsafe
            {
                object obj9;
                VictoryScreen victoryScreen3;
                float real4;
                float real5;
                float real6;
                float real7;
                int num1 = this.__1__state;
                if (num1 == 0)
                {
                    goto L_18057b3f3;
                }
                if (num1 == 1)
                {
                    goto L_18057b3f5;
                }
                int num2 = num1;
                VictoryScreen victoryScreen1 = this.__4__this;
                goto L_18057b3f6;
                L_18057b3f5:
                this.__1__state = -1;
                VictoryScreen victoryScreen2 = this.__4__this;
                RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                int num3 = RunStats.GetStat(EMyStat.silverEarned);
                if (victoryScreen2 != null)
                {
                    goto L_18057b3f7;
                }
                L_18057b3f2:
                throw new NullReferenceException();
                L_18057b3f7:
                victoryScreen2.maxSilver = num3;
                if (victoryScreen2.extraText == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = victoryScreen2.extraText.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = Vector3.zero;
                float real1 = vector31.z;
                float real2 = Vector3.zero.x;
                float real3 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                if (victoryScreen2.extraText == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = victoryScreen2.extraText.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(true);
                victoryScreen2.silverStarted = true;
                if (victoryScreen2.silverSfx == null)
                {
                    throw new NullReferenceException();
                }
                victoryScreen2.silverSfx.Play();
                L_18057b3f6:
                int num4 = 0;
                return unchecked((byte)(num4)) != 0;
                L_18057b3f3:
                this.__1__state = -1;
                if (this.__4__this == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = (this.__4__this).content;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                VictoryScreen victoryScreen4 = this.__4__this;
                gameObject2.SetActive(true);
                if (victoryScreen4.sfx == null)
                {
                    throw new NullReferenceException();
                }
                victoryScreen4.sfx.Play();
                ParticleSystem particleSystem1 = victoryScreen4.ps;
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                RunConfig runConfig1 = MapController.runConfig;
                if (runConfig1 == null)
                {
                    throw new NullReferenceException();
                }
                int num5 = runConfig1.mapTierIndex;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color1 = MyColorUtility.GetTierColor(num5);
                if (particleSystem1 == null)
                {
                    throw new NullReferenceException();
                }
                float real8 = color1.r;
                float real9 = color1.g;
                float real10 = color1.b;
                float real11 = color1.a;
                float real12 = color1.r;
                float real13 = color1.g;
                float real14 = color1.b;
                float real15 = color1.a;
                particleSystem1.startColor = new Color { r = real8, g = real9, b = real10, a = real11 };
                if (victoryScreen4.ps == null)
                {
                    throw new NullReferenceException();
                }
                victoryScreen4.ps.Play();
                LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
                object[] objectArray1 = new object[1];
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                RunConfig runConfig2 = MapController.runConfig;
                if (runConfig2 == null)
                {
                    throw new NullReferenceException();
                }
                int num6 = runConfig2.mapTierIndex;
                int num7 = num6 + 1;
                string text1 = num7.ToString();
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("tier", text1);
                if (objectArray1 == null)
                {
                    throw new NullReferenceException();
                }
                var obj26 = dictionary21;
                if (obj26 == null)
                {
                    throw new System.ArrayTypeMismatchException();
                }
                if (unchecked((uint)(objectArray1.Length)) <= 0)
                {
                    throw new IndexOutOfRangeException();
                }
                objectArray1[0x0] = dictionary21;
                if (localizedString1 == null)
                {
                    throw new NullReferenceException();
                }
                string text2 = localizedString1.GetLocalizedString(objectArray1);
                RunConfig runConfig3 = MapController.runConfig;
                if (runConfig3 == null)
                {
                    throw new NullReferenceException();
                }
                int num8 = runConfig3.mapTierIndex;
                TextMeshProUGUI textMeshProUgui1 = victoryScreen4.t_score;
                color1 = MyColorUtility.GetTierColor(num8);
                if (textMeshProUgui1 == null)
                {
                    throw new NullReferenceException();
                }
                float real16 = color1.r;
                float real17 = color1.g;
                float real18 = color1.b;
                float real19 = color1.a;
                float real20 = color1.r;
                float real21 = color1.g;
                float real22 = color1.b;
                float real23 = color1.a;
                textMeshProUgui1.color = new Color { r = real16, g = real17, b = real18, a = real19 };
                TextMeshProUGUI textMeshProUgui2 = victoryScreen4.t_score;
                string text3 = LocalizationUtility.GetLocalizedString("Game_RoundOver", "VICTORY_COMPLETED");
                string text4 = string.Concat(text2, "\n<size=50%>", text3);
                if (textMeshProUgui2 == null)
                {
                    throw new NullReferenceException();
                }
                textMeshProUgui2.text = text4;
                if (victoryScreen4.extraText == null)
                {
                    throw new NullReferenceException();
                }
                victoryScreen4.extraText.text = "";
                victoryScreen4.animatorTime = 0.0f;
                victoryScreen4.yRotation = 720.0f;
                WaitForSeconds waitForSeconds1 = new WaitForSeconds(1.0f);
                this.__2__current = waitForSeconds1;
                this.__1__state = 1;
                num4 = 1;
                return unchecked((byte)(num4)) != 0;
            }
        }
        // RVA: 0x57B410 VA: 0x18057B410 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
