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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5470

using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    public partial class CFControlSettings : CFSettings
    {
        public float sensitivity; // 0x10
        public float look_smoothing; // 0x14
        public float controller_sensitivity; // 0x18
        public int inverted_horizontal_axis; // 0x1c
        public int inverted_vertical_axis; // 0x20
        public int hold_crouch; // 0x24
        public int hold_aim; // 0x28
        public int rotate_camera_with_arrow_keys; // 0x2c
        public int select_upgrades_with_number_keys; // 0x30
        public string keyboard_move_forward; // 0x38
        public string keyboard_move_backward; // 0x40
        public string keyboard_move_left; // 0x48
        public string keyboard_move_right; // 0x50
        public string keyboard_jump; // 0x58
        public string keyboard_interact; // 0x60
        public string keyboard_slide; // 0x68
        public string keyboard_aim; // 0x70
        public string keyboard_quick_reset; // 0x78
        public string map_overlay; // 0x80
        public int controller; // 0x88
        public float controller_vibration; // 0x8c
        public string controller_jump; // 0x90
        public string controller_interact; // 0x98
        public string controller_slide; // 0xa0
        public string controller_aim; // 0xa8
        public string controller_quick_reset; // 0xb0
        public string controller_map_overlay; // 0xb8
        public int pause_on_controller_disconnect; // 0xc0
        public int space_navigation; // 0xc4
        public int horizontal_navigation; // 0xc8
        public string keyboard_jump_ignore_extra_jumps; // 0xd0
        public string keyboard_hold_to_wallrun; // 0xd8
        // RVA: 0x3D7100 VA: 0x1803D7100 Slot: 4
        public List<SettingHeader> GetHeaders() => new List<SettingHeader>
        {
            new SettingHeader(0, "GENERAL"), new SettingHeader(9, "KEYBOARD INPUT"), new SettingHeader(19, "CONTROLLER INPUT"), new SettingHeader(27, "EXTRA"), new SettingHeader(30, "ADVANCED"),
        };
        // RVA: 0x3D7470 VA: 0x1803D7470
        public CFControlSettings() : base()
        {
            this.sensitivity = 1.0f;
            this.look_smoothing = 0.6f;
            this.controller_sensitivity = 3.2f;
            this.hold_crouch = 1;
            this.select_upgrades_with_number_keys = 1;
            this.keyboard_move_forward = "Move Vertical";
            this.keyboard_move_backward = "Move Vertical";
            this.keyboard_move_left = "Move Horizontal";
            this.keyboard_move_right = "Move Horizontal";
            this.keyboard_jump = "Jump";
            this.keyboard_interact = "Interact";
            this.keyboard_slide = "Slide";
            this.keyboard_aim = "Aim";
            this.keyboard_quick_reset = "QuickReset";
            this.map_overlay = "MapOverlay";
            this.controller_vibration = 1.0f;
            this.controller_jump = "Jump";
            this.controller_interact = "Interact";
            this.controller_slide = "Slide";
            this.controller_aim = "Aim";
            this.controller_quick_reset = "QuickReset";
            this.controller_map_overlay = "MapOverlay";
            this.pause_on_controller_disconnect = 1;
            this.space_navigation = 1;
            this.keyboard_jump_ignore_extra_jumps = "Jump Bhop";
            this.keyboard_hold_to_wallrun = "Wallrun";
        }
    }
}
