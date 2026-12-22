using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5166

using Assets.Scripts.Game;
using Assets.Scripts.Managers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TransitionUI : MonoBehaviour
{
    public RawImage overlay; // 0x20
    [global::System.NonSerialized] public float transitionTime; // 0x28
    public static TransitionUI Instance; // static @0x0
    public bool isTransitioning; // 0x2c
    public static Action A_transitionEnd; // static @0x8
    public static Action A_transitionStart; // static @0x10
    public static Action A_MapTransitionStart; // static @0x18
    [global::System.NonSerialized] public string sceneMainMenuName; // 0x30
    [global::System.NonSerialized] public float fadeInTime; // 0x38
    // RVA: 0x392AB0 VA: 0x180392AB0
    public void Awake()
    {
        TransitionUI transitionUi1 = TransitionUI.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transitionUi1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            TransitionUI.Instance = this;
            if (this.overlay != null)
            {
                this.overlay.enabled = true;
                if (this.overlay != null)
                {
                    this.overlay.CrossFadeAlpha(0f, 0f, true);
                    UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnNewSceneLoaded);
                    RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
                    SceneManager.sceneLoaded += unityAction21; return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x393050 VA: 0x180393050
    public void Start()
    {
        if (Testing.isTesting)
        {
            return;
        }
        TransitionUI transitionUi1 = TransitionUI.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transitionUi1 != this)
        {
            return;
        }
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        this.overlay.CrossFadeAlpha(1.0f, 0f, true);
        IEnumerator enumerator1 = this.EndTransition();
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator1)); return;
    }
    // RVA: 0x392D80 VA: 0x180392D80
    public void LoadMenu()
    {
        this.StartLoadingMap(this.sceneMainMenuName); return;
    }
    // RVA: 0x392D90 VA: 0x180392D90
    public void StartLoadingMap(string mapName)
    {
        SaveManager sm = SaveManager.__field_Instance;
        if (mapName != this.sceneMainMenuName && GameManager.Instance != null && MapController.index == 0 && sm != null && sm.config.cfGameSettings.super_quick_resets == 1)
        {
            LoadingScreen.LoadInstant();
            return;
        }
        this.StartCoroutine(this.DoTransition(() => UnityEngine.SceneManagement.SceneManager.LoadScene(mapName), this.transitionTime, 0.5f));
        TransitionUI.A_MapTransitionStart?.Invoke();
    }
    // RVA: 0x393020 VA: 0x180393020
    public void StartTransition(Action action, float transitionTime = 0.5f, float delay = 0.5f)
    {
        IEnumerator enumerator1 = this.DoTransition(action, transitionTime, delay);
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(enumerator1)); return;
    }
    // RVA: 0x392C40 VA: 0x180392C40
    public IEnumerator DoTransition(Action action, float newTransitionTime, float delay = 0.5f)
    {
        TransitionUI._DoTransition_d__13 obj9 = (global::TransitionUI._DoTransition_d__13)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::TransitionUI._DoTransition_d__13));
        obj9.__1__state = 0;
        obj9.__4__this = this;
        obj9.action = action;
        obj9.newTransitionTime = newTransitionTime;
        obj9.delay = delay;
        return obj9;
    }
    // RVA: 0x392CF0 VA: 0x180392CF0
    public IEnumerator EndTransition()
    {
        TransitionUI._EndTransition_d__15 obj3 = (global::TransitionUI._EndTransition_d__15)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::TransitionUI._EndTransition_d__15));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x393140 VA: 0x180393140
    public void StopTransition()
    {
        this.isTransitioning = false;
    }
    // RVA: 0x392D70 VA: 0x180392D70
    public bool IsTransitioning()
    {
        return this.isTransitioning;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnNewSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
    }
    // RVA: 0x392D60 VA: 0x180392D60
    public float GetTransitionTime()
    {
        return this.transitionTime;
    }
    // RVA: 0x393150 VA: 0x180393150
    public TransitionUI() : base()
    {
        this.transitionTime = 0.5f;
        this.sceneMainMenuName = "MainMenu";
        this.fadeInTime = 1.0f;
        {} return;
    }

    public sealed partial class __c__DisplayClass11_0
    {
        public string mapName; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass11_0() : base()
        {
        }
        // RVA: 0x393690 VA: 0x180393690
        public void _StartLoadingMap_b__0()
        {
            string text1 = this.mapName;
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene(text1); return;
        }
    }

    // iterator state machine for DoTransition (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoTransition_d__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public TransitionUI __4__this; // 0x20
        public float newTransitionTime; // 0x28
        public float delay; // 0x2c
        public Action action; // 0x30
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
        public _DoTransition_d__13(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x3931B0 VA: 0x1803931B0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                TransitionUI.A_transitionStart?.Invoke();
                this.__4__this.isTransitioning = true;
                this.__4__this.overlay.CrossFadeAlpha(1f, this.newTransitionTime, false);
                this.__2__current = new WaitForSeconds(this.newTransitionTime);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                this.__2__current = new WaitForSeconds(this.delay);
                this.__1__state = 2;
                return true;
            }
            if (state == 2)
            {
                this.__1__state = -1;
                if (this.__4__this.isTransitioning && this.action != null) this.action.Invoke();
                this.__4__this.isTransitioning = false;
                this.__2__current = null;
                this.__1__state = 3;
                return true;
            }
            if (state == 3)
            {
                this.__1__state = -1;
                this.__2__current = this.__4__this.EndTransition();
                this.__1__state = 4;
                return true;
            }
            if (state != 4) return false;

            this.__1__state = -1;
            return false;
        }
        // RVA: 0x3933D0 VA: 0x1803933D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for EndTransition (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _EndTransition_d__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public TransitionUI __4__this; // 0x20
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
        public _EndTransition_d__15(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x393410 VA: 0x180393410 Slot: 6
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                this.__4__this.overlay.CrossFadeAlpha(0f, this.__4__this.fadeInTime, false);
                this.__2__current = new WaitForSeconds(this.__4__this.fadeInTime);
                this.__1__state = 1;
                return true;
            }
            if (state != 1) return false;

            this.__1__state = -1;
            TransitionUI.A_transitionEnd?.Invoke();
            return false;
        }
        // RVA: 0x393520 VA: 0x180393520 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
