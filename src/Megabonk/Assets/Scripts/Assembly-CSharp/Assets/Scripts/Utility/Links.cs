// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5405

namespace Assets.Scripts.Utility
{

    public partial class Links
    {
        public static string discord; // static @0x0
        public static string youtube; // static @0x8
        // RVA: 0x34A570 VA: 0x18034A570
        public Links() : base()
        {
        }
        // RVA: 0x3C25B0 VA: 0x1803C25B0
        static Links()
        {
            Links.discord = "https://www.discord.com/invite/BGxud7HPEe";
            Links.youtube = "https://www.youtube.com/@megabonker";
        }
    }
}
