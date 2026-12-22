// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5366

using System;

namespace Utility
{

    public partial class MyRandom
    {
        public static Random random; // static @0x0
        // RVA: 0x34A570 VA: 0x18034A570
        public MyRandom() : base()
        {
        }
        // RVA: 0x3C4B30 VA: 0x1803C4B30
        static MyRandom()
        {
            Random random1 = new Random();
            MyRandom.random = random1;
        }
    }
}
