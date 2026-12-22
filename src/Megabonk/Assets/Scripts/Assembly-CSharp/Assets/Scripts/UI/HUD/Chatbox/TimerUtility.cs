// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5445

using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.UI.HUD.Chatbox
{

    public partial class TimerUtility
    {
        // RVA: 0x3F2340 VA: 0x1803F2340
        public static string TimerToString(float time)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TimeSpan).TypeHandle);
            TimeSpan timeSpan1 = TimeSpan.FromSeconds((double)(time));
            TimeSpan timeSpan2 = timeSpan1;
            int num1 = timeSpan2.Minutes;
            object obj7 = (object)(num1);
            int num3 = timeSpan2.Seconds;
            object obj8 = (object)(num3);
            int num5 = timeSpan2.Milliseconds;
            int num6 = unchecked((int)(((long)(int)(1717986919) * (int)(num5)) >> 32)) >> 2;
            int num7 = num6 + unchecked((int)((uint)(unchecked((int)(((long)(int)(1717986919) * (int)(num5)) >> 32)) >> 2) >> (int)(31)));
            object obj9 = (object)(num7);
            string text1 = string.Format("{0}:{1:D2}<size=75%>.{2:00}</size>", obj7, obj8, obj9);
            return text1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public TimerUtility() : base()
        {
        }
    }
}
