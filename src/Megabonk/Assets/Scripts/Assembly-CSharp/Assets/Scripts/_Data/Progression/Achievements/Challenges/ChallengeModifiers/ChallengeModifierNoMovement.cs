// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5395

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{

    public partial class ChallengeModifierNoMovement : ChallengeModifier
    {
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeModifierNoMovement() : base()
        {
        }
    }
}
