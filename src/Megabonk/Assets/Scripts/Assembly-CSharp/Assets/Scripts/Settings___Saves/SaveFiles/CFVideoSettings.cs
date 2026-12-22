using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5473

using System;
using System.Collections.Generic;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    public partial class CFVideoSettings : CFSettings
    {
        public int resolution = -1; // 0x10
        public int target_monitor; // 0x14
        public int fullscreen_mode = 1; // 0x18
        public int vsync = 1; // 0x1c
        public float fps_limit; // 0x20
        public float fov; // 0x24
        public float camera_distance; // 0x28
        public int grass_quality; // 0x2c
        public int shadow_quality; // 0x30
        public int shadow_resolution; // 0x34
        public int anti_aliasing; // 0x38
        public int soft_particles; // 0x3c
        public int bloom; // 0x40
        public int motion_blur; // 0x44
        public int ambient_occlusion; // 0x48
        // RVA: 0x3D7AD0 VA: 0x1803D7AD0 Slot: 4
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "SCREEN"), new SettingHeader(7, "GRAPHICS") };
        // RVA: 0x3D7C80 VA: 0x1803D7C80
        public CFVideoSettings() : base()
        {
            this.fps_limit = 144.0f;
            this.fov = 85.0f;
            this.grass_quality = 1;
            this.shadow_quality = 1;
            this.soft_particles = 1;
            this.bloom = 1;
            this.ambient_occlusion = 1;
        }
    }
}
