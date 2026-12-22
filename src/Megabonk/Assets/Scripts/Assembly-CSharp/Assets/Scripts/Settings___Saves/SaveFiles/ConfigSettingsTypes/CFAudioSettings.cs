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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5477

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;

using static __RawAddr;

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes
{

    public partial class CFAudioSettings : CFSettings
    {
        public float master_volume; // 0x10
        public float music; // 0x14
        public float game_sfx; // 0x18
        public float ambience; // 0x1c
        public float ui; // 0x20
        public float xp_and_gold; // 0x24
        // RVA: 0x3FDE50 VA: 0x1803FDE50 Slot: 4
        public List<SettingHeader> GetHeaders() => new List<SettingHeader> { new SettingHeader(0, "AUDIO") };
        // RVA: 0x3FDF90 VA: 0x1803FDF90
        public CFAudioSettings() : base()
        {
            this.master_volume = 0.69f;
            this.music = 0.48f;
            this.game_sfx = 1.0f;
            this.ambience = 1.0f;
            this.ui = 1.0f;
            this.xp_and_gold = 1.0f;
        }
    }
}
