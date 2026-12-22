// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5446

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.UI.DynamicWindows
{

    public partial class DWindow : DWindowBase
    {
        public TextMeshProUGUI t_header; // 0x28
        public TextMeshProUGUI t_content; // 0x30
        public TextMeshProUGUI t_button; // 0x38
        // RVA: 0x3DB720 VA: 0x1803DB720
        public void Set(string header, string content, string buttonText = "Okey")
        {
            TextMeshProUGUI textMeshProUgui1;
            if (this.t_header == null)
            {
                textMeshProUgui1 = this.t_header;
            }
            else
            {
                this.t_header.text = header;
                if (this.t_content == null)
                {
                    textMeshProUgui1 = this.t_content;
                }
                else
                {
                    this.t_content.text = content;
                    if (this.t_button == null)
                    {
                        textMeshProUgui1 = this.t_button;
                    }
                    else
                    {
                        this.t_button.text = buttonText;
                        this.rebuildAfterFrames = 3;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DB6C0 VA: 0x1803DB6C0
        public void Close()
        {
            GameObject gameObject1 = this.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        // RVA: 0x3DB560 VA: 0x1803DB560
        public DWindow() : base()
        {
            this.rebuildAfterFrames = -1;
            {} return;
        }
    }
}
