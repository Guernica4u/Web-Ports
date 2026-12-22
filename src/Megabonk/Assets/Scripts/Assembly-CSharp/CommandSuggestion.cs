// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4934

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class CommandSuggestion : MonoBehaviour
{
    public TextMeshProUGUI textMesh; // 0x20
    public RawImage selected; // 0x28
    // RVA: 0x515BA0 VA: 0x180515BA0
    public void SetCommand(DebugCommandBase command)
    {
        if (command != null)
        {
            TextMeshProUGUI textMeshProUgui1 = this.textMesh;
            string text1 = string.Concat(command.__field_commandId, " ", "");
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text1;
                if (this.selected == null)
                {
                    var obj7 = this.selected;
                }
                else
                {
                    GameObject gameObject1 = this.selected.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515B60 VA: 0x180515B60
    public void Select(bool t)
    {
        if (this.selected == null)
        {
            RawImage rawImage1 = this.selected;
        }
        else
        {
            GameObject gameObject1 = this.selected.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(t); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x515B30 VA: 0x180515B30
    public string FindSettingValue(DebugCommandBase command)
    {
        return "";
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CommandSuggestion() : base()
    {
        {} return;
    }
}
