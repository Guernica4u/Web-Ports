// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5015

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MicrowaveItemButton : MyButton
{
    public RawImage icon; // 0x58
    [global::System.NonSerialized] public MicrowaveUi microwaveUi; // 0x60
    [global::System.NonSerialized] public ItemData itemData; // 0x68
    // RVA: 0x551510 VA: 0x180551510
    public void Set(MicrowaveUi microwaveUi, EItem eItem)
    {
        object obj5;
        this.microwaveUi = microwaveUi;
        if (DataManager.Instance == null)
        {
            obj5 = DataManager.Instance;
        }
        else
        {
            ItemData itemData2;
            ItemData itemData1 = DataManager.Instance.GetItem(eItem);
            this.itemData = itemData1;
            if (this.itemData == null)
            {
                itemData2 = this.itemData;
            }
            else if (this.icon == null)
            {
                obj5 = this.icon;
                itemData2 = this.itemData;
            }
            else
            {
                this.icon.texture = this.itemData.icon; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5511D0 VA: 0x1805511D0
    public void SelectUpgrade()
    {
        object obj10;
        if (this.itemData != null)
        {
            goto L_180551503;
        }
        var obj5 = this.itemData;
        L_180551502:
        throw new NullReferenceException();
        L_180551503:
        if (this.itemData.maxAmount <= 0)
        {
            var obj6 = this.itemData;
        }
        else
        {
            object obj8;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            if (this.itemData == null)
            {
                throw new NullReferenceException();
            }
            ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
            if (itemInventory1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = itemInventory1.GetAmount(this.itemData.eItem);
            if (this.itemData == null)
            {
                throw new NullReferenceException();
            }
            if (num1 < this.itemData.maxAmount)
            {
                var obj11 = this.itemData;
            }
            else
            {
                Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                if (this.itemData == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = this.itemData.maxAmount.ToString();
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary21.Add("maxAmount", text1);
                if (this.itemData == null)
                {
                    throw new NullReferenceException();
                }
                string text2 = this.itemData.GetName();
                dictionary21.Add("itemName", text2);
                string text3 = LocalizationUtility.GetLocalizedString("PopupText", "MICROWAVE_MAX_ITEMS", dictionary21);
                if (AlwaysUi.Instance == null)
                {
                    throw new NullReferenceException();
                }
                UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                Transform transform1 = this.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                if (uiTextPopup1 == null)
                {
                    throw new NullReferenceException();
                }
                Color color1 = Color.red;
                float real10 = 1.0f;
                float real4 = vector31.z;
                float real5 = vector31.z;
                float real6 = vector31.y;
                float real7 = vector31.x;
                float real8 = vector31.x;
                float real9 = vector31.y;
                uiTextPopup1.SetText(text3, new Vector3 { x = real7, y = real6, z = real5 }, color1, real10);
                return;
            }
        }
        if (this.itemData == null)
        {
            throw new NullReferenceException();
        }
        if (this.microwaveUi == null)
        {
            throw new NullReferenceException();
        }
        EItem eItem1 = this.itemData.eItem;
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        InteractableMicrowave interactableMicrowave1 = InteractableMicrowave.currentlyInteracting;
        if (interactableMicrowave1 == null)
        {
            throw new NullReferenceException();
        }
        interactableMicrowave1.UseMicrowave(eItem1);
        if (UiManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
        if (encounterWindows1 == null)
        {
            throw new NullReferenceException();
        }
        encounterWindows1.RewardFinished(); return;
    }
    // RVA: 0x372C10 VA: 0x180372C10 Slot: 5
    public override void StartHover()
    {
        this.isHovering = true;
    }
    // RVA: 0x372690 VA: 0x180372690 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MicrowaveItemButton() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
