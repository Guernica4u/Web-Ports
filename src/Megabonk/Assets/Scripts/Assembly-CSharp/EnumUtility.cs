// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5187

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public static partial class EnumUtility
{
    // RVA: 0x383D00 VA: 0x180383D00
    public static string EnumToReadable(string s)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Regex).TypeHandle);
        return Regex.Replace(s, "((?<=\\p{Ll})\\p{Lu})|((?!\\A)\\p{Lu}(?>\\p{Ll}))", " $0"); /* tail */
    }
    // RVA: 0x383D70 VA: 0x180383D70
    public static string EnumToReadable(EStat eStat)
    {
        return LocalizationUtility.GetStatName(eStat); /* tail */
    }
    // RVA: 0x383D90 VA: 0x180383D90
    public static bool HasFlagsAny(EEnemyFlag value, EEnemyFlag flags)
    {
        return (unchecked((int)(flags)) & unchecked((int)(value))) != 0;
    }
    // RVA: 0x383D80 VA: 0x180383D80
    public static bool HasFlagsAll(EEnemyFlag value, EEnemyFlag flags)
    {
        return (unchecked((int)(value)) & unchecked((int)(flags))) == unchecked((int)(flags));
    }
}
