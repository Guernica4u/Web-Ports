using System.Collections.Generic;
using MK.Toon;
using UnityEngine;

// Hand-ported from the recovered body (RVA 0x345540).
// The native code (0x3458AF..0x345A7A) dereferences MK.Toon.Properties statics directly:
//   iridescenceColor @0x288 <- this.colorNothing (0x150), albedoColor @0x70 <- white,
//   emissionColor @0x120 <- black, goochDarkColor @0x230 <- this.defaultGoochDarkColor (0xD0),
//   then activeMaterials[i].SetFloat("_IndirectFade", 1f).
// In this WebGL build MK.Toon.dll is a metadata-only dummy: Properties..cctor is a bare `ret`
// (confirmed in the built MK.Toon.cpp), nothing else assigns those statics, so every
// ColorProperty is null at runtime. The unguarded first SetValue then throws
// NullReferenceException right after renderer.materials was assigned - the player keeps the
// blue preset material and SetSkin never applies the skin textures. Guard the property sets;
// the real Unity Material calls (materials, SetTexture/_Color in SetSkin, _IndirectFade) still run.
public partial class PlayerRenderer
{
    public void CreateMaterials(int amount)
    {
        if (this.allMaterials == null) this.allMaterials = new List<Material>();
        this.activeMaterials = new Material[amount];
        while (this.allMaterials.Count < amount)
            this.allMaterials.Add(new Material(AlwaysManager.Instance.playerMaterialPreset));
        for (int i = 0; i < amount; i++) this.activeMaterials[i] = this.allMaterials[i];
        Material[] materials = new Material[this.activeMaterials.Length];
        for (int i = 0; i < materials.Length; i++) materials[i] = this.activeMaterials[i];
        this.renderer.materials = materials;
        for (int i = 0; i < this.activeMaterials.Length; i++)
        {
            Material material = this.activeMaterials[i];
            Pr_SetColor(Properties.iridescenceColor, material, this.colorNothing);
            Pr_SetColor(Properties.albedoColor, material, Color.white);
            Pr_SetColor(Properties.emissionColor, material, Color.black);
            Pr_SetColor(Properties.goochDarkColor, material, this.defaultGoochDarkColor);
            material.SetFloat("_IndirectFade", 1f);
        }
    }

    private static void Pr_SetColor(ColorProperty property, Material material, Color color)
    {
        if (property != null) property.SetValue(material, color);
    }
}
