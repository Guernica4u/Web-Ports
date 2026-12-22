using System.Collections;
using System.Reflection;
using Rewired;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5469

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Settings___Saves
{

    public static partial class MonitorController
    {
        // RVA: 0x3E4DF0 VA: 0x1803E4DF0
        public static void UseMonitor(DisplayInfo display)
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return;
            Vector2Int pos = Screen.fullScreenMode == FullScreenMode.Windowed ? Vector2Int.zero : new Vector2Int(display.width / 2, display.height / 2);
            Screen.MoveMainWindowTo(display, pos);
        }
        // RVA: 0x3E4D30 VA: 0x1803E4D30
        public static int GetCurrentDisplayIndex()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return 0;
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);
            return displays.IndexOf(Screen.mainWindowDisplayInfo);
        }
    }
}
