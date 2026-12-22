// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5242

using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Rewired
{

    public sealed partial class InputManager : InputManager_Base
    {
        [global::System.NonSerialized] public bool ignoreRecompile; // 0x58
        // RVA: 0x38A360 VA: 0x18038A360 Slot: 4
        protected override void OnInitialized()
        {
            this.UnsubscribeEvents();
            UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.sceneLoaded += unityAction21; return;
        }
        // RVA: 0x38A350 VA: 0x18038A350 Slot: 5
        protected override void OnDeinitialized()
        {
            this.UnsubscribeEvents(); return;
        }
        // RVA: 0x38A2B0 VA: 0x18038A2B0 Slot: 6
        protected override void DetectPlatform()
        {
            this.scriptingBackend = ScriptingBackend.Mono;
            this.scriptingAPILevel = ScriptingAPILevel.Net20;
            this.editorPlatform = EditorPlatform.None;
            this.platform = Platform.Unknown;
            this.webplayerPlatform = WebplayerPlatform.None;
            this.isEditor = false;
            string text1 = UnityEngine.SystemInfo.deviceName;
            string text2 = UnityEngine.SystemInfo.deviceModel;
            this.platform = Platform.Windows;
            this.scriptingBackend = ScriptingBackend.IL2CPP;
            this.scriptingAPILevel = ScriptingAPILevel.NetStandard20;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        protected override void CheckRecompile()
        {
        }
        // RVA: 0x38A300 VA: 0x18038A300 Slot: 8
        protected override IExternalTools GetExternalTools()
        {
            ExternalTools externalTools1 = new ExternalTools();
            return externalTools1;
        }
        // RVA: 0x38A200 VA: 0x18038A200
        public bool CheckDeviceName(string searchPattern, string deviceName, string deviceModel)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Regex).TypeHandle);
            if (!(Regex.IsMatch(deviceName, searchPattern, RegexOptions.IgnoreCase)))
            {
                return Regex.IsMatch(deviceModel, searchPattern, RegexOptions.IgnoreCase); /* tail */
            }
            return true;
        }
        // RVA: 0x38A360 VA: 0x18038A360
        public void SubscribeEvents()
        {
            this.UnsubscribeEvents();
            UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.sceneLoaded += unityAction21; return;
        }
        // RVA: 0x38A410 VA: 0x18038A410
        public void UnsubscribeEvents()
        {
            UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.sceneLoaded -= unityAction21; return;
        }
        // RVA: 0x38A400 VA: 0x18038A400
        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            this.OnSceneLoaded(); return;
        }
        // RVA: 0x38A4A0 VA: 0x18038A4A0
        public InputManager() : base()
        {
        }
    }
}
