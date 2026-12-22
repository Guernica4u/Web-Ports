// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5125

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using TMPro;
using UnityEngine.UI;

using static __RawAddr;

public partial class BetterDropdownSetting : BetterSetting
{
    public TextMeshProUGUI title; // 0xa8
    public MyButton resButton; // 0xb0
    // RVA: 0x363D20 VA: 0x180363D20 Slot: 5
    public override void ControllerInputDir(int dir, float multiplier)
    {
        object obj1;
        if (this.resButton == null)
        {
            obj1 = this.resButton;
        }
        else
        {
            Button button1 = this.resButton.GetButton();
            if (button1 != null)
            {
                if (button1.onClick == null)
                {
                    obj1 = button1.onClick;
                }
                else
                {
                    button1.onClick.Invoke(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void OnSetting()
    {
    }
    // RVA: 0x363F10 VA: 0x180363F10
    public void ValueChanged()
    {
        unsafe
        {
            if (this.saveAction == null)
            {
                throw new NullReferenceException();
            }
            IntPtr num1 = default;
            this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
            return;
        }
    }
    // RVA: 0x363DA0 VA: 0x180363DA0 Slot: 7
    public override void ShowValue()
    {
        unsafe
        {
            object obj7;
            object obj1 = this._settingValue;
            if (obj1 != null)
            {
                goto L_180363ee8;
            }
            L_180363ee7:
            throw new NullReferenceException();
            L_180363ee8:
            if (!(obj1 is int))
            {
                throw new InvalidCastException();
            }
            int obj4 = (int)obj1;
            int num1 = obj4;
            if (!(num1 < 0))
            {
                object obj5 = this._settingValue;
                if (obj5 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(obj5 is int))
                {
                    throw new InvalidCastException();
                }
                int obj6 = (int)obj5;
                if (this.options == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = this.options.Length;
                int num3 = obj6;
                if (!(num3 >= num2))
                {
                    object obj8 = this._settingValue;
                    if (obj8 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(obj8 is int))
                    {
                        throw new InvalidCastException();
                    }
                    string[] textArray1 = this.options;
                    TextMeshProUGUI textMeshProUgui1 = this.title;
                    int obj11 = (int)obj8;
                    if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(obj11)))))) >= unchecked((uint)(textArray1.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    string text1 = ConfigSettingsUtility.GetSettingEnumLocalized(textArray1[unchecked((long)(int)(obj11))]);
                    if (textMeshProUgui1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    textMeshProUgui1.text = text1;
                    return;
                }
            }
            if (this.title == null)
            {
                throw new NullReferenceException();
            }
            this.title.text = "?";
            return;
        }
    }
    // RVA: 0x363D60 VA: 0x180363D60
    public int GetValue()
    {
        unsafe
        {
            object obj1 = this._settingValue;
            if (obj1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(obj1 is int))
            {
                throw new InvalidCastException();
            }
            int obj2 = (int)obj1;
            return obj2;
        }
    }
    // RVA: 0x363F50 VA: 0x180363F50
    public BetterDropdownSetting() : base()
    {
    }
}
