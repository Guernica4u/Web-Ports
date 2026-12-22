using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5541

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory.Stats
{

    public static partial class PlayerStats
    {
        // RVA: 0x42B6A0 VA: 0x18042B6A0
        public static float GetStat(EStat stat) => Live(stat, "Failed to get stat: ").GetStat(stat);
        // RVA: 0x42B560 VA: 0x18042B560
        public static float GetStatRaw(EStat stat) => Live(stat, "Failed to get raw stat: ").GetRawStat(stat);
        // RVA: 0x42B400 VA: 0x18042B400
        public static StatComponents GetStatComponents(EStat stat) => Live(stat, "Failed to get stat: ").statValuesMap[stat];
        // RVA: 0x42B7E0 VA: 0x18042B7E0
        public static bool HasStats()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (gameManager1 != null);
            if (flag1)
            {
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
                return playerInventory1 != null;
            }
            return flag1;
        }
    }
}
