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
        if (itemData != null)
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = itemData.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x539D40 VA: 0x180539D40
    public void SetAmount(int amount)
    {
        int num1 = amount;
        int num2;
        if (true)
        {
            num2 = amount;
        }
        else
        {

            num2 = amount;
        }
        if (!(num2 <= 1))
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_amount;
            string text1 = num1.ToString();
            string text2 = string.Concat("x", text1);
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text2;
                return;
            }
        }
        else if (this.t_amount == null)
        {
            TextMeshProUGUI textMeshProUgui2 = this.t_amount;
        }
        else
        {
            TextMeshProUGUI textMeshProUgui3 = this.t_amount;
            this.t_amount.text = "";
            return;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ItemsHudElementPrefab() : base()
    {
        {} return;
    }
}
