using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using System.Runtime.InteropServices;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4926

using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ConfigWarning : MonoBehaviour
{
    public GameObject overlay; // 0x20
    public TextMeshProUGUI t_warning; // 0x28
    public TextSizer textSizer; // 0x30
    [global::System.NonSerialized] public string configFilePath; // 0x38
    public static ConfigWarning Instance; // static @0x0
    // RVA: 0x515C70 VA: 0x180515C70
    public void Awake()
    {
        ConfigWarning configWarning1 = ConfigWarning.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (configWarning1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            ConfigWarning.Instance = this;
            return;
        }
    }
    // RVA: 0x515F60 VA: 0x180515F60
    public void OpenFile()
    {
        ExplorerUtility.OpenInFileExplorer(this.configFilePath); return;
    }
    // RVA: 0x515F70 VA: 0x180515F70
    public void RefreshFile()
    {
        if (this.overlay == null)
        {
            var obj1 = this.overlay;
        }
        else
        {
            this.overlay.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                saveManager1.Load(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515EB0 VA: 0x180515EB0
    public void LoadBackup()
    {
        if (this.overlay == null)
        {
            var obj1 = this.overlay;
        }
        else
        {
            this.overlay.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                saveManager1.Load(true); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x516020 VA: 0x180516020
    public void ResetFile()
    {
        if (AlwaysUi.Instance == null)
        {
            var obj9 = AlwaysUi.Instance;
        }
        else
        {
            DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
            string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            string text2 = this.configFilePath;
            RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
            string text3 = Path.GetFileName(text2);
            if (dictionary21 != null)
            {
                dictionary21.Add("file", text3);
                string text4 = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_RESET_WARNING", dictionary21);
                Action action1 = new Action(this._ResetFile_b__9_0);
                if (dynamicWindows1 != null)
                {
                    dynamicWindows1.NewWindowPrompt(text1, text4, action1);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515D80 VA: 0x180515D80
    public void IgnoreWarning()
    {
        if (AlwaysUi.Instance == null)
        {
            AlwaysUi alwaysUi1 = AlwaysUi.Instance;
        }
        else
        {
            DynamicWindows dynamicWindows1 = AlwaysUi.Instance.dynamicWindows;
            string text1 = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
            string text2 = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_IGNORE_WARNING");
            Action action1 = new Action(this._IgnoreWarning_b__10_0);
            if (dynamicWindows1 != null)
            {
                dynamicWindows1.NewWindowPrompt(text1, text2, action1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x516280 VA: 0x180516280
    public void ShowWarning(string e, string filePath)
    {
        ConfigWarning._ShowWarningCoroutine_d__12 obj1 = (global::ConfigWarning._ShowWarningCoroutine_d__12)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ConfigWarning._ShowWarningCoroutine_d__12));
        obj1.__1__state = 0;
        obj1.__4__this = this;
        obj1.e = e;
        obj1.filepath = filePath;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj1)); return;
    }
    // RVA: 0x5161F0 VA: 0x1805161F0
    public IEnumerator ShowWarningCoroutine(string e, string filepath)
    {
        yield return null;
        LanguageStartup.SetSystemLanguage();
        this.overlay.SetActive(true);
        this.configFilePath = filepath;
        var args = new Dictionary<string, string> { { "error", "\n\n<color=red><size=85%>" + e + "\n" + filepath + "</size></color>" } };
        this.t_warning.text = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_MSG", args);
        this.textSizer.Refresh();
        this.textSizer.Recalculate();
        UiUtility.RebuildUi(this.transform);
    }
    // RVA: 0x515D50 VA: 0x180515D50
    public void HideWarning()
    {
        if (this.overlay == null)
        {
            throw new NullReferenceException();
        }
        this.overlay.SetActive(false); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ConfigWarning() : base()
    {
        {} return;
    }
    // RVA: 0x516520 VA: 0x180516520
    public void _ResetFile_b__9_0()
    {
        if (File.Exists(this.configFilePath))
        {
            File.Delete(this.configFilePath);
        }
        Sv2_SyncPersistentData();
        if (this.overlay == null)
        {
            var obj1 = this.overlay;
        }
        else
        {
            this.overlay.SetActive(false);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                saveManager1.Load(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x516320 VA: 0x180516320
    public void _IgnoreWarning_b__10_0()
    {
        unsafe
        {
            object obj3;
            if (this.overlay == null)
            {
                obj3 = this.overlay;
            }
            else
            {
                this.overlay.SetActive(false);
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 != null)
                {
                    SaveManager saveManager2 = SaveManager.__field_Instance;
                    ConfigSaveFile configSaveFile1 = new ConfigSaveFile();
                    saveManager2.config = configSaveFile1;
                    ProgressionSaveFile progressionSaveFile1 = new ProgressionSaveFile();
                    saveManager2.progression = progressionSaveFile1;
                    StatsSaveFile statsSaveFile1 = new StatsSaveFile();
                    saveManager2.stats = statsSaveFile1;
                    if (saveManager2.config == null)
                    {
                        obj3 = saveManager2.config;
                    }
                    else
                    {
                        saveManager2.config.Init();
                        if (saveManager2.progression == null)
                        {
                            obj3 = saveManager2.progression;
                        }
                        else
                        {
                            saveManager2.progression.Init();
                            if (saveManager2.stats == null)
                            {
                                obj3 = saveManager2.stats;
                            }
                            else
                            {
                                saveManager2.stats.Init();
                                SaveManager.loaded = true;
                                Action action1 = SaveManager.A_SavesLoaded;
                                if (action1 != null)
                                {
                                    action1.Invoke();
                                }
                                saveManager2.usingNoSave = true;
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }

    // iterator state machine for ShowWarningCoroutine (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _ShowWarningCoroutine_d__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ConfigWarning __4__this; // 0x20
        public string filepath; // 0x28
        public string e; // 0x30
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
        public _ShowWarningCoroutine_d__12(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x52C910 VA: 0x18052C910 Slot: 6
        bool IEnumerator.MoveNext()
        {
            if (this.web == null) this.web = this.__4__this.ShowWarningCoroutine(this.e, this.filepath);
            bool more = this.web.MoveNext();
            this.__2__current = more ? this.web.Current : null;
            return more;
        }
        // RVA: 0x52CBD0 VA: 0x18052CBD0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
