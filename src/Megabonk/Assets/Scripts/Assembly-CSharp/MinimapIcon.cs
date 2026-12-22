using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5180

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MinimapIcon : MonoBehaviour
{
    public bool isStatic; // 0x20
    public bool alignToCamera; // 0x21
    // RVA: 0x38B520 VA: 0x18038B520
    public void Start()
    {
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
        if (this.isStatic) UnityEngine.Object.Destroy(this);
    }
    // RVA: 0x38B5D0 VA: 0x18038B5D0
    public void Update()
    {
        if (this.alignToCamera)
        {
            MyPlayer player = MyPlayer.Instance;
            if (player != null)
            {
                float y = player.minimapCamera.transform.eulerAngles.y;
                this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, -y * 0.017453292f, 0f));
            }
        }
        if (this.isStatic) return;
        this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(Mathf.PI / 2f, 0f, 0f));
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MinimapIcon() : base()
    {
        {} return;
    }
}
