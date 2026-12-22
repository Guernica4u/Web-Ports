// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5481

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs
{

    public partial class ConfigSettingsExtra
    {
        public bool hideCompletedQuests; // 0x10
        public bool hasAcceptedPhotoSensitivity; // 0x11
        public string lastSteamLanguage; // 0x18
        // RVA: 0x400D00 VA: 0x180400D00
        public ConfigSettingsExtra() : base()
        {
            this.lastSteamLanguage = "en";
        }
    }
}
