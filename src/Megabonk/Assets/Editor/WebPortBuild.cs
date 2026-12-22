using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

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
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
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


