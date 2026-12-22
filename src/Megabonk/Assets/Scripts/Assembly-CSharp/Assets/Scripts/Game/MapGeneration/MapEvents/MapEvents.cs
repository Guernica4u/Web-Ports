// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5746

namespace Assets.Scripts.Game.MapGeneration.MapEvents
{

    public abstract partial class MapEvents
    {
        public abstract void Tick();
        public abstract void Init();
        public abstract void Cleanup();
        // RVA: 0x34A570 VA: 0x18034A570
        public MapEvents() : base()
        {
        }
    }
}
