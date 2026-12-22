// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5170

using Assets.Scripts.Utility;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LinkButton : MonoBehaviour
{
    // RVA: 0x38AEE0 VA: 0x18038AEE0
    public void Discord()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Links).TypeHandle);
        string text1 = Links.discord;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        Application.OpenURL(text1); return;
    }
    // RVA: 0x38AF60 VA: 0x18038AF60
    public void Youtube()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Links).TypeHandle);
        string text1 = Links.youtube;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        Application.OpenURL(text1); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LinkButton() : base()
    {
        {} return;
    }
}
