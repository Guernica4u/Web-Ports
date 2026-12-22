using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5414

using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Menu.Shop.Rank
{

    public static partial class Ranks
    {
        public const int maxRank = 240;
        public const int numRankTiers = 6;
        public const int numRanksPerTier = 40;
        // RVA: 0x3EAD70 VA: 0x1803EAD70
        public static void GetRankTextures(int rank, out Texture frame, out Texture rankIcon, out Color rankColor, out Color frameColor)
        {
            rank = Mathf.Clamp(rank, 0, 240);
            Texture[] icons = IconManager.Instance.rankIcons;
            rankIcon = icons[rank % icons.Length];
            frame = IconManager.Instance.rankFrameIcon;
            frameColor = global::Assets.Scripts.Utility.MyColorUtility.GetRankColor(rank);
            rankColor = Color.Lerp(frameColor, Color.white, 0.6f);
        }
    }
}
