// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5583

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public partial class StatsConstants
    {
        public static float cooldownDeviationMax; // static @0x0
        public static float eliteSpawnChance; // static @0x4
        // RVA: 0x34A570 VA: 0x18034A570
        public StatsConstants() : base()
        {
        }
        // RVA: 0x44EA70 VA: 0x18044EA70
        static StatsConstants()
        {
            StatsConstants.cooldownDeviationMax = 0.9f;
            StatsConstants.eliteSpawnChance = 0.01f;
        }
    }
}
