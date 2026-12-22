// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5784

namespace Assets.Scripts.Audio.Music
{

    public enum MusicCategory
    {
        Forest = 0,
        Desert = 1,
        Other = 2,
        Graveyard = 3,
    }
}
