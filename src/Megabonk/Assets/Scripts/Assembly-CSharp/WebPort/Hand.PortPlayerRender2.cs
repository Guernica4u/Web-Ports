using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using MK.Toon;
using UnityEngine;

// Hand-ported from the recovered bodies, cross-checked against the native x64 code with
// tools/disasm.py (PlayerRenderer: RefreshStatusEffectColor 0x346C20, SetOutlineColor 0x348490,
// SetRim 0x348630, SetRimOff 0x348570; TestDeleteMe: SetColorBleed 0x52B420, SetNothing 0x52B6E0,
// SetColorFreeze 0x52B580, SetPoison 0x52B7A0).
//
// MK.Toon ships metadata-only in this WebGL build: WebPort.MKToonBoot rebuilds the Properties
// statics at boot, but a static can still be null (and the property setters are shells anyway).
// The native bodies dereference every property object unguarded (the je ... throw paths visible
// in the disassembly). Same approach as Pr_SetColor in PortPlayerRender.cs: guard only the
// property set, keep the real Unity Material calls (EnableKeyword) running. Material
// null-dereferences are left alone - the native code still throws on a null material.
//
// Values recovered from the machine code (all match the decompiled bodies):
//   RefreshStatusEffectColor: Freeze/Slow/Bleed/Poison/BossPoison = enum 7/6/8/9/10;
//     Freeze "_IRIDESCENCE_ON" + colorFreeze; Slow/Bleed/Poison "_MK_IRIDESCENCE_DEFAULT";
//     Slow colorMud, Bleed Color.red, Poison poisonColor; sizes 0.18 except Poison 0.5;
//     no-status fallback colorNothing + "_MK_IRIDESCENCE_DEFAULT" (no size/enum);
//     MyPlayer.Instance == null fallback only sets colorNothing (no keyword).
//   TestDeleteMe: size 0.18 for Bleed/Freeze, 0.5 for Poison; colors red/colorFreeze/poisonColor;
//     SetNothing only sets Iridescence.Off.
public partial class PlayerRenderer
{

    private static void Pr2_SetColor(ColorProperty property, Material material, Color color)
    {
        if (property != null) property.SetValue(material, color);
    }

    private static void Pr2_SetRange(RangeProperty property, Material material, float value)
    {
        if (property != null) property.SetValue(material, value);
    }

    private static void Pr2_SetIridescence(EnumProperty<Iridescence> property, Material material, Iridescence value)
    {
        if (property != null) property.SetValue(material, value);
    }

    private static void Pr2_SetRim(EnumProperty<Rim> property, Material material, Rim value)
    {
        if (property != null) property.SetValue(material, value);
    }
}

// TestDeleteMe is not referenced by any scene, prefab or script in the project, so it is not
// reachable at runtime; ported anyway so its MK.Toon dereferences cannot throw if it ever is.
public partial class TestDeleteMe
{

    private static void Pr2_SetColor(ColorProperty property, Material material, Color color)
    {
        if (property != null) property.SetValue(material, color);
    }

    private static void Pr2_SetRange(RangeProperty property, Material material, float value)
    {
        if (property != null) property.SetValue(material, value);
    }

    private static void Pr2_SetIridescence(EnumProperty<Iridescence> property, Material material, Iridescence value)
    {
        if (property != null) property.SetValue(material, value);
    }
}
