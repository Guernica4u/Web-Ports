using System.Collections;
using System.Reflection;
using Rewired;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5478

using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts._Data.Hats;
using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves
{

    [Serializable]
    public partial class ConfigSaveFile
    {
        public int settingsVersion = 2; // 0x10
        public bool hasSelectedLanguage; // 0x14
        public CFGameSettings cfGameSettings = new CFGameSettings(); // 0x18
        public CFVideoSettings cfVideoSettings = new CFVideoSettings(); // 0x20
        public CFAudioSettings cfAudioSettings; // 0x28
        public CFControlSettings cfControlSettings; // 0x30
        public CFVisualsSettings cfVisualsSettings; // 0x38
        public CFOtherSettings cfOtherSettings; // 0x40
        public ConfigSettingsExtra otherSettings; // 0x48
        public Preferences preferences; // 0x50
        // RVA: 0x4009C0 VA: 0x1804009C0
        public void Init()
        {
            if (this.preferences == null)
            {
                throw new NullReferenceException();
            }
            this.preferences.Init(); return;
        }
        // RVA: 0x4009E0 VA: 0x1804009E0
        public ConfigSaveFile()
        {
            this.cfAudioSettings = new CFAudioSettings { master_volume = 0.69f, music = 0.48f, game_sfx = 1f, ambience = 1f, ui = 1f, xp_and_gold = 1f };
            this.cfControlSettings = new CFControlSettings();
            this.cfVisualsSettings = new CFVisualsSettings { damage_numbers = 1, damage_flash = 1, low_hp_effects = 1, particle_opacity = 1f, particle_auto_opacity = 1, xp_gold_hud = 1 };
            this.cfOtherSettings = new CFOtherSettings();
            this.otherSettings = new ConfigSettingsExtra { lastSteamLanguage = "en" };
            this.preferences = new Preferences { characterSkins = new Dictionary<ECharacter, int>(), characterHats = new Dictionary<ECharacter, Assets.Scripts._Data.Hats.EHat>() };
        }
    }
}
