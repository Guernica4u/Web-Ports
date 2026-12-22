using System.Collections;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5157

using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Window : MonoBehaviour
{
    [global::System.NonSerialized] public MyButton savedBtn; // 0x20
    public MyButton startBtn; // 0x28
    public bool alwaysUseStartBtn; // 0x30
    public float openDelay; // 0x34
    public List<MyButton> allButtons; // 0x38
    public HashSet<GameObject> allButtonsHashed; // 0x40
    [global::System.NonSerialized] public bool isFocused; // 0x48
    public static Action A_WindowOpenedFirstTime; // static @0x0
    [global::System.NonSerialized] public float lastHadButtonTime; // 0x4c
    // RVA: 0x37E7A0 VA: 0x18037E7A0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
        Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButton> action13 = delegate1 as Action<MyButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ButtonManager.A_ButtonHover = action13;
            Action<MyButton> action14 = delegate1 as Action<MyButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ButtonManager.A_ButtonHover = null;
        }
    }
    // RVA: 0x37EE50 VA: 0x18037EE50
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
        Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButton> action13 = delegate1 as Action<MyButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ButtonManager.A_ButtonHover = action13;
            Action<MyButton> action14 = delegate1 as Action<MyButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ButtonManager.A_ButtonHover = null;
        }
    }
    // RVA: 0x37EA60 VA: 0x18037EA60
    public void FindAllButtonsInWindow()
    {
        MyButton[] valueArray1 = this.GetComponentsInChildren<MyButton>(true);
        List<MyButton> list11 = Enumerable.ToList<MyButton>(valueArray1);
        this.allButtons = list11;
        HashSet<GameObject> hashSet11 = new HashSet<GameObject>();
        this.allButtonsHashed = hashSet11;
        if (this.allButtons == null)
        {
            throw new NullReferenceException();
        }
        List<MyButton>.Enumerator list12 = this.allButtons.GetEnumerator();
        List<MyButton>.Enumerator list13 = list12;
        ;
        long num1 = 0;
        object obj11 = null;
        try
        {
            while (true)
            {
                if (!(list13.MoveNext()))
                {
                    break;
                }
                if (list13.Current == null)
                {
                    throw new NullReferenceException();
                }
                HashSet<GameObject> hashSet12 = this.allButtonsHashed;
                GameObject gameObject1 = list13.Current.gameObject;
                if (hashSet12 == null)
                {
                    throw new NullReferenceException();
                }
                bool flag2 = hashSet12.Add(gameObject1);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list13.Dispose();
        return;
        L_18037ec12:
        throw new NullReferenceException();
        L_18037ec18:
        throw new NullReferenceException();
    }
    // RVA: 0x37F060 VA: 0x18037F060
    public void Start()
    {
        unsafe
        {
            this.FindAllButtonsInWindow();
            Transform transform1 = this.transform;
            UiUtility.RebuildUi(transform1);
            Action action1 = Window.A_WindowOpenedFirstTime;
            if (action1 == null)
            {
                return;
            }
            action1.Invoke();
            return;
        }
    }
    // RVA: 0x37F010 VA: 0x18037F010
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.WindowOpened(this); return;
    }
    // RVA: 0x37EFA0 VA: 0x18037EFA0
    public void OnDisable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        WindowManager.WindowClosed(this);
        this.CancelInvoke("DelayedButtonFocus"); return;
    }
    // RVA: 0x37E8F0 VA: 0x18037E8F0
    public void Close()
    {
        GameObject gameObject1 = this.gameObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            return;
        }
        GameObject gameObject2 = this.gameObject;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(false);
    }
    // RVA: 0x37EDC0 VA: 0x18037EDC0
    public void OnButtonHover(MyButton btn)
    {
        if (btn != null)
        {
            HashSet<GameObject> hashSet11 = this.allButtonsHashed;
            GameObject gameObject1 = btn.gameObject;
            if (hashSet11 != null)
            {
                if (hashSet11.Contains(gameObject1))
                {
                    this.savedBtn = btn;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x37EC30 VA: 0x18037EC30
    public void FocusWindow()
    {
        Window window2;
        Window window1 = this;
        this.isFocused = true;
        if (this.allButtons == null)
        {
            this.FindAllButtonsInWindow();
        }
        if (this.allButtons == null)
        {
            throw new NullReferenceException();
        }
        List<MyButton>.Enumerator list11 = this.allButtons.GetEnumerator();
        List<MyButton>.Enumerator list12 = list11;
        long num1 = 0;
        object obj7 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.SetFocus(true);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
            window2 = window1;
        }
        list12.Dispose();
        window2 = this;
        if ((window2.openDelay > 0f) == true)
        {
            window2.CancelInvoke("DelayedButtonFocus");
            window2.Invoke("DelayedButtonFocus", window2.openDelay);
            return;
        }
        window2.Invoke("DelayedButtonFocus", 0f);
        return;
        L_18037edaa:
        throw new NullReferenceException();
    }
    // RVA: 0x37E980 VA: 0x18037E980
    public void DelayedButtonFocus()
    {
        MyButton myButton1 = this.savedBtn;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myButton1 != null)
        {
            if (!(this.alwaysUseStartBtn))
            {
                MyButton myButton2 = this.savedBtn;
                RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                ButtonManager.SetFirstButton(myButton2);
                ButtonManager.ForceHoverButton(this.savedBtn); return;
            }
        }
        MyButton myButton3 = this.startBtn;
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.SetFirstButton(myButton3);
        ButtonManager.ForceHoverButton(this.startBtn); return;
    }
    // RVA: 0x37F0D0 VA: 0x18037F0D0
    public void UnfocusWindow()
    {
        this.isFocused = false;
        if (this.allButtons == null)
        {
            this.FindAllButtonsInWindow();
        }
        if (this.allButtons == null)
        {
            throw new NullReferenceException();
        }
        List<MyButton>.Enumerator list11 = this.allButtons.GetEnumerator();
        List<MyButton>.Enumerator list12 = list11;
        long num1 = 0;
        object obj4 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                list12.Current.SetFocus(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
        return;
        L_18037f1dd:
        throw new NullReferenceException();
    }
    // RVA: 0x37F1F0 VA: 0x18037F1F0
    public void Update()
    {
        if (ButtonManager.selectedButton2 != null) { this.lastHadButtonTime = Time.time; return; }
        if (!this.isFocused || Time.time - this.lastHadButtonTime < 0.5f) return;
        if (!(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIHorizontal)) > 0.1f) && !(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIVertical)) > 0.1f)
            && !MyInputManager.GetButtonDown(MyInputManager.UISubmit) && !MyInputManager.GetButtonDown(MyInputManager.UICancel)) return;
        MyButton current = ButtonManager.GetCurrentButton();
        if (current != null && this.allButtonsHashed.Contains(current.gameObject)) return;
        if (this.startBtn != null && this.startBtn.gameObject.activeInHierarchy) { ButtonManager.ForceHoverButton(this.startBtn); return; }
        for (int i = 0; i < this.allButtons.Count; i++)
            if (this.allButtons[i] != null && this.allButtons[i].gameObject.activeInHierarchy) { ButtonManager.ForceHoverButton(this.allButtons[i]); return; }
    }
    // RVA: 0x37F620 VA: 0x18037F620
    public Window() : base()
    {
        HashSet<GameObject> hashSet11 = new HashSet<GameObject>();
        this.allButtonsHashed = hashSet11;
        {} return;
    }
}
