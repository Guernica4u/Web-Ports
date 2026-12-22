using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

/// Compiles the real Unity packages for the WebGL player, so the DLLs can replace the
/// hollow ones AssetRipper wrote (same assembly names, so scene script references hold).
public static class PkgBuild
{
    public static void Build()
    {
        string outDir = Path.GetFullPath("Out");
        Directory.CreateDirectory(outDir);
        var s = new ScriptCompilationSettings { target = BuildTarget.WebGL, group = BuildTargetGroup.WebGL };
        var r = PlayerBuildInterface.CompilePlayerScripts(s, outDir);
        int n = r.assemblies == null ? 0 : r.assemblies.Count;
        Debug.Log("[PkgBuild] assemblies=" + n);
        if (n == 0) EditorApplication.Exit(1);
    }
}
