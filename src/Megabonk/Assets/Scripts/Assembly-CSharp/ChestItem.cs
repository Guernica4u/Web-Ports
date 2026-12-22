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
        object obj3;
        int num1 = amount;
        if (itemData != null)
        {
            goto L_180381c11;
        }
        L_180381c10:
        throw new NullReferenceException();
        L_180381c11:
        if (this.icon == null)
        {
            throw new NullReferenceException();
        }
        this.icon.texture = itemData.icon;
        if (this.t_amountText == null)
        {
            throw new NullReferenceException();
        }
        Color color1 = Color.white;
        this.t_amountText.color = color1;
        if (!(amount >= 0))
        {
            if (this.t_amountText == null)
            {
                throw new NullReferenceException();
            }
            color1 = Color.red;
            this.t_amountText.color = color1;
        }
        TextMeshProUGUI textMeshProUgui1 = this.t_amountText;
        string text1 = num1.ToString();
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        if (this.audioSource == null)
        {
            throw new NullReferenceException();
        }
        if (amount > 0)
        {
            this.audioSource.clip = this.clipPositive;
            return;
        }
        this.audioSource.clip = this.clipNegative;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ChestItem() : base()
    {
        {} return;
    }
}
