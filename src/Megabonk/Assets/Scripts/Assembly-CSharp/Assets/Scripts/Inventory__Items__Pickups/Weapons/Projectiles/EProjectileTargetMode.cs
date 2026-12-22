// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5562

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public enum EProjectileTargetMode
    {
        RandomDirection = 0,
        RandomTarget = 1,
        Index0 = 2,
        ClosestTargetInVision = 3,
        MoveDirection = 4,
    }
}
