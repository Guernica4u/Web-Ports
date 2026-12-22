// Hand-ported UI / HUD members. Bodies were recovered from the decompiled output and the
// machine code (python tools/disasm.py), which is where the lost constants come from.
// Only genuinely-null scene references are guarded; those spots are marked with a comment.

public partial class MapTitle
{
}

public partial class CinematicBars
{
}

public partial class UiAnimation
{
}

public partial class MinimapUi
{
}

public partial class SpawnPlayerPortal
{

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
