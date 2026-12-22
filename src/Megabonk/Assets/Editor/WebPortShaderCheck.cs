using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

/// <summary>Compiles one variant of every pass of every project shader for GLES3, plus the variants its materials use.
/// Unity.exe -batchmode -quit -buildTarget WebGL -projectPath src/Megabonk -executeMethod WebPortShaderCheck.Run</summary>
public static class WebPortShaderCheck
{
    public static void Run()
    {
        int bad = 0, n = 0;
        var used = AssetDatabase.FindAssets("t:Material").Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))).Where(m => m && m.shader).ToLookup(m => m.shader);
        foreach (var path in AssetDatabase.FindAssets("t:Shader", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
        {
            var s = AssetDatabase.LoadAssetAtPath<Shader>(path);
            foreach (var m in ShaderUtil.GetShaderMessages(s).Where(m => m.severity == ShaderCompilerMessageSeverity.Error)) { bad++; Debug.Log($"[ShaderCheck] {path}: {m.message} ({m.file}:{m.line})"); }
            var data = ShaderUtil.GetShaderData(s);
            for (int i = 0; i < Math.Min(1, data.SubshaderCount); i++)
                for (int p = 0; p < data.GetSubshader(i).PassCount; p++)
                {
                    var pass = data.GetSubshader(i).GetPass(p);
                    foreach (var kw in used[s].Select(m => m.shaderKeywords).Append(new string[0]).GroupBy(k => string.Join(" ", k.OrderBy(x => x))).Select(g => g.First()))
                    {
                        if (!pass.HasShaderStage(ShaderType.Vertex)) continue;
                        n++;
                        foreach (var extra in new[] { new[] { "DIRECTIONAL" }, new[] { "DIRECTIONAL", "SHADOWS_SCREEN", "LIGHTPROBE_SH", "FOG_EXP2", "INSTANCING_ON" } })
                        {
                            var all = kw.Concat(extra).ToArray(); bool failed = false;
                            foreach (var stage in new[] { ShaderType.Vertex, ShaderType.Fragment })
                            {
                                var r = pass.CompileVariant(stage, all, ShaderCompilerPlatform.GLES3x, BuildTarget.WebGL);
                                foreach (var m in r.Messages.Where(m => m.severity == ShaderCompilerMessageSeverity.Error)) { failed = true; Debug.Log($"[ShaderCheck] {path} pass {pass.Name} [{string.Join(" ", all)}]: {m.message} ({m.file}:{m.line})"); }
                            }
                            if (failed) bad++;
                        }
                    }
                }
        }
        Debug.Log($"[ShaderCheck] {n} variants, {bad} bad");
    }
}
