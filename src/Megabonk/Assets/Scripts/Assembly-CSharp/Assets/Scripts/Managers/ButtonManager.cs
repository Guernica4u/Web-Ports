using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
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
            ButtonManager.ForceHoverButton(ButtonManager.selectedButton2);
        }
        // RVA: 0x419290 VA: 0x180419290
        public static void SetFirstButton(MyButton button)
        {
            if (EventSystem.current == null) return;
            if (button == null || button.gameObject == null) return;
            ButtonManager.ForceHoverButton(button);
        }
        // RVA: 0x418FA0 VA: 0x180418FA0
        public static void ForceHoverButton(MyButton btn)
        {
            if (!ButtonManager.enabled) return;
            if (btn == null) return;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(btn.gameObject);
            if (ButtonManager.selectedButton2 != null) ButtonManager.selectedButton2.StopHover();
            ButtonManager.selectedButton2 = btn;
            btn.StartHover();
            if (ButtonManager.A_ButtonHover != null) ButtonManager.A_ButtonHover(btn);
        }
        // RVA: 0x419430 VA: 0x180419430
        public static void StartedHoveringButton(MyButton button)
        {
            if (ButtonManager.selectedButton2 != null) ButtonManager.selectedButton2.StopHover();
            ButtonManager.selectedButton2 = button;
            if (button == null) return;
            button.StartHover();
            if (ButtonManager.A_ButtonHover != null) ButtonManager.A_ButtonHover(button);
        }
        // RVA: 0x419380 VA: 0x180419380
        public static void SetNull()
        {
            ButtonManager.selectedButton2 = null;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }
        // RVA: 0x4191E0 VA: 0x1804191E0
        public static MyButton GetCurrentButton()
        {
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
