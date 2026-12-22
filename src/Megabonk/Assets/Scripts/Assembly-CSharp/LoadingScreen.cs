// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5078

using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

using static __SharedBodyStubs;

public partial class LoadingScreen : MonoBehaviour
{
    public static string sceneName; // static @0x0
    public static string finalMapName; // static @0x8
    public Transform loadingBar; // 0x20
    public TextMeshProUGUI t_loading; // 0x28
    public static bool isLoading; // static @0x10
    // RVA: 0x56CB50 VA: 0x18056CB50
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.CloseAll();
        TextMeshProUGUI textMeshProUgui1 = this.t_loading;
        string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "LOADING");
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
        LoadingScreen.isLoading = true;
        LoadingScreen._LoadSceneAsync_d__8 obj5 = (global::LoadingScreen._LoadSceneAsync_d__8)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LoadingScreen._LoadSceneAsync_d__8));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)); return;
    }
    // RVA: 0x56CAB0 VA: 0x18056CAB0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
        LoadingScreen.isLoading = false;
    }
    // RVA: 0x56CB00 VA: 0x18056CB00
    public void OnDisable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
        LoadingScreen.isLoading = false;
    }
    // RVA: 0x56CA40 VA: 0x18056CA40
    public IEnumerator LoadSceneAsync()
    {
        LoadingScreen._LoadSceneAsync_d__8 obj3 = (global::LoadingScreen._LoadSceneAsync_d__8)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LoadingScreen._LoadSceneAsync_d__8));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x56C930 VA: 0x18056C930
    public static void LoadInstant()
    {
        RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
        string text1 = LoadingScreen.sceneName;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        string text2 = !MapController.isFinalBossStage ? text1 : LoadingScreen.finalMapName;
        RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
        SceneManager.LoadScene(text2, LoadSceneMode.Single); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LoadingScreen() : base()
    {
        {} return;
    }
    // RVA: 0x56CC90 VA: 0x18056CC90
    static LoadingScreen()
    {
        LoadingScreen.sceneName = "GeneratedMap";
        LoadingScreen.finalMapName = "FinalBossMap";
    }

    // iterator state machine for LoadSceneAsync (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _LoadSceneAsync_d__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public LoadingScreen __4__this; // 0x20
        public string _sceneToLoad_5__2; // 0x28
        public AsyncOperation _asyncLoad_5__3; // 0x30
        public float _timer_5__4; // 0x38
        public float _timeout_5__5; // 0x3c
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
        public _LoadSceneAsync_d__8(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x57A330 VA: 0x18057A330 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int num4;
            int num1 = this.__1__state;
            if (num1 == 0)
            {
                goto L_18057a6db;
            }
            if (num1 == 1)
            {
                goto L_18057a6dd;
            }
            object obj7 = num1;
            var obj8 = this.__4__this;
            goto L_18057a6de;
            L_18057a6dd:
            this.__1__state = -1;
            LoadingScreen loadingScreen1 = this.__4__this;
            L_18057a510:
            if (this._asyncLoad_5__3 != null)
            {
                goto L_18057a6df;
            }
            var obj10 = this._asyncLoad_5__3;
            L_18057a6da:
            throw new NullReferenceException();
            L_18057a6df:
            bool flag1 = (this._asyncLoad_5__3).isDone;
            if (flag1)
            {
                obj7 = flag1;
            }
            else
            {
                float real1 = this._timer_5__4;
                float real2 = Time.deltaTime;
                this._timer_5__4 = real2 + real1;
                if (loadingScreen1 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = loadingScreen1.loadingBar;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (transform1 != null)
                {
                    if (loadingScreen1.loadingBar == null)
                    {
                        throw new NullReferenceException();
                    }
                    Transform transform2 = loadingScreen1.loadingBar.transform;
                    if (this._asyncLoad_5__3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real3 = (this._asyncLoad_5__3).progress;
                    if (transform2 == null)
                    {
                        float real4 = real3 / 0.9f;
                        throw new NullReferenceException();
                    }
                    float real5 = real3 / 0.9f;
                    transform2.localScale = new Vector3 { x = real3 / 0.9f, y = 1.0f, z = 1.0f };
                    float real6 = real3 / 0.9f;
                }
                if (this._asyncLoad_5__3 == null)
                {
                    throw new NullReferenceException();
                }
                float real7 = (this._asyncLoad_5__3).progress;
                if (((real7) >= (0.9f)) != false)
                {
                    if (this._asyncLoad_5__3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    (this._asyncLoad_5__3).allowSceneActivation = true;
                }
                if ((this._timer_5__4 > this._timeout_5__5) == true)
                {
                    float real8 = this._timeout_5__5;
                    object obj13 = (object)(real8);
                    string text1 = string.Format("[LoadingScreen] Scene load stuck for {0} seconds! Scene='{1}'", obj13, this._sceneToLoad_5__2);
                    RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                    Debug.LogError(text1);
                    if (this._asyncLoad_5__3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    (this._asyncLoad_5__3).allowSceneActivation = false;
                    string text2 = this._sceneToLoad_5__2;
                    RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
                    SceneManager.LoadScene(text2, LoadSceneMode.Single);
                }
                else
                {
                    this.__2__current = null;
                    this.__1__state = 1;
                    num4 = 1;
                    return unchecked((byte)(num4)) != 0;
                }
            }
            L_18057a6de:
            num4 = 0;
            return unchecked((byte)(num4)) != 0;
            L_18057a6db:
            this.__1__state = -1;
            LoadingScreen loadingScreen2 = this.__4__this;
            RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
            this._sceneToLoad_5__2 = LoadingScreen.sceneName;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                string text3 = LoadingScreen.finalMapName;
                this._sceneToLoad_5__2 = text3;
            }
            string text4 = this._sceneToLoad_5__2;
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            AsyncOperation asyncOperation1 = SceneManager.LoadSceneAsync(text4);
            this._asyncLoad_5__3 = asyncOperation1;
            LoadingScreen.isLoading = true;
            if (this._asyncLoad_5__3 == null)
            {
                throw new NullReferenceException();
            }
            (this._asyncLoad_5__3).allowSceneActivation = false;
            this._timer_5__4 = 0.0f;
            this._timeout_5__5 = 30.0f;
            loadingScreen1 = loadingScreen2;
            goto L_18057a510;
        }
        // RVA: 0x57A6F0 VA: 0x18057A6F0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
