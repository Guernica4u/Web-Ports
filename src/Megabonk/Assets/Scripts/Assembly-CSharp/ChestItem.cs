using System.Collections;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5176

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class ChestItem : MonoBehaviour
{
    public RawImage icon; // 0x20
    public TextMeshProUGUI t_amountText; // 0x28
    public AudioClip clipPositive; // 0x30
    public AudioClip clipNegative; // 0x38
    public AudioSource audioSource; // 0x40
    // RVA: 0x381B10 VA: 0x180381B10
    public void Set(ItemData itemData, int amount)
    {
        this.icon.texture = itemData.icon;
        this.t_amountText.color = Color.white;
        if (amount < 0)
        {
            this.t_amountText.color = Color.red;
        }
        this.t_amountText.text = amount.ToString();
        this.audioSource.clip = amount > 0 ? this.clipPositive : this.clipNegative;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ChestItem() : base()
    {
        {} return;
    }
}
