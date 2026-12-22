// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5448

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.DynamicWindows
{

    public partial class DWindowPrompt : DWindowBase
    {
        public TextMeshProUGUI t_header; // 0x28
        public TextMeshProUGUI t_content; // 0x30
        [global::System.NonSerialized] public Action A_Accept; // 0x38
        // RVA: 0x3DB640 VA: 0x1803DB640
        public void Set(string header, string content, Action A_Accept)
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
                    this.A_Accept = A_Accept;
                    this.rebuildAfterFrames = 3;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DB570 VA: 0x1803DB570
        public void Accept()
        {
            unsafe
            {
                if (this.A_Accept == null)
                {
                    Action action1 = this.A_Accept;
                }
                else
                {
                    this.A_Accept.Invoke();
                }
                GameObject gameObject1 = this.gameObject;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(gameObject1); return;
            }
        }
        // RVA: 0x3DB5E0 VA: 0x1803DB5E0
        public void Close()
        {
            GameObject gameObject1 = this.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        // RVA: 0x3DB560 VA: 0x1803DB560
        public DWindowPrompt() : base()
        {
            this.rebuildAfterFrames = -1;
            {} return;
        }
    }
}
