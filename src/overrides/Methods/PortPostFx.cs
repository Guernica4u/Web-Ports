using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

// WebGL post-processing compatibility.
//
// Audit of the recovered profiles (src/Megabonk/Assets/MonoBehaviour/PP.asset is the run profile,
// PPMenu.asset the menus; the run volume lives on the "PP" object of GeneratedMap/FinalBossMap,
// the menu volume in MainMenu):
//   PP (run):     Bloom on (intensity 1, fastMode driven by the bloom setting at runtime)
//                 Vignette on (black, intensity 0.425, smoothness 0.164)
//                 MotionBlur on in the asset; PPController.SetMotionBlur turns it off unless set
//                 AO on by default (CFVideoSettings.ambientOcclusion = 1), mode = MultiScaleVO
//                 ColorGrading / LensDistortion / DepthOfField present but off
//   PPMenu:       Bloom on, DepthOfField on; AO, Vignette, MotionBlur, ColorGrading, LensDistortion off
//
// Shaders that cannot run on this WebGL GPU (GLES3 / WebGL2, no compute shaders):
//   ScreenSpaceReflections  #pragma target 5.0
//   MultiScaleVO            #pragma target 4.5 and exclude_renderers gles gles3
//   DepthOfField            target 3.5/5.0 passes (WebGL2 is GLES 3.0)
//   Debug Histogram/LightMeter/Vectorscope/Waveform   target 4.5 and exclude gles gles3
//   (editor debug monitors only; the in-game debug overlays use Overlays.shader, target 3.0)
// Bloom, Copy, Uber, FinalPass, MotionBlur and ScalableAO target 3.0 or less and do compile.
//
// The package already refuses to render MultiScaleVO on non-WebGPU WebGL
// (RuntimeUtilities.isWebNonWebGPU) and DepthOfField below shader level 3.5, so the warnings are
// mostly benign. But an effect left enabled on a dead shader is a trap: the volume keeps the
// override, and anything that turns it on again (PPController.SetAO on the saved setting) walks
// straight into it. This file switches off every effect whose shader the GPU cannot run when a
// scene loads, keeps everything else, and repairs volumes whose profile reference is missing.

public partial class PPController
{
    // Pfx_: Awake resolves bloom/motionBlur/ao from the volume profile. With a lost profile
    // reference they stay null and Start throws on the first SetBloom, which skips the motion
    // blur and AO updates too. Runs from the sceneLoaded hook, before Start.
    internal void Pfx_EnsureSettings()
    {
        PostProcessVolume volume = this.GetComponent<PostProcessVolume>();
        bool awakeFailed = volume == null;
        if (volume == null) volume = UnityEngine.Object.FindFirstObjectByType<PostProcessVolume>();
        if (volume == null) return;
        PostProcessProfile profile = volume.profile;
        if (profile == null) return;

        bool hadHandles = this.bloom != null || this.motionBlur != null || this.ao != null;
        Pfx_PostFx.Pfx_EnsureSetting<UnityEngine.Rendering.PostProcessing.Bloom>(profile, false);
        Pfx_PostFx.Pfx_EnsureSetting<MotionBlur>(profile, false);
        Pfx_PostFx.Pfx_EnsureSetting<AmbientOcclusion>(profile, true);

        profile.TryGetSettings(out this.bloom);
        profile.TryGetSettings(out this.motionBlur);
        profile.TryGetSettings(out this.ao);

        // Awake only throws when GetComponent<PostProcessVolume>() was null, and then it never
        // subscribed. Subscribe by hand (Awake would look the component up again), once.
        if (awakeFailed && !hadHandles) CurrentSettings.A_SettingUpdated += this.OnSettingUpdated;
    }
}

public partial class SlowmoPP
{
    // Pfx_: Awake dereferences the ColorGrading/LensDistortion settings before it subscribes to
    // the status-effect and time-scale events. If they were missing it threw and left the
    // subscriptions undone; with the settings present it is safe to run it again.
    internal void Pfx_EnsureSettings()
    {
        if (this.volume == null) this.volume = this.GetComponent<PostProcessVolume>();
        if (this.volume == null) this.volume = UnityEngine.Object.FindFirstObjectByType<PostProcessVolume>();
        if (this.volume == null) return;
        PostProcessProfile profile = this.volume.profile;
        if (profile == null) return;

        Pfx_PostFx.Pfx_EnsureSetting<ColorGrading>(profile, false);
        Pfx_PostFx.Pfx_EnsureSetting<LensDistortion>(profile, false);

        bool broken = this.cg == null || this.lens == null;
        if (this.cg == null) this.cg = profile.GetSetting<ColorGrading>();
        if (this.lens == null) this.lens = profile.GetSetting<LensDistortion>();
        if (broken && this.cg != null && this.lens != null) this.Awake();
    }
}

public partial class DeathPP
{
    // Pfx_: Awake only throws when the volume or its profile was null - it assigns the settings
    // without dereferencing them, then subscribes. Repair the handles so Update cannot throw
    // when the player dies, and re-run Awake only in the case that left it unsubscribed.
    internal void Pfx_EnsureSettings()
    {
        bool volumeMissing = this.volume == null;
        if (this.volume == null) this.volume = this.GetComponent<PostProcessVolume>();
        if (this.volume == null) this.volume = UnityEngine.Object.FindFirstObjectByType<PostProcessVolume>();
        if (this.volume == null) return;
        PostProcessProfile profile = this.volume.profile;
        if (profile == null) return;

        Pfx_PostFx.Pfx_EnsureSetting<ColorGrading>(profile, false);
        Pfx_PostFx.Pfx_EnsureSetting<Vignette>(profile, false);

        if (this.cg == null) this.cg = profile.GetSetting<ColorGrading>();
        if (this.vignette == null) this.vignette = profile.GetSetting<Vignette>();
        if (volumeMissing) this.Awake();
    }
}

internal static class Pfx_PostFx
{
    private static bool Pfx_seenScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Pfx_Boot()
    {
        Pfx_seenScene = false;
        SceneManager.sceneLoaded -= Pfx_OnSceneLoaded;
        SceneManager.sceneLoaded += Pfx_OnSceneLoaded;
    }

    // Fallback for the first scene should sceneLoaded not fire for it.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Pfx_BootAfterScene()
    {
        if (!Pfx_seenScene) Pfx_Apply(SceneManager.GetActiveScene().name);
    }

    private static void Pfx_OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Pfx_seenScene = true;
        Pfx_Apply(scene.name);
    }

    private static void Pfx_Apply(string sceneName)
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer) return;

        PostProcessResources resources = Pfx_FindResources();

        foreach (PostProcessVolume volume in UnityEngine.Object.FindObjectsByType<PostProcessVolume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Pfx_FixVolume(volume, resources, sceneName);
        foreach (PostProcessLayer layer in UnityEngine.Object.FindObjectsByType<PostProcessLayer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Pfx_FixLayer(layer, resources);

        foreach (PPController c in UnityEngine.Object.FindObjectsByType<PPController>(FindObjectsInactive.Include, FindObjectsSortMode.None)) c.Pfx_EnsureSettings();
        foreach (SlowmoPP c in UnityEngine.Object.FindObjectsByType<SlowmoPP>(FindObjectsInactive.Include, FindObjectsSortMode.None)) c.Pfx_EnsureSettings();
        foreach (DeathPP c in UnityEngine.Object.FindObjectsByType<DeathPP>(FindObjectsInactive.Include, FindObjectsSortMode.None)) c.Pfx_EnsureSettings();
    }

    private static void Pfx_FixVolume(PostProcessVolume volume, PostProcessResources resources, string sceneName)
    {
        if (volume == null) return;

        // profileRef is the internal clone once something touched volume.profile (PPController,
        // SlowmoPP and DeathPP Awake all do), otherwise the shared asset. Sanitize the one that is
        // actually rendered.
        PostProcessProfile profile = volume.HasInstantiatedProfile() ? volume.profile : volume.sharedProfile;
        bool emptyClone = volume.sharedProfile == null && (profile == null || profile.settings.Count == 0);
        if (profile == null || emptyClone)
        {
            string source = "loaded profile";
            profile = Pfx_FindProfile(sceneName);
            if (profile == null)
            {
                profile = Pfx_BuildFallbackProfile();
                source = "runtime fallback";
            }
            volume.sharedProfile = profile;
            if (volume.HasInstantiatedProfile()) volume.profile = null; // drop the empty clone; profileRef reads sharedProfile again
            Debug.LogWarning("[Pfx] PostProcessVolume '" + volume.name + "' had no profile reference; assigned '" + profile.name + "' (" + source + ")");
        }

        Pfx_Sanitize(profile, resources);
    }

    private static void Pfx_Sanitize(PostProcessProfile profile, PostProcessResources resources)
    {
        if (profile == null) return;

        AmbientOcclusion ao;
        if (profile.TryGetSettings(out ao))
        {
            bool multiScale = ao.mode.value == AmbientOcclusionMode.MultiScaleVolumetricObscurance;
            bool supported;
            if (multiScale)
            {
                // Same requirements the package itself checks: the GLES-excluded shader, the four
                // compute kernels and a compute-capable device (WebGL has none).
                supported = SystemInfo.supportsComputeShaders
                    && Pfx_Supported(resources != null ? resources.shaders.multiScaleAO : null, "Hidden/PostProcessing/MultiScaleVO")
                    && resources != null
                    && resources.computeShaders.multiScaleAODownsample1 != null
                    && resources.computeShaders.multiScaleAODownsample2 != null
                    && resources.computeShaders.multiScaleAORender != null
                    && resources.computeShaders.multiScaleAOUpsample != null;
            }
            else
            {
                supported = Pfx_Supported(resources != null ? resources.shaders.scalableAO : null, "Hidden/PostProcessing/ScalableAO");
            }
            if (!supported)
                Pfx_Disable(ao, "AmbientOcclusion (" + (multiScale ? "MultiScaleVO" : "ScalableAO") + ")");
        }

        ScreenSpaceReflections ssr;
        if (profile.TryGetSettings(out ssr) &&
            (SystemInfo.graphicsShaderLevel < 50 ||
             !Pfx_Supported(resources != null ? resources.shaders.screenSpaceReflections : null, "Hidden/PostProcessing/ScreenSpaceReflections")))
            Pfx_Disable(ssr, "ScreenSpaceReflections");

        // DownsampleAndPrefilter is a target 5.0 pass and runs every frame, so a device below
        // shader level 50 must not keep DepthOfField on even if the shader reports support.
        DepthOfField dof;
        if (profile.TryGetSettings(out dof) &&
            (SystemInfo.graphicsShaderLevel < 50 ||
             !Pfx_Supported(resources != null ? resources.shaders.depthOfField : null, "Hidden/PostProcessing/DepthOfField")))
            Pfx_Disable(dof, "DepthOfField");
    }

    // active = false is what makes it stick: volume blending skips inactive settings, so a later
    // SetAO/SetBloom style call on the enabled override cannot bring the effect back.
    private static void Pfx_Disable(PostProcessEffectSettings settings, string label)
    {
        bool wasOn = settings.enabled.value;
        settings.active = false;
        settings.enabled.Override(false);
        if (wasOn) Debug.LogWarning("[Pfx] " + label + " shader is not supported on this GPU; disabled.");
    }

    private static void Pfx_FixLayer(PostProcessLayer layer, PostProcessResources resources)
    {
        if (layer == null) return;

        // Init only assigns the resource asset when one is given; the serialized one is normally
        // intact and this is then a no-op.
        if (resources != null) layer.Init(resources);

        PostProcessDebugLayer debug = layer.debugLayer;
        if (debug != null && debug.debugOverlay != DebugOverlay.None && !Pfx_OverlaySupported(debug.debugOverlay, resources))
        {
            Debug.LogWarning("[Pfx] debug overlay " + debug.debugOverlay + " needs an unsupported shader; turned off.");
            debug.RequestDebugOverlay(DebugOverlay.None);
        }

        if (layer.antialiasingMode == PostProcessLayer.Antialiasing.TemporalAntialiasing &&
            !Pfx_Supported(resources != null ? resources.shaders.temporalAntialiasing : null, "Hidden/PostProcessing/TemporalAntialiasing"))
        {
            layer.antialiasingMode = PostProcessLayer.Antialiasing.None;
            Debug.LogWarning("[Pfx] Temporal AA is not supported on this GPU; using None.");
        }
    }

    private static bool Pfx_OverlaySupported(DebugOverlay overlay, PostProcessResources resources)
    {
        Shader shader = resources != null ? resources.shaders.debugOverlays : null;
        return overlay == DebugOverlay.None || Pfx_Supported(shader, "Hidden/PostProcessing/Debug/Overlays");
    }

    private static bool Pfx_Supported(Shader shader, string name)
    {
        if (shader == null) shader = Shader.Find(name);
        return shader != null && shader.isSupported;
    }

    private static PostProcessResources Pfx_FindResources()
    {
        foreach (PostProcessResources resources in Resources.FindObjectsOfTypeAll<PostProcessResources>())
            if (resources != null) return resources;
        return null;
    }

    private static PostProcessProfile Pfx_FindProfile(string sceneName)
    {
        string preferred = sceneName == "MainMenu" ? "PPMenu" : "PP";
        PostProcessProfile any = null;
        foreach (PostProcessProfile profile in Resources.FindObjectsOfTypeAll<PostProcessProfile>())
        {
            if (profile == null || profile.settings.Count == 0) continue;
            if (profile.name == preferred) return profile;
            if (any == null) any = profile;
        }
        return any;
    }

    internal static T Pfx_EnsureSetting<T>(PostProcessProfile profile, bool disable) where T : PostProcessEffectSettings
    {
        T setting = profile.GetSetting<T>();
        if (setting != null) return setting;
        setting = profile.AddSettings<T>();
        setting.enabled.Override(false);
        if (disable) setting.active = false;
        Debug.LogWarning("[Pfx] profile '" + profile.name + "' was missing " + typeof(T).Name + "; added it disabled.");
        return setting;
    }

    // Copy of the run look (PP.asset) built from the package defaults, used only when no profile
    // asset is loaded at all. Values are the ones serialized in PP.asset; AO is added but kept off
    // because its MultiScaleVO mode cannot run here.
    private static PostProcessProfile Pfx_BuildFallbackProfile()
    {
        PostProcessProfile profile = ScriptableObject.CreateInstance<PostProcessProfile>();
        profile.name = "Pfx_Fallback";

        UnityEngine.Rendering.PostProcessing.Bloom bloom = profile.AddSettings<UnityEngine.Rendering.PostProcessing.Bloom>();
        bloom.enabled.Override(true);
        bloom.intensity.Override(1f);
        bloom.threshold.Override(1f);
        bloom.softKnee.Override(0.5f);
        bloom.clamp.Override(65472f);
        bloom.diffusion.Override(7f);
        bloom.color.Override(Color.white);
        bloom.fastMode.Override(false);

        Vignette vignette = profile.AddSettings<Vignette>();
        vignette.enabled.Override(true);
        vignette.color.Override(Color.black);
        vignette.intensity.Override(0.425f);
        vignette.smoothness.Override(0.164f);

        ColorGrading grading = profile.AddSettings<ColorGrading>();
        grading.enabled.Override(false);
        grading.colorFilter.Override(Color.white);
        grading.saturation.Override(0f);
        grading.postExposure.Override(0f);
        grading.contrast.Override(0f);

        LensDistortion lens = profile.AddSettings<LensDistortion>();
        lens.enabled.Override(false);
        lens.intensity.Override(0f);

        MotionBlur motionBlur = profile.AddSettings<MotionBlur>();
        motionBlur.enabled.Override(false);
        motionBlur.shutterAngle.Override(360f);
        motionBlur.sampleCount.Override(14);

        AmbientOcclusion ao = profile.AddSettings<AmbientOcclusion>();
        ao.active = false;
        ao.enabled.Override(false);
        ao.mode.Override(AmbientOcclusionMode.ScalableAmbientObscurance);
        ao.intensity.Override(0.7f);
        ao.ambientOnly.Override(true);
        ao.thicknessModifier.Override(3.46f);

        DepthOfField dof = profile.AddSettings<DepthOfField>();
        dof.enabled.Override(false);
        dof.focusDistance.Override(10.71f);
        dof.aperture.Override(0.1f);
        dof.focalLength.Override(15f);

        return profile;
    }
}
