using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// WebGL buffering animation.
//
// Cause: the BufferingAnimation object in MainMenu/GeneratedMap/FinalBossMap carries a VideoPlayer
// whose source is an embedded VideoClip (Assets/VideoClip/Buffering3.webm). The WebGL player cannot
// decode VideoClip assets ("Embedded video clips are not supported by the WebGL player"), so the
// video never renders into the Buffering RenderTexture and the RawImages that display it stay a
// black square.
//
// Fix: on WebGL, drop the clip, switch the player to the URL source and point it at the same webm
// served from StreamingAssets (copied there by the port). If the URL cannot be prepared (missing
// file, browser without WebM support, blocked autoplay), the RawImages showing that render texture
// are disabled so the black square is not visible.
//
// The VideoPlayer has no script of its own, so the work is hung off AlwaysUi.Awake: AlwaysUI owns
// the BufferingAnimation child and exists in every scene that has the video.
public partial class AlwaysUi
{
    private readonly HashSet<RawImage> Vd_hidden = new HashSet<RawImage>();

    // RVA: 0x515840 VA: 0x180515840 (recovered body, unchanged; WebGL video setup added)
    public void Awake()
    {
        AlwaysUi alwaysUi1 = AlwaysUi.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (alwaysUi1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            AlwaysUi.Instance = this;
#if UNITY_WEBGL && !UNITY_EDITOR
            this.Vd_SetupBufferingVideos();
#endif
            return;
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private const string Vd_BufferingFile = "Buffering3.webm";

    private void Vd_SetupBufferingVideos()
    {
        foreach (VideoPlayer vp in this.GetComponentsInChildren<VideoPlayer>(true))
        {
            if (vp == null) continue;
            vp.Stop();
            vp.clip = null;
            vp.source = VideoSource.Url;
            vp.url = Vd_StreamingUrl(Vd_BufferingFile);
            vp.playOnAwake = true;
            vp.isLooping = true;
            vp.audioOutputMode = VideoAudioOutputMode.None;   // muted, so browsers allow autoplay
            vp.errorReceived += (source, message) =>
            {
                Debug.LogWarning("[Vd] buffering video failed: " + message);
                this.Vd_Hide(source);
            };
            vp.prepareCompleted += source =>
            {
                this.Vd_Show(source);
                source.Play();
            };
            vp.Play();
            this.StartCoroutine(this.Vd_Watch(vp));
        }
    }

    // StreamingAssets is served next to index.html on WebGL; make an absolute URL when Unity only
    // reports a relative folder so the browser video element can resolve it.
    private static string Vd_StreamingUrl(string fileName)
    {
        string dir = Application.streamingAssetsPath;
        if (string.IsNullOrEmpty(dir)) dir = "StreamingAssets";
        string url = dir.TrimEnd('/') + "/" + fileName;
        if (url.Contains("://")) return url;
        string page = Application.absoluteURL;
        if (string.IsNullOrEmpty(page)) return url;
        int cut = page.IndexOfAny(new[] { '?', '#' });
        if (cut >= 0) page = page.Substring(0, cut);
        int slash = page.LastIndexOf('/');
        if (slash >= 0) page = page.Substring(0, slash + 1);
        return page + url.TrimStart('/');
    }

    private IEnumerator Vd_Watch(VideoPlayer vp)
    {
        float waited = 0f;
        while (waited < 2f && vp != null && !vp.isPrepared)
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }
        if (vp == null) yield break;
        if (vp.isPrepared)
        {
            this.Vd_Show(vp);
        }
        else
        {
            Debug.LogWarning("[Vd] buffering video did not prepare, hiding the buffering image");
            this.Vd_Hide(vp);
        }
    }

    private void Vd_Hide(VideoPlayer vp)
    {
        Texture tex = vp != null ? vp.targetTexture : null;
        if (tex == null) return;
        foreach (RawImage ri in UnityEngine.Object.FindObjectsByType<RawImage>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (ri == null || ri.texture != tex || !ri.enabled) continue;
            ri.enabled = false;
            this.Vd_hidden.Add(ri);
        }
    }

    private void Vd_Show(VideoPlayer vp)
    {
        if (vp == null || this.Vd_hidden.Count == 0) return;
        Texture tex = vp.targetTexture;
        List<RawImage> shown = null;
        foreach (RawImage ri in this.Vd_hidden)
        {
            if (ri == null) continue;
            if (tex != null && ri.texture != tex) continue;
            ri.enabled = true;
            if (shown == null) shown = new List<RawImage>();
            shown.Add(ri);
        }
        if (shown == null) return;
        foreach (RawImage ri in shown) this.Vd_hidden.Remove(ri);
    }
#endif
}
