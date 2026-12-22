// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5790

namespace Assets.Scripts.Movement
{

    public enum EMovementState
    {
        Idle = 1,
        Walking = 2,
        Crouching = 4,
        Sliding = 8,
        Airborne = 16,
        Wallrunning = 32,
        CategoryCrouched = 12,
        CategoryFootstepNoise = 34,
    }
}
