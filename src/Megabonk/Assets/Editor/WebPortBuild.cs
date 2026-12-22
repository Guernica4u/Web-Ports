using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Batch-mode WebGL builder for the browser port.
/// Entry point: Unity.exe -batchmode -quit -projectPath src/Megabonk -executeMethod WebPortBuild.Build -webglOut "&lt;dir&gt;"
/// </summary>
public static class WebPortBuild
{
    public const string TemplateName = "PROJECT:Megabonk";

    private static string Arg(string name, string fallback)
    {
        var args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == name) return args[i + 1];
        return fallback;
    }

    public static void Configure()
    {
        // The recovered desktop project has no authored WebGL player settings. In 2023.2 the
        // linker reads initialMemorySize/maximumMemorySize, not the legacy memorySize field.
        PlayerSettings.WebGL.memorySize = 2048;
        PlayerSettings.WebGL.initialMemorySize = 2048;
        PlayerSettings.WebGL.maximumMemorySize = 4096;
        PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
        // Gzip + JS decompression fallback: GitHub Pages cannot send Content-Encoding, and the raw
        // data/wasm files are over GitHub's 100 MB per-file limit. The loader decompresses in JS.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.template = TemplateName;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithStacktrace;
        PlayerSettings.WebGL.threadsSupport = false;
        PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
        PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.WebGL.powerPreference = WebGLPowerPreference.HighPerformance;

        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.WebGL, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetIl2CppCompilerConfiguration(UnityEditor.Build.NamedBuildTarget.WebGL, Il2CppCompilerConfiguration.Release);
        PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL, ManagedStrippingLevel.Disabled);
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.WebGL.initialMemorySize = 2048;


        // Precompiled Windows-only plugins cannot load in a browser. Everything under Plugins
        // except Rewired_Windows is managed and stays referenced; Rewired_Windows is skipped via
        // its .meta in tools/exclude-plugins (see docs/PORT_PLAN.md).
        AssetDatabase.Refresh();
        ConfigureSpeed(Environment.GetCommandLineArgs().Contains("-webglFast"));
        ConfigureInstancingStripping();
    }

    /// <summary>
    /// Shader variant stripping is separate from managed stripping. GraphicsSettings "Instancing
    /// Variants" is Strip Unused (0) in the shipped project: a shader's INSTANCING_ON variants are
    /// dropped unless a material included in the build uses that shader with GPU instancing enabled.
    /// GrassChunkManager.RenderGrass switches material.enableInstancing on at runtime, which the
    /// build-time analysis cannot see, so keep every instancing variant (2 = Keep All). The mapping
    /// is 0 = Strip Unused, 1 = Strip All, 2 = Keep All (com.unity.scriptablebuildpipeline
    /// GraphicsSettingsApi.cs maps m_ForceInstancingStrip to 1 and m_ForceInstancingKeep to 2).
    /// </summary>
    private static void ConfigureInstancingStripping()
    {
        var getGraphicsSettings = typeof(GraphicsSettings).GetMethod("GetGraphicsSettings", BindingFlags.Static | BindingFlags.NonPublic);
        UnityEngine.Object graphicsSettings = getGraphicsSettings?.Invoke(null, null) as UnityEngine.Object;
        if (graphicsSettings == null)
            graphicsSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset").FirstOrDefault();
        if (graphicsSettings == null)
        {
            Debug.LogWarning("[WebPortBuild] GraphicsSettings not found; INSTANCING_ON variants may be stripped");
            return;
        }
        var settings = new SerializedObject(graphicsSettings);
        var instancing = settings.FindProperty("m_InstancingStripping");
        if (instancing == null)
        {
            Debug.LogWarning("[WebPortBuild] m_InstancingStripping not found; INSTANCING_ON variants may be stripped");
            return;
        }
        int before = instancing.intValue;
        instancing.intValue = 2;   // Keep All
        settings.ApplyModifiedPropertiesWithoutUndo();
        Debug.Log($"[WebPortBuild] instancing shader stripping {before} -> {instancing.intValue} (Keep All)");
    }

    /// <summary>-webglFast: quick to build, slow to run, with function names in stack traces. For testing only.</summary>
    private static void ConfigureSpeed(bool fast)
    {
        string mode = fast ? "BuildTimes" : "RuntimeSpeed";
        EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", mode);
        var prop = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.WebGL.UserBuildSettings")).FirstOrDefault(t => t != null)?.GetProperty("codeOptimization");
        if (prop != null) prop.SetValue(null, Enum.Parse(prop.PropertyType, mode));
        PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.WebGL, fast ? UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize : UnityEditor.Build.Il2CppCodeGeneration.OptimizeSpeed);
        PlayerSettings.WebGL.debugSymbolMode = fast ? WebGLDebugSymbolMode.Embedded : WebGLDebugSymbolMode.Off;
        Debug.Log($"[WebPortBuild] code optimisation {prop?.GetValue(null)} (property found: {prop != null})");
    }

    public static void Build()
    {
        Configure();
        string outDir = Arg("-webglOut", Path.GetFullPath("Build/WebGL"));
        Directory.CreateDirectory(outDir);
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Debug.Log($"[WebPortBuild] building {scenes.Length} scenes -> {outDir}");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[WebPortBuild] result={report.summary.result} errors={report.summary.totalErrors} size={report.summary.totalSize}");
        if (report.summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}


