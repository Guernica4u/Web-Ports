// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5468

using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Settings___Saves
{

    public partial class AboutText : MonoBehaviour
    {
        public TextMeshProUGUI text; // 0x20
        // RVA: 0x3D6710 VA: 0x1803D6710
        public void SetText(string header, string body)
        {
            TextMeshProUGUI textMeshProUgui1 = this.text;
            string text1 = string.Concat(header, "<size=75%>\n\n", body);
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui1.text = text1;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public AboutText() : base()
        {
            {} return;
        }
    }
}
