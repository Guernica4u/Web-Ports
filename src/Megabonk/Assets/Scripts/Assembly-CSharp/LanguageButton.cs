// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5167

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class LanguageButton : MonoBehaviour
{
    // RVA: 0x38AAD0 VA: 0x18038AAD0
    public void Awake()
    {
        Button button1 = this.GetComponent<Button>();
        if (button1 != null)
        {
            Button.ButtonClickedEvent buttonClickedEvent1 = button1.onClick;
            UnityAction unityAction1 = new UnityAction(this.OpenLanguages);
            if (buttonClickedEvent1 != null)
            {
                buttonClickedEvent1.AddListener(unityAction1); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x38AB80 VA: 0x18038AB80
    public void OpenLanguages()
    {
        if (AlwaysUi.Instance == null)
        {
            throw new NullReferenceException();
        }
        AlwaysUi.Instance.OpenLanguageWindow(); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LanguageButton() : base()
    {
        {} return;
    }
}
