using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5048

using System;
using System.Collections.Generic;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CharacterStatsUI : MonoBehaviour
{
    public List<StatContainer> statContainers; // 0x20
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void SetCharacter(CharacterData data)
    {
    }
    // RVA: 0x54B9C0 VA: 0x18054B9C0
    public void OnValidate()
    {
        this.statContainers = new List<StatContainer>();
        this.statContainers.AddRange(this.GetComponentsInChildren<StatContainer>());
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CharacterStatsUI() : base()
    {
        {} return;
    }
}
