// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5112

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ButtonNavigationSelectionOnly : MonoBehaviour
{
    [global::System.NonSerialized] public MyButtonTabs[] buttons; // 0x20
    public int current; // 0x28
    public float cooldown; // 0x2c
    [global::System.NonSerialized] public float lastPressedTime; // 0x30
    public Action<int> A_ButtonSelected; // 0x38
    public int startButton; // 0x40
    // RVA: 0x365B90 VA: 0x180365B90
    public void Start()
    {
        if (this.buttons != null)
        {
            return;
        }
        this.Init();
        int num1 = this.startButton;
        this.ButtonPressed(num1, false); return;
    }
    // RVA: 0x3659F0 VA: 0x1803659F0
    public void Init()
    {
        if (this.buttons != null)
        {
            return;
        }
        float real1 = (-(this.cooldown));
        this.lastPressedTime = real1;
        MyButtonTabs[] valueArray1 = this.GetComponentsInChildren<MyButtonTabs>();
        this.buttons = valueArray1;
        if (this.buttons != null)
        {
            goto L_180365b7e;
        }
        var obj10 = this.buttons;
        L_180365b77:
        throw new NullReferenceException();
        L_180365b7e:
        int num1 = 0;
        while (!(num1 >= this.buttons.Length))
        {
            ButtonNavigationSelectionOnly.__c__DisplayClass7_0 obj11 = new ButtonNavigationSelectionOnly.__c__DisplayClass7_0();
            if (obj11 == null)
            {
                throw new NullReferenceException();
            }
            obj11.__4__this = this;
            obj11.index = num1;
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num1)) >= unchecked((uint)(this.buttons.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            long num2 = unchecked((long)(int)(num1));
            MyButtonTabs myButtonTabs1 = this.buttons[num2];
            if (myButtonTabs1 == null)
            {
                throw new NullReferenceException();
            }
            Button button1 = myButtonTabs1.GetButton();
            if (button1 == null)
            {
                throw new NullReferenceException();
            }
            Button.ButtonClickedEvent buttonClickedEvent1 = button1.onClick;
            UnityAction unityAction1 = new UnityAction(obj11._Init_b__0);
            if (buttonClickedEvent1 == null)
            {
                throw new NullReferenceException();
            }
            buttonClickedEvent1.AddListener(unityAction1);
            if (this.buttons == null)
            {
                throw new NullReferenceException();
            }
            num1 += 1;
        }
        MyButtonTabs[] myButtonTabsArray1 = this.buttons;
        return;
        L_180365b7d:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void ReInit()
    {
    }
    // RVA: 0x365870 VA: 0x180365870
    public void ButtonPressed(int index, bool force = false)
    {
        unsafe
        {
            object obj5;
            long num1 = unchecked((long)(int)(index));
            if (this.buttons == null)
            {
                this.Init();
            }
            if (!(force))
            {
                goto L_1803658f6;
            }
            L_1803658be:
            if (this.current != -1)
            {
                goto L_1803658f8;
            }
            L_1803658f5:
            this.current = unchecked((int)(num1));
            if (this.buttons == null)
            {
                obj5 = this.buttons;
            }
            else
            {
                if (unchecked((uint)(unchecked((int)(num1)))) >= unchecked((uint)(this.buttons.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                MyButtonTabs myButtonTabs1 = this.buttons[num1];
                if (myButtonTabs1 != null)
                {
                    myButtonTabs1.Select();
                    float real1 = Time.time;
                    this.lastPressedTime = real1;
                    if (this.A_ButtonSelected == null)
                    {
                        var obj7 = this.A_ButtonSelected;
                    }
                    else
                    {
                        this.A_ButtonSelected.Invoke(unchecked((int)(num1)));
                    }
                    return;
                }
            }
            throw new NullReferenceException();
            L_1803658f8:
            if (this.buttons == null)
            {
                obj5 = this.buttons;
            }
            else
            {
                int num2 = this.current;
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num2)))))) >= unchecked((uint)(this.buttons.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(index)))))) >= unchecked((uint)(this.buttons.Length)))
                {
                    MyButtonTabs[] myButtonTabsArray1 = this.buttons;
                    throw new IndexOutOfRangeException();
                }
                MyButtonTabs myButtonTabs2 = this.buttons[unchecked((long)(int)(num2))];
                if (myButtonTabs2 == null)
                {
                    MyButtonTabs[] myButtonTabsArray2 = this.buttons;
                }
                else
                {
                    MyButtonTabs myButtonTabs3 = this.buttons[num1];
                    myButtonTabs2.Deselect(myButtonTabs3);
                    goto L_1803658f5;
                }
            }
            L_1803658f9:
            throw new NullReferenceException();
            L_1803658f6:
            float real2 = Time.time;
            float real3 = real2 - this.lastPressedTime;
            bool flag1 = (real3 >= this.cooldown) == false;
            if ((real3 >= this.cooldown) == false)
            {
                return;
            }
            if (this.current == unchecked((int)(unchecked((long)(int)(index)))))
            {
                return;
            }
            goto L_1803658be;
        }
    }
    // RVA: 0x365960 VA: 0x180365960
    public bool CanPress()
    {
        float real1 = Time.time;
        return (real1 - this.lastPressedTime >= this.cooldown) == true;
    }
    // RVA: 0x3659B0 VA: 0x1803659B0
    public Button GetSelectedButton()
    {
        if (this.buttons != null)
        {
            int num1 = this.current;
            if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) >= unchecked((uint)(this.buttons.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            MyButtonTabs myButtonTabs1 = this.buttons[unchecked((long)(int)(num1))];
            if (myButtonTabs1 != null)
            {
                return myButtonTabs1.GetButton(); /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x365990 VA: 0x180365990
    public int GetNumButtons()
    {
        if (this.buttons == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.buttons.Length;
        return num1;
    }
    // RVA: 0x365BD0 VA: 0x180365BD0
    public ButtonNavigationSelectionOnly() : base()
    {
        this.current = -1;
        {} return;
    }

    public sealed partial class __c__DisplayClass7_0
    {
        public int index; // 0x10
        public ButtonNavigationSelectionOnly __4__this; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass7_0() : base()
        {
        }
        // RVA: 0x379820 VA: 0x180379820
        public void _Init_b__0()
        {
            if (this.__4__this == null)
            {
                throw new NullReferenceException();
            }
            int num1 = this.index;
            (this.__4__this).ButtonPressed(num1, false); return;
        }
    }
}
