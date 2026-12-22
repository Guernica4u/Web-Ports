// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5766

using Assets.Scripts.Actors;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public partial struct AddDebuffContainer
    {
        public EDebuff eDebuff; // 0x10
        public DamageContainer dc; // 0x18
        public float duration; // 0x20
        public int stacks; // 0x24
        // RVA: 0x4A4390 VA: 0x1804A4390
        public AddDebuffContainer(EDebuff eDebuff, DamageContainer dc, float duration, int stacks = 1)
        {
            this.eDebuff = eDebuff;
            this.dc = dc;
            this.duration = duration;
            this.stacks = stacks;
        }
    }
}
