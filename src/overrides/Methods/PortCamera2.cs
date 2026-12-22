using System;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;

// Hand-ported run-camera members, checked against the native x64 bodies (tools/disasm.py).
//
// The run camera is PlayerCamera (there is exactly one in GeneratedMap.unity, wired as
// GameManager.playerCamera). Every frame PlayerInput.Update calls CameraInput(cameraRotation)
// when the cursor is locked (or MovePositionOnly when it is not): CameraInput sets the rig
// rotation from the player's pitch/yaw and then the rig position from GetCameraPosition.
// GetCameraPosition measures the distance back from the player head, shortens it by camera
// collision and smooths it into currentZ. The Camera itself is a child of the rig, so a wrong
// distance/offset here is exactly what puts the view inside the player model.
public partial class PlayerCamera
{
    // VA 0x18035C060.
    // distance = clamp(runTimer/1320, 0, 1.5) * maxExtraZoomoutDistance + offset3rdPerson.z
    //            + fov term: (90 - fov) / 5 when fov < 90, / 10 when fov > 90, 0 at 90
    // (final boss stage halves the zoom-out until the boss is dead). A sphere cast of
    // cameraRadius over (distance - cameraRadius) replaces the distance with the nearest
    // non-ignored hit, then currentZ lerps to it at deltaTime * 30. The result is the head,
    // plus one unit up, minus forward * currentZ, minus up * currentBob.
    public Vector3 GetCameraPosition()
    {
        Vector3 head = this.GetPlayerHeadPosition();
        float zoomOut = Mathf.Clamp(MyTime.runTimer / 1320f, 0f, 1.5f);
        if (MapController.isFinalBossStage && !GameManager.Instance.IsFinalBossDead()) zoomOut *= 0.5f;
        float fov = this.camera.fieldOfView;
        float distance = zoomOut * this.maxExtraZoomoutDistance + this.offset3rdPerson.z
            + (fov < 90f ? (90f - fov) / 5f : (90f - fov) / 10f);
        Vector3 back = -this.transform.forward * distance;
        Ray ray = new Ray(head, back.normalized);
        float length = back.magnitude - this.cameraRadius, nearest = float.MaxValue;
        foreach (RaycastHit hit in Physics.SphereCastAll(ray, this.cameraRadius, length, GameManager.Instance.whatIsCameraCollision))
        {
            GameObject go = hit.collider.gameObject;
            if (go.CompareTag("CameraFade") || go.CompareTag("CameraIgnore") || go.CompareTag("Ignore") || hit.collider.isTrigger || go.CompareTag("Interactable")) continue;
            if (hit.distance < nearest) distance = nearest = hit.distance;
        }
        this.CheckFadeObjects(ray, length, 6f);
        this.currentZ = Mathf.Lerp(this.currentZ, distance, Time.deltaTime * 30f);
        return head + Vector3.up - this.transform.forward * this.currentZ + Vector3.down * this.currentBob;
    }

    // VA 0x18035C8E0. With useCenter the player root is used as-is; otherwise the head
    // transform plus offset3rdPerson.y * up plus down * 0.5.
    public Vector3 GetPlayerHeadPosition()
    {
        if (this.useCenter)
        {
            return MyPlayer.Instance.transform.position;
        }
        MyPlayer player = GameManager.Instance.GetPlayer();
        return this.offset3rdPerson.y * Vector3.up + (Vector3.down * 0.5f + player.head.position);
    }

    // VA 0x18035D140. The player-focus branch lerps position with deltaTime * 5 but the
    // rotation with deltaTime * 3 (0x18262ECA8 -> 3); the previous override used 5 for both.
    public void PortalCamera()
    {
        if (this.isPortalCameraFocusingPlayer || this.portal == null)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, this.GetCameraPosition(), Time.deltaTime * 5f);
            this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(MyPlayer.Instance.playerInput.cameraRotation), Time.deltaTime * 3f);
            return;
        }
        Vector3 goal = this.portal.position + this.portal.forward * (this.offset3rdPerson.z + 3f) + Vector3.up * this.offset3rdPerson.y;
        this.transform.position = Vector3.Lerp(this.transform.position, goal, Time.deltaTime * 0.9f);
        this.transform.LookAt(this.portal);
    }

    // VA 0x18035B850. Focus is the player position plus the renderer's up * 0.55. The
    // rotation lerp uses plain deltaTime (no multiplier); the position lerp uses
    // deltaTime * 0.5 and moves to focus + up * 4.5. The previous override used * 5 on the
    // rotation, which is five times too fast.
    public void DeathCam()
    {
        Transform player = MyPlayer.Instance.transform;
        Vector3 focus = player.position + MyPlayer.Instance.playerRenderer.transform.up * 0.55f;
        this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.LookRotation(focus - this.transform.position, player.up), Time.deltaTime);
        this.transform.position = Vector3.Lerp(this.transform.position, focus + Vector3.up * 4.5f, Time.deltaTime * 0.5f);
    }
}
