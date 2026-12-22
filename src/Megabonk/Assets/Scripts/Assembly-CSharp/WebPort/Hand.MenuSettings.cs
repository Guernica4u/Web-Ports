using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Rewired;
using UnityEngine;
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

// Hand-ported settings / options menu (recovered bodies + disassembly).
// WebGL: resolution / monitor / fullscreen changes make no sense in a browser canvas and are no-ops there.
public partial class CurrentSettings
{
    private static bool IsWeb => Application.platform == RuntimePlatform.WebGLPlayer;

    public sealed partial class _DoUpdateResolution_d__17
    {
    }

    public sealed partial class _DoUpdateTargetMonitor_d__22
    {
    }

    public sealed partial class _MoveToPrimaryDisplay_d__27
    {
    }
}

namespace Assets.Scripts.Settings___Saves
{
    public static partial class MonitorController
    {
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
    public static partial class ConfigSettingsUtility
    {
    }

    public partial class CFGameSettings
    {
    }

    public partial class CFControlSettings
    {
    }
}

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves
{
    public partial class ConfigSaveFile
    {
    }
}

public partial class Settings
{
}

public partial class SettingsHeaderMonoObject
{
}

public partial class BetterSetting
{
}

public partial class ResolutionWindow
{
}
