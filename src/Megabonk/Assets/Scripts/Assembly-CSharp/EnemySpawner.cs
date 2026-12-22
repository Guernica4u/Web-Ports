// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5227

using UnityEngine;

using static __SharedBodyStubs;

public partial class EnemySpawner : MonoBehaviour
{
    public int AmountOfEnemies; // 0x20
    // RVA: 0x3321F0 VA: 0x1803321F0
    public EnemySpawner() : base()
    {
        {} return;
    }
}
