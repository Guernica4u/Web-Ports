using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

// WebGL camera / quality guards for the run camera.
//
// The run scene's only post-processing setup is one global PostProcessVolume (PP.asset: bloom,
// a mild vignette 0.261/0.164, AO disabled) driven by the PostProcessLayer on the main Camera
// (stopNaNPropagation 1, antialiasingMode None, finalBlitToCameraTarget 0). The camera is HDR and
// allowMSAA, and every camera in GeneratedMap.unity serializes m_AllowMSAA: 1.
//
// What the player actually runs with (read from the built data, not the editor asset): the WebGL
// build bakes QualitySettings level 3 "High" (m_PerPlatformDefaultQuality.WebGL = 3) and High has
// antiAliasing 0, so camera MSAA is off by default. The one runtime path that can raise it is the
// game's "anti_aliasing" video setting (CFVideoSettings.anti_aliasing, default 0):
// CurrentSettings.OnSettingUpdated sets QualitySettings.antiAliasing = 2^value, which enables
// MSAA on all of these cameras. PPv2 then allocates its own float render targets and blits through
// them; WebGL2 only guarantees single-sample float colour buffers (EXT_color_buffer_half_float /
// EXT_color_buffer_float do not cover multisampled formats), so a multisampled HDR target feeding
// the PP blit chain is exactly the configuration that can resolve to black.
//
// This guard does nothing unless that setting is turned on, so the game's look is unchanged.
namespace WebPort
{
    internal static class Rd_RenderGuard
    {
        private static int Rd_loggedAa = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Rd_Boot()
        {
            if (Application.platform != RuntimePlatform.WebGLPlayer) return;
            SceneManager.sceneLoaded -= Rd_OnSceneLoaded;
            SceneManager.sceneLoaded += Rd_OnSceneLoaded;
            Rd_HookSettings();
            Rd_ClampMsaa();
        }

        private static void Rd_OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Rd_HookSettings();
            Rd_ClampMsaa();
        }

        // CurrentSettings is a session-wide static and some owners null the event in OnDestroy,
        // so re-add the handler whenever it is missing instead of subscribing once.
        private static void Rd_HookSettings()
        {
            Action<string, object, object> hook = Rd_OnSettingUpdated;
            Delegate current = CurrentSettings.A_SettingUpdated;
            if (current != null)
            {
                foreach (Delegate d in current.GetInvocationList())
                {
                    if (d.Method == hook.Method && d.Target == hook.Target) return;
                }
            }
            CurrentSettings.A_SettingUpdated += hook;
        }

        private static void Rd_OnSettingUpdated(string name, object oldValue, object newValue)
        {
            if (name == "anti_aliasing") Rd_ClampMsaa();
        }

        private static void Rd_ClampMsaa()
        {
            if (Application.platform != RuntimePlatform.WebGLPlayer) return;
            int aa = QualitySettings.antiAliasing;
            if (aa == 0) return;
            Camera main = Camera.main;
            if (main == null || !main.allowHDR || !main.allowMSAA) return;
            PostProcessLayer layer = main.GetComponent<PostProcessLayer>();
            if (layer == null || !layer.enabled) return;
            QualitySettings.antiAliasing = 0;
            if (Rd_loggedAa != aa)
            {
                Rd_loggedAa = aa;
                Debug.LogWarning("[Rd] MSAA " + aa + "x is not usable on the HDR camera with post-processing in WebGL (multisampled float targets are not supported); QualitySettings.antiAliasing forced to 0.");
            }
        }
    }
}
