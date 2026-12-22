// Hand-ported UI / HUD members. Bodies were recovered from the decompiled output and the
// machine code (python tools/disasm.py), which is where the lost constants come from.
// Only genuinely-null scene references are guarded; those spots are marked with a comment.

public partial class MapTitle
{
    public void StartAnimation()
    {
        if (MapController.isFinalBossStage) return;

        this.gameObject.SetActive(true);
        this.started = true;
        this.done = false;
        this.totalTimer = 0f;
        this.alphaTimer = 0f;
        this.isFading = false;
        this.isTyping = false;
        this.hasPlayedSfx = false;
        this.t_description.text = string.Empty;

        this.runConfig = MapController.runConfig;
        if (this.runConfig == null) return;

        if (MapController.__field_currentMap.eMap == EMap.Graveyard)
        {
            if (this.numTimesShowed <= 0)
            {
                this.t_tier.text = string.Empty;
                // cryptTitle is not wired in the shipped scenes (empty YAML reference), so guard it.
                if (this.cryptTitle != null) this.t_title.text = this.cryptTitle.GetLocalizedString();
            }
            else
            {
                this.SetMapText();
            }
            this.numTimesShowed += 1;
        }
        else
        {
            this.SetMapText();
        }

        this.titleCanvasGroup.transform.localScale = Vector3.one * 0.8f;
        this.titleCanvasGroup.alpha = 0f;
        this.alphaTimer = 0f;
    }
}

public partial class CinematicBars
{
    public void InstaShow()
    {
        this.isShowing = true;
        this.moveTimer = 1f;
        this.topBar.gameObject.SetActive(true);
        this.bottomBar.gameObject.SetActive(true);
        this.topBar.anchoredPosition = Vector2.zero;
        this.bottomBar.anchoredPosition = Vector2.zero;
    }
}

public partial class UiAnimation
{
    public void CrossFadeAndScaleIn(float time, EEasing easing = (EEasing)0)
    {
        // The machine code checks/collects the children before each of the two fades.
        this.CheckSubElements();
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(0f, 0f, true);
        this.CheckSubElements();
        foreach (MaskableGraphic g in this.subElements) g.CrossFadeAlpha(1f, time, true);
        this.Scale(0f, 0f, easing);
        this.Scale(1f, time, easing);
    }
}

public partial class MinimapUi
{
    public void Awake()
    {
        this.UpdateScale(SaveManager.__field_Instance.config.cfGameSettings.minimap_size);
        Color color = this.jammer.color;
        this.jammerColor = color;
        this.jammerColorClear = new Color(color.r, color.g, color.b, 0f);
        MinimapCamera.A_RotationUpdated += new Action<float>(this.OnRotationUpdated);
        CurrentSettings.A_SettingUpdated += new Action<string, object, object>(this.OnSettingUpdated);
    }

    public void Update()
    {
        if (!this.IsJammed())
        {
            if (!this.jammer.enabled) return;
        }
        if (this.IsJammed())
        {
            if (!this.jammer.enabled) this.jammer.enabled = true;
            this.jammer.color = Color.Lerp(this.jammer.color, this.jammerColor, Mathf.Clamp01(MyTime.deltaTime * 0.3f));
            return;
        }
        this.jammer.color = Color.Lerp(this.jammer.color, this.jammerColorClear, Mathf.Clamp01(MyTime.deltaTime));
        if (this.jammer.color.a <= 0.02f) this.jammer.enabled = false;
    }
}

public partial class SpawnPlayerPortal
{
    public void StartPortal()
    {
        if (MapController.index != 0 || SaveManager.__field_Instance.config.cfGameSettings.skip_portal_animation != 1)
        {
            this.StartCoroutine(this.Ud_DoPortalImpl());
            return;
        }

        Vector3 forward = this.transform.forward;
        MyPlayer.Instance.Spawn(this.transform.position, forward, false);
        MyPlayer.Instance.playerInput.SetSpawnDirection(VectorExtensions.XZVector(-forward), 0f);
        Transform cameraTransform = PlayerCamera.Instance.transform;
        cameraTransform.position = this.transform.position - forward * 5f + Vector3.up * 5f;
        cameraTransform.LookAt(this.transform);
        GameManager.Instance.StartPlaying();
        UiManager.Instance.mapTile.StartAnimation();
        PlayerCamera.Instance.cameraState = PlayerCamera.ECameraState.Player3rd;
        this.blockObjectSpawns.transform.parent = null;
        this.blockObjectSpawns.AddComponent<DestroyObject>().time = 1f;
        A_PortalClosed?.Invoke();
        Destroy(this.gameObject);
    }

    // The iterator body of _DoPortal_d__12. The exact member name DoPortalImpl already exists in
    // MapGen3.cs; a second copy of a name with no base counterpart is appended as a new member and
    // fails with CS0111, so the body lives under the Ud_ helper prefix and StartPortal routes here.
    // Types are fully qualified because this helper is appended to the class as its own compilation unit.
    private System.Collections.IEnumerator Ud_DoPortalImpl()
    {
        A_PortalOpen?.Invoke();
        Assets.Scripts.Actors.Player.MyPlayer player = Assets.Scripts.Actors.Player.MyPlayer.Instance;
        UnityEngine.Vector3 forward = this.transform.forward;
        player.Spawn(this.transform.position - forward * 3f, forward, false);
        this.playerStartPosition = player.transform.position;
        this.desiredPosition = this.playerStartPosition + forward * 6f;
        PlayerCamera.Instance.StartPortalCamera(this.portalRender);
        player.gameObject.SetActive(false);
        GameManager.Instance.cutscene = true;
        UiManager.Instance.cinematicBars.InstaShow();
        this.portalScale = this.portalRender.localScale;
        this.open = true;
        this.audioLoop.Play();
        yield return new UnityEngine.WaitForSeconds(0.5f);
        yield return new UnityEngine.WaitForSeconds(1f);
        yield return new UnityEngine.WaitForSeconds(this.openTime);

        player = Assets.Scripts.Actors.Player.MyPlayer.Instance;
        player.gameObject.SetActive(true);
        this.movePlayer = true;
        player.playerRenderer.ForceMoving(true);
        player.PauseInventory(true);
        this.audioPassing.PlayDelayed(this.moveTime * 0.2f);
        this.Invoke("PassShake", this.moveTime * 0.2f + 0.1f);
        this.passingFx.gameObject.SetActive(true);
        this.passingFx.Play();
        yield return new UnityEngine.WaitForSeconds(this.moveTime);

        this.movePlayer = false;
        Assets.Scripts.Actors.Player.MyPlayer.Instance.playerRenderer.ForceMoving(false);
        PlayerCamera.Instance.isPortalCameraFocusingPlayer = true;
        this.open = false;
        this.audioClose.Play();
        yield return new UnityEngine.WaitForSeconds(this.openTime * 2f);

        this.audioLoop.Stop();
        A_PortalClosed?.Invoke();
        PlayerCamera.Instance.cameraState = PlayerCamera.ECameraState.Player3rd;
        GameManager.Instance.StartPlaying();
        Assets.Scripts.Actors.Player.MyPlayer.Instance.PauseInventory(false);
        UiManager.Instance.mapTile.StartAnimation();
        GameManager.Instance.cutscene = false;
        UiManager.Instance.cinematicBars.Hide();
        yield return new UnityEngine.WaitForSeconds(2f);
        Destroy(this.gameObject);
    }
}
