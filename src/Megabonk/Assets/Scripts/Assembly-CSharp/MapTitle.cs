using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4964

using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MapTitle : MonoBehaviour
{
    [global::System.NonSerialized] public float delay; // 0x20
    [global::System.NonSerialized] public float visibleTime; // 0x24
    [global::System.NonSerialized] public float fadeTime; // 0x28
    public TextMeshProUGUI t_title; // 0x30
    public TextMeshProUGUI t_description; // 0x38
    public TextMeshProUGUI t_tier; // 0x40
    public CanvasGroup titleCanvasGroup; // 0x48
    [global::System.NonSerialized] public float alphaTimer; // 0x50
    public StageData testStage; // 0x58
    public LocalizedString cryptTitle; // 0x60
    public LocalizedString cryptDesc; // 0x68
    [global::System.NonSerialized] public bool started; // 0x70
    [global::System.NonSerialized] public RunConfig runConfig; // 0x78
    [global::System.NonSerialized] public int numTimesShowed; // 0x80
    [global::System.NonSerialized] public float totalTimer; // 0x84
    [global::System.NonSerialized] public bool hasPlayedSfx; // 0x88
    [global::System.NonSerialized] public bool isFading; // 0x89
    [global::System.NonSerialized] public bool isTyping; // 0x8a
    [global::System.NonSerialized] public int numDescriptionsShowed; // 0x8c
    public AudioSource textSfx; // 0x90
    public RandomSfx letterSfx; // 0x98
    [global::System.NonSerialized] public bool done; // 0xa0
    // RVA: 0x53C770 VA: 0x18053C770
    public void StartAnimation()
    {
        object obj4;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (MapController.isFinalBossStage)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_18053ca5f;
        }
        L_18053ca5e:
        throw new NullReferenceException();
        L_18053ca5f:
        gameObject1.SetActive(true);
        this.started = true;
        this.done = false;
        this.totalTimer = 0.0f;
        this.alphaTimer = 0.0f;
        this.isFading = false;
        this.isTyping = false;
        this.hasPlayedSfx = false;
        if (this.t_description == null)
        {
            throw new NullReferenceException();
        }
        this.t_description.text = string.Empty;
        RunConfig runConfig1 = MapController.runConfig;
        this.runConfig = runConfig1;
        if (this.runConfig == null)
        {
            return;
        }
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 == null)
        {
            throw new NullReferenceException();
        }
        if ((MapController.__field_currentMap).eMap == EMap.Graveyard)
        {
            if (this.numTimesShowed <= 0)
            {
                if (this.t_tier == null)
                {
                    throw new NullReferenceException();
                }
                this.t_tier.text = string.Empty;
                if (this.cryptTitle == null)
                {
                    throw new NullReferenceException();
                }
                TextMeshProUGUI textMeshProUgui1 = this.t_title;
                string text1 = this.cryptTitle.GetLocalizedString();
                if (textMeshProUgui1 == null)
                {
                    throw new NullReferenceException();
                }
                textMeshProUgui1.text = text1;
            }
            else
            {
                this.SetMapText();
            }
            this.numTimesShowed += 1;
        }
        else
        {
            this.SetMapText();
        }
        if (this.titleCanvasGroup == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.titleCanvasGroup.transform;
        Vector3 vector31 = Vector3.one * 0.8f;
        float real1 = Vector3.one.y * 0.8f;
        float real2 = Vector3.one.z * 0.8f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        float real5 = (Vector3.one * 0.8f).x;
        Vector3 vector32 = Vector3.one * 0.8f;
        transform1.localScale = new Vector3 { x = real5, y = real1, z = real2 };
        if (this.titleCanvasGroup == null)
        {
            throw new NullReferenceException();
        }
        this.titleCanvasGroup.alpha = 0f;
        this.alphaTimer = 0.0f;
    }
    // RVA: 0x53C480 VA: 0x18053C480
    public void SetGraveyardText()
    {
        int num1 = this.numTimesShowed;
        if (num1 <= 0)
        {
            object obj3;
            if (this.t_tier == null)
            {
                obj3 = this.t_tier;
            }
            else
            {
                this.t_tier.text = string.Empty;
                if (this.cryptTitle == null)
                {
                    obj3 = this.cryptTitle;
                }
                else
                {
                    TextMeshProUGUI textMeshProUgui1 = this.t_title;
                    string text1 = this.cryptTitle.GetLocalizedString();
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        this.numTimesShowed += 1;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        this.SetMapText();
        this.numTimesShowed += 1;
    }
    // RVA: 0x53C520 VA: 0x18053C520
    public void SetMapText()
    {
        unsafe
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_tier;
            LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
            object[] objectArray1 = new object[1];
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            if (this.runConfig == null)
            {
                RunConfig runConfig1 = this.runConfig;
            }
            else
            {
                int num1 = this.runConfig.mapTierIndex;
                int num2 = num1 + 1;
                string text1 = num2.ToString();
                if (dictionary21 != null)
                {
                    dictionary21.Add("tier", text1);
                    if (objectArray1 != null)
                    {
                        var obj11 = dictionary21;
                        if (obj11 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString1 != null)
                        {
                            string text2 = localizedString1.GetLocalizedString(objectArray1);
                            if (textMeshProUgui1 != null)
                            {
                                textMeshProUgui1.text = text2;
                                if (this.runConfig == null)
                                {
                                    var obj14 = this.runConfig;
                                }
                                else
                                {
                                    int num3 = this.runConfig.mapTierIndex;
                                    TextMeshProUGUI textMeshProUgui2 = this.t_tier;
                                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                    Color color1 = MyColorUtility.GetTierColor(num3);
                                    if (textMeshProUgui2 == null)
                                    {
                                        float real1 = color1.a;
                                        float real2 = color1.b;
                                        float real3 = color1.g;
                                        float real4 = color1.r;
                                    }
                                    else
                                    {
                                        float real5 = color1.r;
                                        float real6 = color1.g;
                                        float real7 = color1.b;
                                        float real8 = color1.a;
                                        float real9 = color1.r;
                                        float real10 = color1.g;
                                        float real11 = color1.b;
                                        float real12 = color1.a;
                                        textMeshProUgui2.color = new Color { r = real5, g = real6, b = real7, a = real8 };
                                        TextMeshProUGUI textMeshProUgui3 = this.t_title;
                                        string text3 = this.GetTitle();
                                        if (textMeshProUgui3 != null)
                                        {
                                            textMeshProUgui3.text = text3;
                                            return;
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
    }
    // RVA: 0x53CAE0 VA: 0x18053CAE0
    public void Update()
    {
        if (this.done)
        {
            return;
        }
        if (!this.started)
        {
            return;
        }
        float real1 = this.totalTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = real1 + MyTime.deltaTime;
        this.totalTimer = real2;
        if ((this.delay > real2) == true)
        {
            float real3 = this.delay;
        }
        else
        {
            float real27;
            if (!(this.hasPlayedSfx))
            {
                goto L_18053cf22;
            }
            float real4 = this.delay;
            L_18053cbbc:
            if (((1.0f) > (this.alphaTimer)) != false)
            {
                goto L_18053cf24;
            }
            L_18053ccc5:
            if (this.titleCanvasGroup != null)
            {
                goto L_18053cf26;
            }
            var obj13 = this.titleCanvasGroup;
            L_18053cf21:
            throw new NullReferenceException();
            L_18053cf26:
            Transform transform1 = this.titleCanvasGroup.transform;
            if (this.titleCanvasGroup == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = this.titleCanvasGroup.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.localScale;
            object obj23 = Vector3.one;
            float real5 = vector31.z;
            float real6 = Vector3.one.y;
            float real7 = Vector3.one.x;
            float real8 = Vector3.one.z;
            float real9 = vector31.x;
            float real10 = vector31.y;
            Vector3 vector32 = Vector3.one;
            float real11 = MyTime.deltaTime * 0.75f;
            float real12 = (0f > real11) == true ? 0f : ((real11) > (1.0f)) == false ? real11 : 1.0f;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            obj23 = (vector32.x - real9) * real12 + real9;
            float real15 = (vector32.x - real9) * real12 + real9;
            transform1.localScale = new Vector3 { x = real15, y = (real6 - real10) * real12 + real10, z = (real8 - real5) * real12 + real5 };
            float real16 = this.fadeTime + this.delay + this.visibleTime;
            if (((this.totalTimer) > (real16)) == false)
            {
                float real17 = this.totalTimer;
            }
            else
            {
                this.isFading = true;
                if ((this.alphaTimer > 0f) == false)
                {
                    float real18 = this.alphaTimer;
                }
                else
                {
                    float real19 = this.alphaTimer;
                    float real20 = real19 - MyTime.deltaTime / this.fadeTime;
                    float real21 = (0f > real20) == true ? 0f : ((real20) > (1.0f)) == false ? real20 : 1.0f;
                    this.alphaTimer = real21;
                    CanvasGroup canvasGroup1 = this.titleCanvasGroup;
                    float real22 = Easing.InOutQuad(real21);
                    if (canvasGroup1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    canvasGroup1.alpha = real22;
                }
                if (((0f) >= (this.alphaTimer)) != false)
                {
                    this.done = true;
                    GameObject gameObject1 = this.gameObject;
                    if (gameObject1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    gameObject1.SetActive(false);
                }
            }
            goto L_18053cf25;
            L_18053cf24:
            if (this.isFading)
            {
                goto L_18053ccc5;
            }
            float real23 = this.alphaTimer;
            float real24 = MyTime.deltaTime / this.fadeTime + real23;
            float real25 = (0f > real24) == true ? 0f : ((real24) > (1.0f)) == false ? real24 : 1.0f;
            this.alphaTimer = real25;
            CanvasGroup canvasGroup2 = this.titleCanvasGroup;
            float real26 = Easing.InOutQuad(real25);
            if (canvasGroup2 == null)
            {
                throw new NullReferenceException();
            }
            canvasGroup2.alpha = real26;
            if (((this.alphaTimer) >= (0.3f)) == false)
            {
                real27 = this.alphaTimer;
                goto L_18053ccc5;
            }
            if (this.isTyping)
            {
                real27 = this.alphaTimer;
                goto L_18053ccc5;
            }
            MapTitle._TypeDescription_d__22 obj28 = (global::MapTitle._TypeDescription_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapTitle._TypeDescription_d__22));
            obj28.__1__state = 0;
            obj28.__4__this = this;
            Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj28)));
            goto L_18053ccc5;
            L_18053cf25:
            goto L_18053cf23;
            L_18053cf22:
            this.hasPlayedSfx = true;
            if (this.textSfx == null)
            {
                throw new NullReferenceException();
            }
            this.textSfx.Play();
            goto L_18053cbbc;
            L_18053cf23: ;
        }
    }
    // RVA: 0x53CA70 VA: 0x18053CA70
    public IEnumerator TypeDescription()
    {
        MapTitle._TypeDescription_d__22 obj3 = (global::MapTitle._TypeDescription_d__22)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::MapTitle._TypeDescription_d__22));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x53C230 VA: 0x18053C230
    public string GetTitle()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                object obj10;
                LocalizedString localizedString1 = LocalizationUtility.GetLocalizedStringReference("Maps", "MAP_RIFT");
                object[] objectArray1 = new object[1];
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                if (this.runConfig == null)
                {
                    obj10 = this.runConfig;
                }
                else if (this.runConfig.mapData == null)
                {
                    obj10 = this.runConfig.mapData;
                }
                else
                {
                    string text1 = this.runConfig.mapData.GetName();
                    if (dictionary21 != null)
                    {
                        dictionary21.Add("mapname", text1);
                        if (objectArray1 != null)
                        {
                            var obj12 = dictionary21;
                            if (obj12 == null)
                            {
                                throw new System.ArrayTypeMismatchException();
                            }
                            if (unchecked((uint)(objectArray1.Length)) <= 0)
                            {
                                throw new IndexOutOfRangeException();
                            }
                            objectArray1[0x0] = dictionary21;
                            if (localizedString1 != null)
                            {
                                string text2 = localizedString1.GetLocalizedString(objectArray1);
                                return text2;
                            }
                        }
                    }
                }
            }
            else
            {
                StageData stageData1 = MapController.__field_currentStage;
                if (stageData1 != null)
                {
                    string text3 = stageData1.GetName();
                    return text3;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x53C0A0 VA: 0x18053C0A0
    public string GetDescription()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        MapData mapData1 = MapController.__field_currentMap;
        if (mapData1 != null)
        {
            goto L_18053c22b;
        }
        L_18053c22a:
        throw new NullReferenceException();
        L_18053c22b:
        if ((MapController.__field_currentMap).eMap == EMap.Graveyard)
        {
            int num1 = this.numDescriptionsShowed;
            this.numDescriptionsShowed += 1;
            if (num1 == 0)
            {
                if (this.cryptDesc == null)
                {
                    throw new NullReferenceException();
                }
                return this.cryptDesc.GetLocalizedString(); /* tail */
            }
        }
        if (MapController.isFinalBossStage)
        {
            return "???";
        }
        StageData stageData1 = MapController.__field_currentStage;
        if (stageData1 == null)
        {
            throw new NullReferenceException();
        }
        return stageData1.GetDescription(); /* tail */
    }
    // RVA: 0x53CF30 VA: 0x18053CF30
    public MapTitle() : base()
    {
        this.delay = 0.5f;
        this.visibleTime = 2.0f;
        this.fadeTime = 2.0f;
        {} return;
    }

    // iterator state machine for TypeDescription (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _TypeDescription_d__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public MapTitle __4__this; // 0x20
        public string _description_5__2; // 0x28
        public int _i_5__3; // 0x30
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
        public _TypeDescription_d__22(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x546550 VA: 0x180546550 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                MapTitle mapTitle = this.__4__this;
                mapTitle.isTyping = true;
                string description;
                if (MapController.__field_currentMap.eMap == EMap.Graveyard && mapTitle.numDescriptionsShowed++ == 0)
                {
                    description = mapTitle.cryptDesc.GetLocalizedString();
                }
                else if (MapController.isFinalBossStage)
                {
                    description = "???";
                }
                else
                {
                    description = MapController.__field_currentStage.GetDescription();
                }
                this._description_5__2 = description;
                mapTitle.t_description.text = "";
                mapTitle.t_description.gameObject.SetActive(true);
                this._i_5__3 = 0;
            }
            else if (state == 1)
            {
                this._i_5__3++;
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this._i_5__3 >= this._description_5__2.Length) return false;
            MapTitle owner = this.__4__this;
            owner.t_description.text += this._description_5__2[this._i_5__3].ToString();
            owner.letterSfx.Play(0f, 1f);
            this.__2__current = new WaitForSeconds(0.05f);
            this.__1__state = 1;
            return true;
        }
        // RVA: 0x5468D0 VA: 0x1805468D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
