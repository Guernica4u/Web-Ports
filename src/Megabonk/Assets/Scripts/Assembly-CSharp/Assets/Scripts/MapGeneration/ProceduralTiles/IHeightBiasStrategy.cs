// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5530

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{

    public partial interface IHeightBiasStrategy
    {
        float CalculateBias(int x, int y, int size, float outerBiasStrength, float strictness);
    }
}
