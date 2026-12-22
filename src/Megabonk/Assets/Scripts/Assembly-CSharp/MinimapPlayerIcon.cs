using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4966

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MinimapPlayerIcon : MonoBehaviour
{
    // RVA: 0x53D500 VA: 0x18053D500
    public void Update()
    {
        if (MyPlayer.Instance == null) return;
        Transform transform = this.transform;
        Vector3 euler = MyPlayer.Instance.playerMovement.orientation.rotation.eulerAngles;
        transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, euler.y * Mathf.Deg2Rad, 0f));
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MinimapPlayerIcon() : base()
    {
        {} return;
    }
}
