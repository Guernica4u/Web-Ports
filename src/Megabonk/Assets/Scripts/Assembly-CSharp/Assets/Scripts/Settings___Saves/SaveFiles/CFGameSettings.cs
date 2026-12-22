using System.Collections;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5471

using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    [Serializable]
    public partial class CFGameSettings : CFSettings
    {
        public int camera_shake = 1; // 0x10
        public float input_delay; // 0x14
        public int enemy_targeting_mode; // 0x18
        public float random_enemy_targeting; // 0x1c
        public int language; // 0x20
        public int show_tips; // 0x24
        public float minimap_size; // 0x28
        public int minimap_rotation; // 0x2c
        public int hp_bar_color; // 0x30
        public float crosshair_height; // 0x34
        public float crosshair_size; // 0x38
        public float crosshair_alpha; // 0x3c
        public int hide_leaderboards; // 0x40
        public int upload_score_to_leaderboard; // 0x44
        public int quick_reset; // 0x48
        public int debug_shrines; // 0x4c
        public int debug_fps; // 0x50
        public int debug_speed; // 0x54
        public int debug_ram; // 0x58
        public int debug_enemy_scaling; // 0x5c
        public int pege_mode; // 0x60
        public int unlock_all; // 0x64
        public int auto_select_upgrades; // 0x68
        public float auto_select_after_level; // 0x6c
        public int show_advanced_settings; // 0x70
        public int show_hud; // 0x74
        public int skip_chest_animation; // 0x78
        public int show_item_feed; // 0x7c
        public int skip_portal_animation; // 0x80
        public int enable_silver_pots; // 0x84
        public float quick_reset_time; // 0x88
        public int super_quick_resets; // 0x8c
        // RVA: 0x3D7770 VA: 0x1803D7770 Slot: 4
        public List<SettingHeader> GetHeaders() => new List<SettingHeader>
        {
            new SettingHeader(0, "GAME"), new SettingHeader(4, "UI"), new SettingHeader(9, "OTHER"), new SettingHeader(25, "ADVANCED"),
        };
        // RVA: 0x3D7A50 VA: 0x1803D7A50
        public CFGameSettings() : base()
        {
            this.input_delay = 2.0f;
            this.random_enemy_targeting = 0.75f;
            this.show_tips = 1;
            this.minimap_size = 1.35f;
            this.minimap_rotation = 1;
            this.crosshair_height = 0.5f;
            this.crosshair_size = 0.9f;
            this.crosshair_alpha = 1.0f;
            this.upload_score_to_leaderboard = 1;
            this.quick_reset = 1;
            this.auto_select_after_level = 200.0f;
            this.show_hud = 1;
            this.enable_silver_pots = 1;
            this.quick_reset_time = 1.0f;
        }
    }
}
