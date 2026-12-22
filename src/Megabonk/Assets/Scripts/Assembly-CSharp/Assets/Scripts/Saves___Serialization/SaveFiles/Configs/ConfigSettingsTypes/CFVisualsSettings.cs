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
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5484

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes
{

    public partial class CFVisualsSettings : CFSettings
    {
        public int damage_numbers = 1; // 0x10
        public int damage_flash = 1; // 0x14
        public int low_hp_effects = 1; // 0x18
        public float particle_opacity; // 0x1c
        public int particle_auto_opacity; // 0x20
        public int warning_color; // 0x24
        public int xp_gold_hud; // 0x28
        // RVA: 0x3FE110 VA: 0x1803FE110 Slot: 4
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "VISUALS"), new SettingHeader(6, "ADVANCED") };
        // RVA: 0x3FE300 VA: 0x1803FE300
        public CFVisualsSettings() : base()
        {
            this.particle_opacity = 1.0f;
            this.particle_auto_opacity = 1;
            this.xp_gold_hud = 1;
        }
    }
}
