// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5788

namespace Assets.Scripts.Player.Movement
{

    public partial struct InputState
    {
        public float moveHorizontal; // 0x10
        public float moveVertical; // 0x14
        public float rotationHorizontal; // 0x18
        public float rotationVertical; // 0x1c
        public bool jumping; // 0x20
        public bool crouching; // 0x21
        public bool holdingJump; // 0x22
        public bool holdingWallrun; // 0x23
        // RVA: 0x4B1580 VA: 0x1804B1580
        public InputState(float mH, float mV, float rH, float rV, bool ju, bool cr, bool holdingJump, bool holdingWallrun)
        {
            this.jumping = ju;
            this.crouching = cr;
            this.holdingJump = holdingJump;
            this.holdingWallrun = holdingWallrun;
            this.moveHorizontal = mH;
            this.moveVertical = mV;
            this.rotationHorizontal = rH;
            this.rotationVertical = rV;
        }
    }
}
