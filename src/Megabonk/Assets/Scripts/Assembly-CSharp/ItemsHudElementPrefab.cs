using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4960

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class ItemsHudElementPrefab : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_amount; // 0x28
    // RVA: 0x539DF0 VA: 0x180539DF0
    public void Set(ItemData itemData)
    {
        this.icon.texture = itemData.GetIcon();
    }
    // RVA: 0x539D40 VA: 0x180539D40
    public void SetAmount(int amount)
    {
        if (amount > 1)
        {
            this.t_amount.text = "x" + amount.ToString();
        }
        else
        {
            this.t_amount.text = "";
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ItemsHudElementPrefab() : base()
    {
        {} return;
    }
}
