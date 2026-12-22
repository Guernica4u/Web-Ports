using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4942

using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ShrineInformationPrefab : MonoBehaviour
{
    public TextMeshProUGUI t_name; // 0x20
    public TextMeshProUGUI t_values; // 0x28
    [global::System.NonSerialized] public string debugName; // 0x30
    [global::System.NonSerialized] public InteractablesStatus.InteractableStatusContainer container; // 0x38
    // RVA: 0x526310 VA: 0x180526310
    public void Set(InteractablesStatus.InteractableStatusContainer container, string name)
    {
        this.debugName = name;
        this.container = container;
        if (this.t_name == null)
        {
            throw new NullReferenceException();
        }
        this.t_name.text = name;
        this.Refresh(); return;
    }
    // RVA: 0x526020 VA: 0x180526020
    public void Refresh()
    {
        bool canShow = this.CanShow();
        this.gameObject.SetActive(canShow);
        if (!canShow) return;
        this.t_values.text = string.Format("{0} / {1}", this.container.numUsed, this.container.numTotal);
    }
    // RVA: 0x526260 VA: 0x180526260
    public void SetValue(int current, int max)
    {
        int num1 = current;
        object obj5 = (object)(num1);
        int num2 = max;
        object obj6 = (object)(num2);
        TextMeshProUGUI textMeshProUgui1 = this.t_values;
        string text1 = string.Format("{0} / {1}", obj5, obj6);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
    }
    // RVA: 0x525EC0 VA: 0x180525EC0
    public bool CanShow()
    {
        bool isCrypt = GameManager.Instance != null && GameManager.Instance.__field_isCrypt;
        bool isCryptInteractable = this.debugName == InteractableChest.debugNameCrypt || this.debugName == InteractablePot.debugNameCrypt;
        return isCrypt == isCryptInteractable;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ShrineInformationPrefab() : base()
    {
        {} return;
    }
}
