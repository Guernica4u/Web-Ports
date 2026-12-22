// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5363

using UnityEngine;

namespace MilkShake
{

    public partial struct ShakeResult
    {
        public Vector3 PositionShake; // 0x10
        public Vector3 RotationShake; // 0x1c
        // RVA: 0x3C75A0 VA: 0x1803C75A0
        public static ShakeResult op_Addition(ShakeResult a, ShakeResult b)
        {
            ShakeResult __ret = default;
            float real1 = a.PositionShake.x + b.PositionShake.x;
            __ret.PositionShake.x = real1;
            float real2 = a.PositionShake.y + b.PositionShake.y;
            __ret.PositionShake.y = real2;
            float real3 = a.PositionShake.z + b.PositionShake.z;
            __ret.PositionShake.z = real3;
            float real4 = a.RotationShake.x + b.RotationShake.x;
            float real5 = a.RotationShake.y + b.RotationShake.y;
            __ret.RotationShake.x = real4;
            __ret.RotationShake.y = real5;
            float real6 = a.RotationShake.z + b.RotationShake.z;
            __ret.RotationShake.z = real6;
            return __ret;
        }
    }
}
