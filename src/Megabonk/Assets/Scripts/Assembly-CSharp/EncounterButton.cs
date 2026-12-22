using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5013

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class EncounterButton : MyButton
{
    public GameObject rarityContainer; // 0x58
    public Image background; // 0x60
    public Image selectedOverlay; // 0x68
    public RawImage iconBorder; // 0x70
    public RawImage iconBackground; // 0x78
    public TextMeshProUGUI t_description; // 0x80
    public TextMeshProUGUI t_rarity; // 0x88
    public int index; // 0x90
    [global::System.NonSerialized] public EncounterUi encounterUi; // 0x98
    [global::System.NonSerialized] public bool canAccept; // 0xa0
    [global::System.NonSerialized] public string cantAcceptReason; // 0xa8
    // RVA: 0x54D0B0 VA: 0x18054D0B0
    public void Init(EncounterUi encounterUi, int index)
    {
        this.encounterUi = encounterUi;
        this.index = index;
    }
    // RVA: 0x54D3C0 VA: 0x18054D3C0
    public void SetOffer(EncounterOffer offer, bool showRarity)
    {
        this.StopHover();
        if (this.rarityContainer != null)
        {
            goto L_18054d5e1;
        }
        var obj5 = this.rarityContainer;
        L_18054d5e0:
        throw new NullReferenceException();
        L_18054d5e1:
        GameObject gameObject1 = this.rarityContainer.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(showRarity);
        if (showRarity)
        {
            float real1;
            float real2;
            float real3;
            float real4;
            if (offer == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui1 = this.t_rarity;
            string text1 = LocalizationUtility.GetRarity(offer.rarity);
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui1.text = text1;
            ERarity eRarity1 = offer.rarity;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            Color color1 = MyColorUtility.RarityToColor(eRarity1);
            if (this.iconBorder == null)
            {
                throw new NullReferenceException();
            }
            float real5 = color1.r;
            float real6 = color1.g;
            float real7 = color1.b;
            float real8 = color1.a;
            float real9 = color1.r;
            float real10 = color1.g;
            float real11 = color1.b;
            float real12 = color1.a;
            this.iconBorder.color = new Color { r = real5, g = real6, b = real7, a = real8 };
            RawImage rawImage1 = this.iconBackground;
            color1 = MyColorUtility.GetRarityColorBackground(offer.rarity);
            if (rawImage1 == null)
            {
                throw new NullReferenceException();
            }
            float real13 = color1.r;
            float real14 = color1.g;
            float real15 = color1.b;
            float real16 = color1.a;
            float real17 = color1.r;
            float real18 = color1.g;
            float real19 = color1.b;
            float real20 = color1.a;
            rawImage1.color = new Color { r = real13, g = real14, b = real15, a = real16 };
            Image image1 = this.background;
            color1 = MyColorUtility.GetRarityColorBackground(offer.rarity);
            if (image1 == null)
            {
                throw new NullReferenceException();
            }
            float real21 = color1.r;
            float real22 = color1.g;
            float real23 = color1.b;
            float real24 = color1.a;
            float real25 = color1.r;
            float real26 = color1.g;
            float real27 = color1.b;
            float real28 = color1.a;
            image1.color = new Color { r = real21, g = real22, b = real23, a = real24 };
        }
        else
        {
            if (this.rarityContainer == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.rarityContainer.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(false);
            if (offer == null)
            {
                throw new NullReferenceException();
            }
        }
        TextMeshProUGUI textMeshProUgui2 = this.t_description;
        string text2 = offer.GetEffectsDescription();
        if (textMeshProUgui2 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui2.text = text2;
        bool flag1 = offer.CanAccept(out this.cantAcceptReason);
        this.canAccept = flag1;
        this.TimeoutButton(0.5f); return;
    }
    // RVA: 0x54D650 VA: 0x18054D650
    public void TimeoutButton(float time)
    {
        Button button1 = (((Component)this)).GetComponent<Button>();
        if (button1 == null)
        {
            throw new NullReferenceException();
        }
        button1.interactable = false;
        this.Invoke("EnableButton", time); return;
    }
    // RVA: 0x54D050 VA: 0x18054D050
    public void EnableButton()
    {
        Button button1 = (((Component)this)).GetComponent<Button>();
        if (button1 == null)
        {
            throw new NullReferenceException();
        }
        button1.interactable = true; return;
    }
    // RVA: 0x54D210 VA: 0x18054D210
    public void SetDeclineOffer(int numOffers)
    {
        if (this.rarityContainer == null)
        {
            GameObject gameObject1 = this.rarityContainer;
        }
        else
        {
            GameObject gameObject2 = this.rarityContainer.gameObject;
            if (gameObject2 != null)
            {
                gameObject2.SetActive(false);
                Image image1 = this.background;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor(MyColorUtility.negativeColorString));
                float real1 = (0.0f - color1.g) * 0.8f + color1.g;
                float real2 = (1.0f - color1.a) * 0.8f + color1.a;
                float real3 = (0.0f - color1.b) * 0.8f + color1.b;
                float real4 = (0.0f - color1.r) * 0.8f + color1.r;
                if (image1 == null)
                {
                    float real5 = color1.a;
                    float real6 = color1.b;
                    float real7 = color1.g;
                    float real8 = color1.r;
                }
                else
                {
                    float real13 = (0.0f - color1.r) * 0.8f + color1.r;
                    float real14 = (0.0f - color1.r) * 0.8f + color1.r;
                    float real15 = (0.0f - color1.g) * 0.8f + color1.g;
                    float real16 = (0.0f - color1.b) * 0.8f + color1.b;
                    float real17 = (0.0f - color1.g) * 0.8f + color1.g;
                    float real18 = (0.0f - color1.b) * 0.8f + color1.b;
                    image1.color = new Color { r = real14, g = real15, b = real16, a = real2 };
                    TextMeshProUGUI textMeshProUgui1 = this.t_description;
                    string text1 = LocalizationUtility.GetLocalizedString("Game_Ui", "IGNORE_OFFERS");
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = ((text1 != null) ? text1 : "");
                        this.TimeoutButton(0.5f); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54D5F0 VA: 0x18054D5F0 Slot: 5
    public override void StartHover()
    {
        this.isHovering = true;
        if (this.selectedOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectedOverlay.enabled = true; return;
    }
    // RVA: 0x54D620 VA: 0x18054D620 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
        if (this.selectedOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectedOverlay.enabled = false; return;
    }
    // RVA: 0x54D0F0 VA: 0x18054D0F0 Slot: 7
    public override void OnClick()
    {
        if (this.canAccept)
        {
            this.encounterUi.ChooseOffer(this.index);
            return;
        }
        AlwaysUi.Instance.UiTextPopup.SetText(this.cantAcceptReason, this.transform.position, new Color(1f, 0.25f, 0.25f, 1f), 1f);
    }
    // RVA: 0x54D6D0 VA: 0x18054D6D0
    public EncounterButton() : base()
    {
        this.canAccept = true;
        this.hoverScale = 1.05f;
        {} return;
    }
}
