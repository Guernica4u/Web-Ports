// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5032

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonMap : MyButton
{
    public GameObject hoverOverlay; // 0x58
    public TextMeshProUGUI t_name; // 0x60
    public RawImage i_icon; // 0x68
    public MapData mapData; // 0x70
    public static Action<MyButtonMap> A_Confirm; // static @0x0
    public static Action<MyButtonMap> A_Select; // static @0x8
    // RVA: 0x552A70 VA: 0x180552A70
    public void SetMap(MapData data)
    {
        TextMeshProUGUI textMeshProUgui1;
        object obj6;
        this.mapData = data;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (data == null)
        {
            if (this.t_name == null)
            {
                textMeshProUgui1 = this.t_name;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui2 = this.t_name;
                this.t_name.text = "???";
                IconManager iconManager1 = IconManager.Instance;
                if (iconManager1 != null)
                {
                    if (this.i_icon == null)
                    {
                        obj6 = this.i_icon;
                    }
                    else
                    {
                        this.i_icon.texture = iconManager1.questionMark; return;
                    }
                }
            }
        }
        else
        {
            if (this.mapData == null)
            {
                obj6 = this.mapData;
                textMeshProUgui1 = this.t_name;
            }
            else
            {
                TextMeshProUGUI textMeshProUgui3 = this.t_name;
                string text1 = this.mapData.GetName();
                if (textMeshProUgui3 != null)
                {
                    object obj9;
                    textMeshProUgui3.text = text1;
                    if (this.mapData == null)
                    {
                        obj9 = this.mapData;
                    }
                    else if (this.i_icon == null)
                    {
                        obj6 = this.i_icon;
                        obj9 = this.mapData;
                    }
                    else
                    {
                        this.i_icon.texture = this.mapData.mapIconBig; return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x552BB0 VA: 0x180552BB0 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            this.isHovering = true;
            if (this.hoverOverlay == null)
            {
                throw new NullReferenceException();
            }
            this.hoverOverlay.SetActive(true);
            if (MyButtonMap.A_Select == null)
            {
                return;
            }
            MyButtonMap.A_Select.Invoke(this);
            return;
        }
    }
    // RVA: 0x5526E0 VA: 0x1805526E0 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
        if (this.hoverOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoverOverlay.SetActive(false); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x552C30 VA: 0x180552C30
    public void Update()
    {
        unsafe
        {
            base.Update();
            if (!this.isHovering)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (!(MyInputManager.GetButtonDown(MyInputManager.UISubmit)))
            {
                return;
            }
            if (MyButtonMap.A_Confirm == null)
            {
                var obj1 = MyButtonMap.A_Confirm;
                return;
            }
            MyButtonMap.A_Confirm.Invoke(this);
            return;
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonMap() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
