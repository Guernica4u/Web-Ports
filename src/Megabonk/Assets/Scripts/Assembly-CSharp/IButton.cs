// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5113

using UnityEngine;
using UnityEngine.UI;

public partial interface IButton
{
    void Select();
    void Deselect(IButton newButton);
    Button GetButton();
    GameObject GetAssociatedContent();
    bool IsTabSelectable();
    void Enable();
    void Disable();
}
