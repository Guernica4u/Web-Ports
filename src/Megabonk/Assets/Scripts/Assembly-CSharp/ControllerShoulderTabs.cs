// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5056

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class ControllerShoulderTabs : MonoBehaviour
{
    public ButtonNavigationSelectionOnly tabs; // 0x20
    public Window parentWindow; // 0x28
    // RVA: 0x54CC20 VA: 0x18054CC20
    public void Start()
    {
        Window window1 = this.parentWindow;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (window1 == null)
        {
            Window window2 = (((Component)this)).GetComponentInParent<Window>();
            this.parentWindow = window2;
        }
    }
    // RVA: 0x54CCB0 VA: 0x18054CCB0
    public void Update()
    {
        int num1;
        Window window1 = this.parentWindow;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (window1 == null)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        Window window2 = WindowManager.activeWindow;
        Window window3 = this.parentWindow;
        if (window2 != window3)
        {
            return;
        }
        KeyListener keyListener1 = KeyListener.Instance;
        if (keyListener1 != null)
        {
            if (KeyListener.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (KeyListener.Instance.IsListening())
            {
                return;
            }
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (MyInputManager.GetButtonDown(MyInputManager.UIShoulderLeft))
        {
            num1 = -1;
        }
        else
        {
            if (!(MyInputManager.GetButtonDown(MyInputManager.UIShoulderRight)))
            {
                return;
            }
            num1 = 1;
        }
        this.ShoulderNav(num1);
    }
    // RVA: 0x54CB30 VA: 0x18054CB30
    public void ShoulderNav(int dir)
    {
        object obj5;
        if (this.tabs == null)
        {
            obj5 = this.tabs;
        }
        else
        {
            if (!(this.tabs.current > 0))
            {
                if (dir < 0)
                {
                    var obj6 = this.tabs;
                    return;
                }
            }
            int num1 = this.tabs.current;
            int num2 = this.tabs.GetNumButtons();
            if (!(num1 < num2 - 1))
            {
                if (dir > 0)
                {
                    return;
                }
            }
            if (this.tabs == null)
            {
                obj5 = this.tabs;
            }
            else
            {
                int num3 = this.tabs.current;
                this.tabs.ButtonPressed(num3 + dir, false);
                if (this.tabs == null)
                {
                    var obj7 = this.tabs;
                }
                else
                {
                    Button button1 = this.tabs.GetSelectedButton();
                    if (button1 != null)
                    {
                        MyButton myButton1 = (((Component)button1)).GetComponent<MyButton>();
                        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                        ButtonManager.ForceHoverButton(myButton1);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ControllerShoulderTabs() : base()
    {
        {} return;
    }
}
