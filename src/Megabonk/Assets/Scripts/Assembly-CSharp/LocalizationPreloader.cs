using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4844

using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class LocalizationPreloader : MonoBehaviour
{
    [global::System.NonSerialized] public float startedLoadingTablesTime; // 0x20
    public List<string> tableNamesToPreload; // 0x28
    [global::System.NonSerialized] public float timeoutAtTime; // 0x30
    [global::System.NonSerialized] public bool startedLoading; // 0x34
    // RVA: 0x508490 VA: 0x180508490
    public void Start()
    {
        float real1 = Time.time;
        this.timeoutAtTime = real1 + 15.0f;
        LocalizationPreloader._LoadStringTablesCoroutine_d__4 obj3 = (global::LocalizationPreloader._LoadStringTablesCoroutine_d__4)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LocalizationPreloader._LoadStringTablesCoroutine_d__4));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
    }
    // RVA: 0x508420 VA: 0x180508420
    public IEnumerator LoadStringTablesCoroutine()
    {
        LocalizationPreloader._LoadStringTablesCoroutine_d__4 obj3 = (global::LocalizationPreloader._LoadStringTablesCoroutine_d__4)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::LocalizationPreloader._LoadStringTablesCoroutine_d__4));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x508520 VA: 0x180508520
    public void Update()
    {
        float real1 = Time.time;
        if (((real1) > (this.timeoutAtTime)) == false)
        {
            return;
        }
        if (this.startedLoading)
        {
            return;
        }
        MyLogger.LogErrorInBuild("Localization preloading timed out after 15 seconds. Proceeding to Main Menu without preloading all tables.", null);
        this.LoadMain(); return;
    }
    // RVA: 0x5083B0 VA: 0x1805083B0
    public void LoadMain()
    {
        if (!(this.startedLoading))
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("MainMenu");
            this.startedLoading = true;
        }
    }
    // RVA: 0x508580 VA: 0x180508580
    public LocalizationPreloader() : base()
    {
        // serialized in BootScene; these are the constructor's defaults
        this.tableNamesToPreload = new List<string> { "Main Menu", "MainMenuOther", "SettingsUi", "Other", "Enemies", "Items", "Weapons" };
    }

    // iterator state machine for LoadStringTablesCoroutine (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _LoadStringTablesCoroutine_d__4 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public LocalizationPreloader __4__this; // 0x20
        public List<string>.Enumerator __7__wrap1; // 0x28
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
        public _LoadStringTablesCoroutine_d__4(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x513CB0 VA: 0x180513CB0 Slot: 5
        void IDisposable.Dispose() { }
        // RVA: 0x513890 VA: 0x180513890 Slot: 6
        bool IEnumerator.MoveNext()
        {
            var self = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__2__current = LocalizationSettings.InitializationOperation;
                    this.__1__state = 1;
                    return true;
                case 1:
                    self.startedLoadingTablesTime = Time.time;
                    this.__7__wrap1 = self.tableNamesToPreload.GetEnumerator();
                    break;
                case 2: break;
                default: return false;
            }
            if (this.__7__wrap1.MoveNext())
            {
                this.__2__current = LocalizationSettings.StringDatabase.GetTableAsync(this.__7__wrap1.Current);
                this.__1__state = 2;
                return true;
            }
            this.__1__state = -1;
            Debug.Log("All localization tables preloaded. Elapsed time: " + (int)(Time.time - self.startedLoadingTablesTime) + " seconds.");
            self.LoadMain();
            return false;
        }
        // RVA: 0x513D40 VA: 0x180513D40
        public void __m__Finally1()
        {
            this.__1__state = -1;
            (this.__7__wrap1).Dispose(); return;
        }
        // RVA: 0x513C70 VA: 0x180513C70 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
