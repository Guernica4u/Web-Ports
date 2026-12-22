using System.Collections;
using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5034

using Assets.Scripts.Actors.Player;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyButtonOffersUtility : MyButton
{
    public TextMeshProUGUI t_amount; // 0x58
    public TextMeshProUGUI t_price; // 0x60
    public GameObject disbaledOverlay; // 0x68
    public MaskableGraphic background; // 0x70
    public Color defaultColor; // 0x78
    public Color hoverColor; // 0x88
    [global::System.NonSerialized] public bool colorInited; // 0x98
    [global::System.NonSerialized] public bool cantAfford; // 0x99
    [global::System.NonSerialized] public float refreshedAtTime; // 0x9c
    // RVA: 0x5532E0 VA: 0x1805532E0
    public void SetColor(Color c)
    {
        if (!this.colorInited)
        {
            this.defaultColor = c;
            this.colorInited = true;
            this.hoverColor = Color.LerpUnclamped(c, Color.black, 0.2f);
        }
        this.background.color = c;
    }
    // RVA: 0x552EF0 VA: 0x180552EF0
    public void Enable()
    {
        if (this.disbaledOverlay == null)
        {
            GameObject gameObject1 = this.disbaledOverlay;
        }
        else
        {
            this.disbaledOverlay.SetActive(false);
            Button button1 = this.GetButton();
            if (button1 != null)
            {
                button1.interactable = true; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x552EA0 VA: 0x180552EA0
    public void Disable()
    {
        if (this.disbaledOverlay == null)
        {
            GameObject gameObject1 = this.disbaledOverlay;
        }
        else
        {
            this.disbaledOverlay.SetActive(true);
            Button button1 = this.GetButton();
            if (button1 != null)
            {
                button1.interactable = true; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5533F0 VA: 0x1805533F0 Slot: 5
    public override void StartHover()
    {
        Color color1 = this.hoverColor;
        this.SetColor(color1);
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.hoverColor;
        this.background.color = color1;
        this.isHovering = true;
    }
    // RVA: 0x553450 VA: 0x180553450 Slot: 6
    public override void StopHover()
    {
        Color color1 = this.defaultColor;
        this.SetColor(color1);
        if (this.background == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.defaultColor;
        this.background.color = color1;
        this.isHovering = false;
    }
    // RVA: 0x552F40 VA: 0x180552F40 Slot: 7
    public override void OnClick()
    {
        if (!this.cantAfford)
        {
            return;
        }
        float real1 = Time.time;
        if ((this.refreshedAtTime >= real1) == true)
        {
            float real2 = this.refreshedAtTime;
            return;
        }
        if (AlwaysUi.Instance == null)
        {
            var obj9 = AlwaysUi.Instance;
            float real3 = this.refreshedAtTime;
        }
        else
        {
            UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
            string text1 = LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD");
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real4 = vector31.x;
                float real5 = vector31.y;
                float real6 = vector31.z;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.position;
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                    if (uiTextPopup1 != null)
                    {
                        Color color1 = MyColorUtility.interactDisabledOutlineColor;
                        float real12 = 0.75f;
                        uiTextPopup1.SetText(text1, new Vector3 { x = real4, y = real8, z = 0.0f }, color1, real12);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5530F0 VA: 0x1805530F0
    public void SetAmount(int n, int price)
    {
        this.t_amount.text = n.ToString();
        this.t_price.text = price > 0 ? string.Format("<sprite name=gold> {0}", price) : "";
        this.cantAfford = n > 0 && (float)price > MyPlayer.Instance.inventory.__field_gold;
        this.disbaledOverlay.SetActive(n <= 0 || this.cantAfford);
        this.GetButton().interactable = true;
        this.t_price.enabled = n > 0;
        this.refreshedAtTime = Time.time;
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonOffersUtility() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
