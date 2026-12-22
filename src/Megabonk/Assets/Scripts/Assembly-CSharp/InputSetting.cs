// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5128

using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

public partial class InputSetting : BetterSetting
{
    public KeyDisplay[] keyDisplays; // 0xa8
    [global::System.NonSerialized] public int listenSlot; // 0xb0
    // RVA: 0x36D430 VA: 0x18036D430
    public void Awake()
    {
        base.Awake();
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<EControllerType> action11 = CurrentSettings.A_ControllerTypeChanged;
        Action<EControllerType> action12 = new Action<EControllerType>(this.OnControllerChange);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<EControllerType> action13 = delegate1 as Action<EControllerType>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ControllerTypeChanged = action13;
            Action<EControllerType> action14 = delegate1 as Action<EControllerType>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ControllerTypeChanged = null;
        }
    }
    // RVA: 0x36D580 VA: 0x18036D580
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<EControllerType> action11 = CurrentSettings.A_ControllerTypeChanged;
        Action<EControllerType> action12 = new Action<EControllerType>(this.OnControllerChange);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EControllerType> action13 = delegate1 as Action<EControllerType>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ControllerTypeChanged = action13;
            Action<EControllerType> action14 = delegate1 as Action<EControllerType>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ControllerTypeChanged = null;
        }
    }
    // RVA: 0x36BE70 VA: 0x18036BE70
    public void OnControllerChange(EControllerType controllerType)
    {
        this.ShowValue();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public override void ControllerInputDir(int dir, float multiplier)
    {
    }
    // RVA: 0x36D7E0 VA: 0x18036D7E0 Slot: 7
    public override void ShowValue()
    {
        unsafe
        {
            if (this._settingValue != null)
            {
                goto L_18036d8ae;
            }
            object obj7 = this._settingValue;
            L_18036d8ad:
            throw new NullReferenceException();
            L_18036d8ae:
            object obj8 = this._settingValue;
            int[] intArray1 = this._settingValue as int[];
            if (intArray1 == null)
            {
                throw new InvalidCastException();
            }
            int num1 = 0;
            int[] intArray2 = intArray1;
            while (true)
            {
                int num2 = intArray1.Length;
                if (num1 >= num2)
                {
                    break;
                }
                if (this.keyDisplays == null)
                {
                    throw new NullReferenceException();
                }
                if (num1 >= this.keyDisplays.Length)
                {
                    var obj12 = this.keyDisplays;
                    break;
                }
                int num3 = intArray2.Length;
                if (unchecked((uint)(num1)) >= unchecked((uint)(num3)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.keyDisplays.Length)))
                {
                    KeyDisplay[] keyDisplayArray1 = this.keyDisplays;
                    throw new IndexOutOfRangeException();
                }
                long num4 = unchecked((long)(int)(num1));
                KeyDisplay keyDisplay1 = this.keyDisplays[num4];
                if (keyDisplay1 == null)
                {
                    throw new NullReferenceException();
                }
                keyDisplay1.SetKey((KeyCode)(intArray2[unchecked((long)(int)(num1))]));
                num1 += 1;
            }
            return;
            L_18036d89b:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x36D8C0 VA: 0x18036D8C0
    public void StartListening(int slot)
    {
        this.listenSlot = slot;
    }
    // RVA: 0x36D6D0 VA: 0x18036D6D0
    public void SetKey(int keyCode)
    {
        unsafe
        {
            if (this._settingValue == null)
            {
                object obj9 = this._settingValue;
            }
            else
            {
                int num1 = this.listenSlot;
                object obj10 = this._settingValue;
                if ((this._settingValue as int[]) == null)
                {
                    throw new InvalidCastException();
                }
                int[] intArray1 = obj10 as int[];
                if (intArray1 == null)
                {
                    throw new InvalidCastException();
                }
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) >= unchecked((uint)(((obj10 as int[])).Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                intArray1[unchecked((long)(int)(num1))] = keyCode;
                if (this.saveAction == null)
                {
                    Action<string, object, CFSettings> action31 = this.saveAction;
                }
                else
                {
                    IntPtr num2 = default;
                    this.saveAction.Invoke(this._settingName, this._settingValue, this.cfSettings);
                    this.ShowValue();
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x363F50 VA: 0x180363F50
    public InputSetting() : base()
    {
    }
}
