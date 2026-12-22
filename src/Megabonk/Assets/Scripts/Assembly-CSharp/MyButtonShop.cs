// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5040

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonShop : MyButtonNormal
{
    public ShopContainer shopContainer; // 0x88
    public static Action<ShopContainer> A_Clicked; // static @0x0
    public static Action<ShopContainer> A_Select; // static @0x8
    // RVA: 0x554B20 VA: 0x180554B20 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            ShopContainer shopContainer1 = this.shopContainer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (shopContainer1 == null)
            {
                return;
            }
            if (this.shopContainer == null)
            {
                throw new NullReferenceException();
            }
            ShopItemData shopItemData1 = this.shopContainer.__field_data;
            if (shopItemData1 == null)
            {
                return;
            }
            if (MyButtonShop.A_Select == null)
            {
                var obj5 = MyButtonShop.A_Select;
                return;
            }
            MyButtonShop.A_Select.Invoke(this.shopContainer);
            return;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void StopHover()
    {
    }
    // RVA: 0x554A30 VA: 0x180554A30 Slot: 7
    public override void OnClick()
    {
        unsafe
        {
            float real2;
            ShopContainer shopContainer1 = this.shopContainer;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (shopContainer1 == null)
            {
                return;
            }
            if (this.shopContainer == null)
            {
                throw new NullReferenceException();
            }
            ShopItemData shopItemData1 = this.shopContainer.__field_data;
            if (shopItemData1 == null)
            {
                return;
            }
            float real1 = Time.time;
            if ((this.selectedAtTime > real1 - 0.15f) == true)
            {
                real2 = this.selectedAtTime;
                return;
            }
            if (MyButtonShop.A_Clicked == null)
            {
                var obj5 = MyButtonShop.A_Clicked;
                real2 = this.selectedAtTime;
                return;
            }
            MyButtonShop.A_Clicked.Invoke(this.shopContainer);
            return;
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonShop() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
