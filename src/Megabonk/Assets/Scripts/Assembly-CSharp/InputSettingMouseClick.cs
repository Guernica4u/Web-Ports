// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5129

using Rewired;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

public partial class InputSettingMouseClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler
{
    public int index; // 0x20
    public InputSettingNew inputSettingNew; // 0x28
    // RVA: 0x369D50 VA: 0x180369D50 Slot: 4
    public void OnPointerClick(PointerEventData eventData)
    {
        if (this.inputSettingNew == null)
        {
            InputSettingNew inputSettingNew1 = this.inputSettingNew;
        }
        else
        {
            int num1 = this.index;
            InputSettingNew inputSettingNew2 = this.inputSettingNew;
            RuntimeHelpers.RunClassConstructor(typeof(InputSettingNew).TypeHandle);
            InputSettingNew.selectedIndex = num1;
            if (inputSettingNew2.disabledOverlay == null)
            {
                var obj5 = inputSettingNew2.disabledOverlay;
            }
            else
            {
                List<InputMapper.Context> list12;
                if (inputSettingNew2.disabledOverlay.activeSelf)
                {
                    return;
                }
                inputSettingNew2.hostage = null;
                KeyListener obj9;
                if (inputSettingNew2.isController)
                {
                    KeyListener keyListener1 = KeyListener.Instance;
                    List<InputMapper.Context> list11 = inputSettingNew2.GetContextController();
                    list12 = list11;
                    obj9 = keyListener1;
                }
                else
                {
                    KeyListener keyListener2 = KeyListener.Instance;
                    List<InputMapper.Context> list13 = inputSettingNew2.GetContextKeyboardAndMouse();
                    list12 = list13;
                    obj9 = keyListener2;
                }
                if (obj9 != null)
                {
                    obj9.StartListening(inputSettingNew2, list12);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
    public void OnPointerDown(PointerEventData eventData)
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public void OnPointerEnter(PointerEventData eventData)
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public InputSettingMouseClick() : base()
    {
        {} return;
    }
}
