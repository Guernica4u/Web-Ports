using System;
using UnityEngine;

// Why the player renders solid blue
// --------------------------------
// AlwaysManager.playerMaterialPreset is Assets/Material/m_player_preset.mat (guid
// 9d89e9072cd0aa5489cf62ce6e407307): its _AlbedoColor and _Color are (0, 0, 1) - pure blue - and its
// _AlbedoMap/_MainTex is Fox_Default.png. The MK.Toon shader's albedo is
// _AlbedoColor * tex2D(_AlbedoMap, uv) (Assets/Shader/MKToon.cginc mkAlbedo), so a blue
// _AlbedoColor tints the whole fox blue.
//
// The original game overwrites that blue twice:
//   * PlayerRenderer.CreateMaterials (RVA 0x345540) sets Properties.albedoColor = white on every
//     active material; in this build MK.Toon is metadata-only, so ColorProperty.SetValue is an
//     empty shell and the write is lost (PortPlayerRender.cs guards it).
//   * PlayerRenderer.SetSkin (RVA 0x348790) has two branches on SystemInfo.graphicsShaderLevel
//     (confirmed in the machine code: the value comes from the ICall thunk whose name string is
//     "UnityEngine.SystemInfo::GetGraphicsShaderLevel()" at 0x182719498). The decompiled body is
//     work/decompiled2/Assembly-CSharp/PlayerRenderer.cs:1077-1755:
//       >= 45: Properties.albedoMap.SetValue(to, from.mainTexture);
//              Properties.albedoColor.SetValue(to, from.color);
//              Properties.emissionColor.SetValue(to, from.GetColor("_EmissionColor"));
//              Properties.emissionMap.SetValue(to, from.GetTexture("_EmissionMap"));
//              Properties.goochDarkColor.SetValue(to, from.GetColor("_GoochDarkColor"));
//              to.SetFloat("_IndirectFade", from.GetFloat("_IndirectFade"));
//              switch on from.GetInt("_RenderFace") (0: double sided/alpha clip/cutoff 0.8/
//              outline HullClip/vertex animation sine 0.05 stutter freq (6,6,6);
//              1: front/ac no clip/outline HullObject/vertex animation off)
//       <  45: to.SetTexture("_MainTex", from.mainTexture); if (to.HasProperty("_Color"))
//              to.SetColor("_Color", from.color);
//     WebGL 2 reports a shader level below 45 (Player.cs: "WebGL 2 is always 35"), so the web
//     build takes the < 45 branch - which writes _MainTex/_Color, neither of which mkAlbedo reads.
//     _AlbedoColor therefore stays blue from the preset, and the fox is solid blue.
//
// The fix: run the >= 45 branch (the desktop game's behaviour) with the real Material APIs the
// MK.Toon property objects wrap. The shader shipped here is the full MK.Toon shader, so its
// properties exist; the enum values are MK.Toon's own (RenderFace.DoubleSided=0/Front=2,
// Outline.HullObject=1/HullClip=3, VertexAnimation.Off=0/Sine=1), matching the immediates in the
// machine code (render face 0, outline 3, vertex animation 1 at 0x348E..-0x348F..).
public partial class PlayerRenderer
{
    public void SetSkin(SkinData skinData)
    {
        if (skinData == null) throw new NullReferenceException();
        if (skinData.materials == null) throw new NullReferenceException();
        this.CreateMaterials(skinData.materials.Length);
        if (this.activeMaterials == null) throw new NullReferenceException();
        for (int i = 0; i < this.activeMaterials.Length; i++)
        {
            Material from = skinData.materials[i];
            Material to = this.activeMaterials[i];
            Sk_ApplySkinMaterial(from, to);
        }
    }

    // The >= 45 branch of the native SetSkin with MK.Toon's SetValue calls replaced by the
    // Material writes they perform (property name = the matching MK.Toon.Uniform, e.g.
    // Properties.albedoColor -> "_AlbedoColor"). Keywords are MK.Toon's own shader keywords
    // declared in MK_Toon_Built-in_Standard_Simple.shader (lines 110-128).
    private static void Sk_ApplySkinMaterial(Material from, Material to)
    {
        if (from == null) throw new NullReferenceException();
        if (to == null) throw new NullReferenceException();

        Texture albedoMap = from.mainTexture;
        to.SetTexture("_AlbedoMap", albedoMap);
        Sk_Keyword(to, "_MK_ALBEDO_MAP", albedoMap != null);
        to.SetColor("_AlbedoColor", from.color);

        Color emissionColor = from.GetColor("_EmissionColor");
        to.SetColor("_EmissionColor", emissionColor);
        Sk_Keyword(to, "_MK_EMISSION", emissionColor != Color.black);
        Texture emissionMap = from.GetTexture("_EmissionMap");
        to.SetTexture("_EmissionMap", emissionMap);
        Sk_Keyword(to, "_MK_EMISSION_MAP", emissionMap != null);

        to.SetColor("_GoochDarkColor", from.GetColor("_GoochDarkColor"));
        to.SetFloat("_IndirectFade", from.GetFloat("_IndirectFade"));

        int renderFace = from.GetInt("_RenderFace");
        if (renderFace == 0)
        {
            to.SetFloat("_RenderFace", 0f);                  // RenderFace.DoubleSided
            to.SetFloat("_AlphaClipping", 1f);
            Sk_Keyword(to, "_MK_ALPHA_CLIPPING", true);
            to.SetFloat("_AlphaCutoff", 0.8f);
            to.SetFloat("_Outline", 3f);                      // Outline.HullClip
            to.SetFloat("_VertexAnimation", 1f);              // VertexAnimation.Sine
            Sk_Keyword(to, "_MK_VERTEX_ANIMATION_SINE", true);
            to.SetFloat("_VertexAnimationIntensity", 0.05f);
            to.SetFloat("_VertexAnimationStutter", 1f);
            to.SetVector("_VertexAnimationFrequency", Vector3.one * 6f);
        }
        else if (renderFace == 1)
        {
            to.SetFloat("_RenderFace", 2f);                  // RenderFace.Front
            to.SetFloat("_AlphaClipping", 0f);
            Sk_Keyword(to, "_MK_ALPHA_CLIPPING", false);
            to.SetFloat("_Outline", 1f);                      // Outline.HullObject
            to.SetFloat("_VertexAnimation", 0f);              // VertexAnimation.Off
            Sk_Keyword(to, "_MK_VERTEX_ANIMATION_SINE", false);
        }
    }

    private static void Sk_Keyword(Material material, string keyword, bool on)
    {
        if (on) material.EnableKeyword(keyword);
        else material.DisableKeyword(keyword);
    }
}
