// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5476

namespace Assets.Scripts.Settings___Saves.SaveFiles
{

    public enum SettingType
    {
        Enum = 0,
        Slider = 1,
        Resolution = 2,
        Control = 3,
        Language = 4,
        ControlNew = 5,
        ControllerDisplay = 6,
    }
}
