using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5027

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ButtonTextWrapper : MonoBehaviour
{
    public RectTransform rect; // 0x20
    public TextMeshProUGUI t_text; // 0x28
    public int paddingX; // 0x30
    public int paddingY; // 0x34
    public float yOffsetRatio; // 0x38
    public float offsetLeftX; // 0x3c
    // RVA: 0x548950 VA: 0x180548950
    public void Refresh()
    {
        if (this.t_text == null) return;
        this.t_text.rectTransform.anchoredPosition = new Vector2(this.offsetLeftX, this.rect.sizeDelta.y * this.yOffsetRatio);
        Vector2 size = this.t_text.GetPreferredValues();
        this.rect.sizeDelta = new Vector2(size.x + 2 * this.paddingX, size.y + 2 * this.paddingY);
    }
    // RVA: 0x548860 VA: 0x180548860
    public void OnValidate()
    {
        TextMeshProUGUI textMeshProUgui1 = this.t_text;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (textMeshProUgui1 == null)
        {
            TextMeshProUGUI textMeshProUgui2 = (((Component)this)).GetComponentInChildren<TextMeshProUGUI>();
            this.t_text = textMeshProUgui2;
        }
        RectTransform rectTransform1 = this.rect;
        if (rectTransform1 == null)
        {
            RectTransform rectTransform2 = (((Component)this)).GetComponent<RectTransform>();
            this.rect = rectTransform2;
        }
        this.Refresh(); return;
    }
    // RVA: 0x548AA0 VA: 0x180548AA0
    public ButtonTextWrapper() : base()
    {
        this.paddingX = 25;
        this.paddingY = 15;
        this.yOffsetRatio = 0.1f;
        {} return;
    }
}
