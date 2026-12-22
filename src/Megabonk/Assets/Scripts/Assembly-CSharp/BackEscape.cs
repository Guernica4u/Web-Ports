// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5026

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class BackEscape : MonoBehaviour
{
    public bool enabled; // 0x20
    // RVA: 0x548750 VA: 0x180548750
    public void Update()
    {
        object obj1;
        if (KeyListener.Instance == null)
        {
            obj1 = KeyListener.Instance;
        }
        else
        {
            bool flag1 = KeyListener.Instance.IsListening();
            if (flag1)
            {
                return;
            }
            if (this.enabled == flag1)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
            {
                return;
            }
            Button button1 = (((Component)this)).GetComponent<Button>();
            if (button1 != null)
            {
                if (!(button1.enabled))
                {
                    return;
                }
                if (!button1.interactable)
                {
                    return;
                }
                if (button1.onClick == null)
                {
                    obj1 = button1.onClick;
                }
                else
                {
                    button1.onClick.Invoke(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x548850 VA: 0x180548850
    public BackEscape() : base()
    {
        this.enabled = true;
        {} return;
    }
}
