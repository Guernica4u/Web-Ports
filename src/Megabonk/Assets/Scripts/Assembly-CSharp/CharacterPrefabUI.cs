// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5046

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CharacterPrefabUI : SelectionButton
{
    public static Action<CharacterData> A_CharacterSelected; // static @0x0
    public static Action<CharacterPrefabUI> A_CharacterClicked; // static @0x8
    public CharacterData characterData; // 0x48
    // RVA: 0x54B5F0 VA: 0x18054B5F0
    public void SetCharacter(CharacterData data)
    {
        CharacterData characterData1;
        this.characterData = data;
        if (this.characterData == null)
        {
            characterData1 = this.characterData;
        }
        else
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_name;
            string text1 = this.characterData.GetName();
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text1;
                if (this.characterData == null)
                {
                    characterData1 = this.characterData;
                }
                else
                {
                    RawImage rawImage1 = this.i_icon;
                    Texture texture1 = this.characterData.GetIcon();
                    if (rawImage1 != null)
                    {
                        rawImage1.texture = texture1; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54B4A0 VA: 0x18054B4A0
    public void OnCharacterSelected(CharacterData data)
    {
        CharacterData characterData1 = this.characterData;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (data == characterData1)
        {
            return;
        }
        this.clicked = false;
        this.selected = false;
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(false);
    }
    // RVA: 0x54B370 VA: 0x18054B370 Slot: 6
    public override void Init()
    {
        Action<CharacterData> action11 = CharacterPrefabUI.A_CharacterSelected;
        Action<CharacterData> action12 = new Action<CharacterData>(this.OnCharacterSelected);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<CharacterData> action13 = delegate1 as Action<CharacterData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CharacterPrefabUI.A_CharacterSelected = action13;
            Action<CharacterData> action14 = delegate1 as Action<CharacterData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CharacterPrefabUI.A_CharacterSelected = null;
        }
    }
    // RVA: 0x54B240 VA: 0x18054B240 Slot: 7
    public override void Cleanup()
    {
        Action<CharacterData> action11 = CharacterPrefabUI.A_CharacterSelected;
        Action<CharacterData> action12 = new Action<CharacterData>(this.OnCharacterSelected);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<CharacterData> action13 = delegate1 as Action<CharacterData>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CharacterPrefabUI.A_CharacterSelected = action13;
            Action<CharacterData> action14 = delegate1 as Action<CharacterData>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CharacterPrefabUI.A_CharacterSelected = null;
        }
    }
    // RVA: 0x54B530 VA: 0x18054B530 Slot: 8
    public override void OnClicked()
    {
        unsafe
        {
            Action<CharacterPrefabUI> action11 = CharacterPrefabUI.A_CharacterClicked;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this);
            return;
        }
    }
    // RVA: 0x54B590 VA: 0x18054B590 Slot: 9
    public override void OnSelectedCharacter()
    {
        unsafe
        {
            Action<CharacterData> action11 = CharacterPrefabUI.A_CharacterSelected;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this.characterData);
            return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CharacterPrefabUI() : base()
    {
        {} return;
    }
}
