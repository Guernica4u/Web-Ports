// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5535

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __RawAddr;

namespace Assets.Scripts.Managers
{

    public partial class ButtonManager
    {
        public static MyButton selectedButton2; // static @0x0
        public static Action<MyButton> A_ButtonHover; // static @0x8
        public static bool enabled; // static @0x10
        // RVA: 0x419230 VA: 0x180419230
        public static void Refresh()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.ForceHoverButton(ButtonManager.selectedButton2); return;
        }
        // RVA: 0x419290 VA: 0x180419290
        public static void SetFirstButton(MyButton button)
        {
            RuntimeHelpers.RunClassConstructor(typeof(EventSystem).TypeHandle);
            EventSystem eventSystem1 = EventSystem.current;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(eventSystem1 == null))
            {
                GameObject obj4;
                if (button == null)
                {
                    obj4 = null;
                }
                else
                {
                    GameObject gameObject1 = button.gameObject;
                    obj4 = gameObject1;
                }
                if (!(obj4 == null))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                    ButtonManager.ForceHoverButton(button);
                }
            }
        }
        // RVA: 0x418FA0 VA: 0x180418FA0
        public static void ForceHoverButton(MyButton btn)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                if (!ButtonManager.enabled)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (btn == null)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(EventSystem).TypeHandle);
                EventSystem eventSystem1 = EventSystem.current;
                if (btn != null)
                {
                    goto L_1804191d3;
                }
                L_1804191d2:
                throw new NullReferenceException();
                L_1804191d3:
                GameObject gameObject1 = btn.gameObject;
                if (eventSystem1 == null)
                {
                    throw new NullReferenceException();
                }
                eventSystem1.SetSelectedGameObject(gameObject1);
                MyButton myButton1 = ButtonManager.selectedButton2;
                if (myButton1 != null)
                {
                    MyButton myButton2 = ButtonManager.selectedButton2;
                    if (myButton2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    myButton2.StopHover();
                }
                ButtonManager.selectedButton2 = btn;
                btn.StartHover();
                Action<MyButton> action11 = ButtonManager.A_ButtonHover;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(btn);
                return;
            }
        }
        // RVA: 0x419430 VA: 0x180419430
        public static void StartedHoveringButton(MyButton button)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                MyButton myButton1 = ButtonManager.selectedButton2;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(myButton1 != null))
                {
                    ButtonManager.selectedButton2 = button;
                    if (button != null)
                    {
                        button.StartHover();
                        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
                        if (action11 != null)
                        {
                            action11.Invoke(button);
                        }
                        return;
                    }
                }
                else
                {
                    MyButton myButton2 = ButtonManager.selectedButton2;
                    if (myButton2 != null)
                    {
                        myButton2.StopHover();
                        ButtonManager.selectedButton2 = button;
                        if (button != null)
                        {
                            button.StartHover();
                            Action<MyButton> action12 = ButtonManager.A_ButtonHover;
                            if (action12 != null)
                            {
                                action12.Invoke(button);
                            }
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x419380 VA: 0x180419380
        public static void SetNull()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.selectedButton2 = null;
            RuntimeHelpers.RunClassConstructor(typeof(EventSystem).TypeHandle);
            EventSystem eventSystem1 = EventSystem.current;
            if (eventSystem1 == null)
            {
                return;
            }
            eventSystem1.SetSelectedGameObject(null); return;
        }
        // RVA: 0x4191E0 VA: 0x1804191E0
        public static MyButton GetCurrentButton()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            return ButtonManager.selectedButton2;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ButtonManager() : base()
        {
        }
        // RVA: 0x419590 VA: 0x180419590
        static ButtonManager()
        {
            ButtonManager.enabled = true;
        }
    }
}
