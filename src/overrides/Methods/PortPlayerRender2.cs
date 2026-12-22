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
    // RVA: 0x346C20 VA: 0x180346C20
    public void RefreshStatusEffectColor()
    {
        if (MyPlayer.Instance == null)
        {
            Material[] materials0 = this.activeMaterials;
            if (materials0 == null) throw new NullReferenceException();
            for (int i = 0; i < materials0.Length; i++)
                Pr2_SetColor(Properties.iridescenceColor, materials0[i], this.colorNothing);
            return;
        }

        if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Freeze))
        {
            Material[] materials1 = this.activeMaterials;
            if (materials1 == null) throw new NullReferenceException();
            for (int j = 0; j < materials1.Length; j++)
            {
                Material material1 = materials1[j];
                Pr2_SetIridescence(Properties.iridescence, material1, Iridescence.On);
                material1.EnableKeyword("_IRIDESCENCE_ON");
                Pr2_SetColor(Properties.iridescenceColor, material1, this.colorFreeze);
                Pr2_SetRange(Properties.iridescenceSize, material1, 0.18f);
            }
            return;
        }

        if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Slow))
        {
            Material[] materials2 = this.activeMaterials;
            if (materials2 == null) throw new NullReferenceException();
            for (int k = 0; k < materials2.Length; k++)
            {
                Material material2 = materials2[k];
                Pr2_SetIridescence(Properties.iridescence, material2, Iridescence.On);
                material2.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                Pr2_SetColor(Properties.iridescenceColor, material2, this.colorMud);
                Pr2_SetRange(Properties.iridescenceSize, material2, 0.18f);
            }
            return;
        }

        if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Bleed))
        {
            Material[] materials3 = this.activeMaterials;
            if (materials3 == null) throw new NullReferenceException();
            for (int l = 0; l < materials3.Length; l++)
            {
                Material material3 = materials3[l];
                Pr2_SetIridescence(Properties.iridescence, material3, Iridescence.On);
                material3.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                Pr2_SetColor(Properties.iridescenceColor, material3, Color.red);
                Pr2_SetRange(Properties.iridescenceSize, material3, 0.18f);
            }
            return;
        }

        if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Poison) ||
            MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.BossPoison))
        {
            Material[] materials4 = this.activeMaterials;
            if (materials4 == null) throw new NullReferenceException();
            for (int m = 0; m < materials4.Length; m++)
            {
                Material material4 = materials4[m];
                Pr2_SetIridescence(Properties.iridescence, material4, Iridescence.On);
                material4.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                Pr2_SetColor(Properties.iridescenceColor, material4, this.poisonColor);
                Pr2_SetRange(Properties.iridescenceSize, material4, 0.5f);
            }
            return;
        }

        Material[] materials5 = this.activeMaterials;
        if (materials5 == null) throw new NullReferenceException();
        for (int n = 0; n < materials5.Length; n++)
        {
            Material material5 = materials5[n];
            Pr2_SetColor(Properties.iridescenceColor, material5, this.colorNothing);
            material5.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
        }
    }

    // RVA: 0x348490 VA: 0x180348490
    public void SetOutlineColor(Color color)
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
            Pr2_SetColor(Properties.outlineColor, materials[i], color);
    }

    // RVA: 0x348630 VA: 0x180348630
    public void SetRim(Color color, float size)
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetRim(Properties.rim, material, Rim.Default);
            Pr2_SetColor(Properties.rimColor, material, color);
            Pr2_SetRange(Properties.rimSize, material, size);
        }
    }

    // RVA: 0x348570 VA: 0x180348570
    public void SetRimOff()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
            Pr2_SetRim(Properties.rim, materials[i], Rim.Off);
    }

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
    // RVA: 0x52B420 VA: 0x18052B420
    public void SetColorBleed()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, Color.red);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.18f);
        }
    }

    // RVA: 0x52B6E0 VA: 0x18052B6E0
    public void SetNothing()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
            Pr2_SetIridescence(Properties.iridescence, materials[i], Iridescence.Off);
    }

    // RVA: 0x52B580 VA: 0x18052B580
    public void SetColorFreeze()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, this.colorFreeze);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.18f);
        }
    }

    // RVA: 0x52B7A0 VA: 0x18052B7A0
    public void SetPoison()
    {
        Material[] materials = this.activeMaterials;
        if (materials == null) throw new NullReferenceException();
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            Pr2_SetIridescence(Properties.iridescence, material, Iridescence.On);
            Pr2_SetColor(Properties.iridescenceColor, material, this.poisonColor);
            Pr2_SetRange(Properties.iridescenceSize, material, 0.5f);
        }
    }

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
