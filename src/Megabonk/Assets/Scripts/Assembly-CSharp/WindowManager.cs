using System.Collections;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5174

using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __RawAddr;

public static partial class WindowManager
{
    public static List<Window> openWindows; // static @0x0
    public static Window activeWindow; // static @0x8
    public static Action<Window> A_WindowOpened; // static @0x10
    // RVA: 0x39E720 VA: 0x18039E720
    public static void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        Window window1 = WindowManager.activeWindow;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(window1 != null))
        {
            return;
        }
        if (Cursor.visible)
        {
            return;
        }
        Vector3 vector31 = Input.mousePositionDelta;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real4 = (double)(real2 * real2 + real3 * real3 + real1 * real1);
        double real5 = (0f > real4) == true ? Math.Sqrt(real4) : Math.Sqrt(real4);
        if ((((float)(real5)) > (0.1f)) == false)
        {
            float real6 = (float)(real5);
            return;
        }
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None; return;
    }
    // RVA: 0x39E0D0 VA: 0x18039E0D0
    public static void CloseAll()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        List<Window> list11 = Enumerable.ToList<Window>(WindowManager.openWindows);
        if (list11 != null)
        {
            List<Window>.Enumerator list12 = list11.GetEnumerator();
            List<Window>.Enumerator list13 = list12;
            ;
            long num1 = 0;
            object obj9 = null;
            try
            {
                while (true)
                {
                    if (!(list13.MoveNext()))
                    {
                        break;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(list13.Current == null))
                    {
                        if (list13.Current == null)
                        {
                            throw new NullReferenceException();
                        }
                        GameObject gameObject1 = list13.Current.gameObject;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (!(gameObject1 == null))
                        {
                            list13.Current.Close();
                        }
                    }
                }
            }
            catch (System.Exception __ex)
            {
                ;
                throw;
            }
            list13.Dispose();
            RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
            List<Window> list14 = WindowManager.openWindows;
            if (list14 != null)
            {
                global::WebPort.Raw.L(list14)._version += 1;
                int num2 = global::WebPort.Raw.L(list14)._size;
                global::WebPort.Raw.L(list14)._size = 0;
                if (!(num2 <= 0))
                {
                    Array.Clear(global::WebPort.Raw.L(list14)._items, 0, num2);
                }
                WindowManager.RefreshCursor();
                return;
            }
        }
        throw new NullReferenceException();
        L_18039e2f3:
        throw new NullReferenceException();
    }
    // RVA: 0x39EAB0 VA: 0x18039EAB0
    public static void WindowOpened(Window newWindow)
    {
        unsafe
        {
            object obj6;
            RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
            Window window1 = WindowManager.activeWindow;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (window1 != null)
            {
                Window window2 = WindowManager.activeWindow;
                if (window2 != null)
                {
                    window2.UnfocusWindow();
                    if (newWindow != null)
                    {
                        newWindow.FocusWindow();
                        WindowManager.activeWindow = newWindow;
                        List<Window> list11 = WindowManager.openWindows;
                        if (list11 != null)
                        {
                            object obj11 = null;
                            global::WebPort.Raw.L(list11)._version += 1;
                            if (global::WebPort.Raw.L(list11)._items == null)
                            {
                                obj6 = global::WebPort.Raw.L(list11)._items;
                            }
                            else
                            {
                                int num3 = global::WebPort.Raw.L(list11)._size;
                                long num4 = unchecked((long)(int)(num3));
                                if (unchecked((uint)(unchecked((int)(num4)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                                {
                                    global::WebPort.Raw.L(list11)._size = unchecked((int)(num4)) + 0x1;
                                    if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                                    {
                                        throw new IndexOutOfRangeException();
                                    }
                                    global::WebPort.Raw.L(list11)._items[num4] = newWindow;
                                }
                                else
                                {
                                    list11.Add(newWindow);
                                }
                                WindowManager.RefreshCursor();
                                Action<Window> action11 = WindowManager.A_WindowOpened;
                                if (action11 != null)
                                {
                                    action11.Invoke(newWindow);
                                }
                                return;
                            }
                        }
                    }
                }
            }
            else if (newWindow != null)
            {
                newWindow.FocusWindow();
                WindowManager.activeWindow = newWindow;
                List<Window> list12 = WindowManager.openWindows;
                if (list12 != null)
                {
                    object obj5 = null;
                    global::WebPort.Raw.L(list12)._version += 1;
                    if (global::WebPort.Raw.L(list12)._items == null)
                    {
                        obj6 = global::WebPort.Raw.L(list12)._items;
                    }
                    else
                    {
                        int num1 = global::WebPort.Raw.L(list12)._size;
                        long num2 = unchecked((long)(int)(num1));
                        if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                        {
                            global::WebPort.Raw.L(list12)._size = unchecked((int)(num2)) + 0x1;
                            if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            global::WebPort.Raw.L(list12)._items[num2] = newWindow;
                        }
                        else
                        {
                            list12.Add(newWindow);
                        }
                        WindowManager.RefreshCursor();
                        Action<Window> action12 = WindowManager.A_WindowOpened;
                        if (action12 != null)
                        {
                            action12.Invoke(newWindow);
                        }
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x39E880 VA: 0x18039E880
    public static void WindowClosed(Window closedWindow)
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        List<Window> list11 = WindowManager.openWindows;
        if (list11 != null)
        {
            goto L_18039eaa2;
        }
        L_18039eaa1:
        throw new NullReferenceException();
        L_18039eaa2:
        bool flag1 = list11.Remove(closedWindow);
        List<Window> list12 = WindowManager.openWindows;
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(WindowManager.openWindows)._size > 0)
        {
            List<Window> list13 = WindowManager.openWindows;
            if (list13 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = global::WebPort.Raw.L(list13)._size;
            Window window1 = list13[num1 - 1];
            WindowManager.activeWindow = window1;
            Window window2 = WindowManager.activeWindow;
            if (window2 == null)
            {
                throw new NullReferenceException();
            }
            window2.FocusWindow();
        }
        else
        {
            WindowManager.activeWindow = null;
            if (AlwaysUi.Instance == null)
            {
                var obj6 = AlwaysUi.Instance;
            }
            else
            {
                SelectionArrow selectionArrow1 = AlwaysUi.Instance.selectionArrow;
                selectionArrow1?.Hide();
            }
            RuntimeHelpers.RunClassConstructor(typeof(EventSystem).TypeHandle);
            EventSystem eventSystem1 = EventSystem.current;
            eventSystem1?.SetSelectedGameObject(null);
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.SetNull();
        }
        WindowManager.RefreshCursor(); return;
    }
    // RVA: 0x39E650 VA: 0x18039E650
    public static void RefreshCursor()
    {
        int num1;
        int num2;
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        Window window1 = WindowManager.activeWindow;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(window1 != null))
        {
            num1 = 1;
            num2 = 0;
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (MyInputManager.IsUsingController())
            {
                num1 = 1;
                num2 = 0;
            }
            else
            {
                num1 = 0;
                num2 = 1;
            }
        }
        Cursor.visible = ((num2) != 0);
        Cursor.lockState = (CursorLockMode)(num1); return;
    }
    // RVA: 0x39E370 VA: 0x18039E370
    public static bool HasOpenWindow()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        if (WindowManager.openWindows == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(WindowManager.openWindows)._size;
        return num1 > 0;
    }
    // RVA: 0x39E300 VA: 0x18039E300
    public static int GetNumOpenWindows()
    {
        RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
        List<Window> list11 = WindowManager.openWindows;
        if (list11 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(list11)._size;
        return num1;
    }
    // RVA: 0x39E3E0 VA: 0x18039E3E0
    public static void OnGUI() { }     // RVA: 0x39EC90 VA: 0x18039EC90
    static WindowManager()
    {
        List<Window> list11 = new List<Window>();
        WindowManager.openWindows = list11;
    }
}
