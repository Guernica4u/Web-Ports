// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5769

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public partial class DebuffUtility
    {
        public static int debuffTicksPerSecond; // static @0x0
        public static float debuffCooldownSeconds; // static @0x4
        // RVA: 0x34A570 VA: 0x18034A570
        public DebuffUtility() : base()
        {
        }
        // RVA: 0x4A86A0 VA: 0x1804A86A0
        static DebuffUtility()
        {
            DebuffUtility.debuffTicksPerSecond = 2;
            DebuffUtility.debuffCooldownSeconds = 1.0f / (float)(DebuffUtility.debuffTicksPerSecond);
        }
    }
}
