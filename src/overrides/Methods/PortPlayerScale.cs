using System;
using UnityEngine;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;

// Hand-ported for the browser port, checked against the native x64 body
// (tools/disasm.py PlayerInput "ManualRotation", VA 0x180339D50).
//
// ManualRotation is the only member of the live third-person camera path that can stop
// PlayerCamera.CameraInput outright. PlayerInput.Update runs
//     MovementInput(); ManualRotation(); PlayerCamera.Instance.CameraInput(cameraRotation);
// (native 0x18033AF0A -> 0x18033AF3B -> 0x18033AF70), and the recovered ManualRotation body
// dereferences MyInputManager.GetPlayer() to read the two gamepad look axes.
// In this port Rewired has no runtime backend: WebPort/WebInput.cs replaces the input
// paths and src/overrides/Methods/Boot.cs pins MyInputManager.GetPlayer() to null. The
// dereference therefore throws NullReferenceException on every frame the cursor is
// locked (WindowManager.RefreshCursor locks it while no window is open), so
// CameraInput never runs again: mouse look dies and the rig keeps whatever position
// the portal cutscene left it at (the rig is moved to the head by the focusing lerp).
//
// The guard follows the established shim pattern (MyGlyphDisplay.SetAction in
// PortPlayerInit.cs): keep the native order of operations, only skip the Rewired read
// when there is no Rewired player, and keep the Unity Input mouse axes authoritative.
// There is no gamepad term in the browser build anyway - WebInput maps keyboard/mouse.
//
// NOTE: an earlier unguarded copy of this member lives in Player.cs. portfix keys
// hand-ports by namespace+class+signature and keeps the last file's version;
// PortPlayerScale.cs is enumerated after Player.cs, so this guarded body wins. It is
// kept here instead of editing another agent's file.
public partial class PlayerInput
{
    public void ManualRotation()
    {
        var controls = SaveManager.__field_Instance.config.cfControlSettings;
        float sensitivity = controls.sensitivity;
        float yaw = Input.GetAxis(this.stringMouseX) * sensitivity;
        float pitch = -Input.GetAxis(this.stringMouseY) * sensitivity;
        Rewired.Player pad = MyInputManager.GetPlayer();
        if (pad != null)
        {
            float padScale = controls.controller_sensitivity * Time.deltaTime * 50f;
            yaw += pad.GetAxis(MyInputManager.LookHorizontal) * padScale;
            pitch += pad.GetAxis(MyInputManager.LookVertical) * padScale;
        }
        if (controls.rotate_camera_with_arrow_keys == 1)
        {
            yaw += Input.GetKey(KeyCode.LeftArrow) ? -3f : Input.GetKey(KeyCode.RightArrow) ? 3f : 0f;
            pitch += Input.GetKey(KeyCode.UpArrow) ? 3f : Input.GetKey(KeyCode.DownArrow) ? -3f : 0f;
        }
        if (controls.inverted_horizontal_axis == 1) yaw = -yaw;
        if (controls.inverted_vertical_axis == 1) pitch = -pitch;
        if (ChallengesTracker.HasChallengeModifier("inverted_controls")) { yaw = -yaw; pitch = -pitch; }
        this.desiredCameraRotation = new Vector3(Mathf.Clamp(this.desiredCameraRotation.x + pitch, -40f, 75f), this.desiredCameraRotation.y + yaw, 0f);
        float smoothing = this.GetCameraSmoothing();
        if (smoothing <= 0f) { this.cameraRotation = this.desiredCameraRotation; return; }
        float speed = this.cameraSmoothingMin + (this.cameraSmoothingMax - this.cameraSmoothingMin) * (1f - smoothing);
        this.cameraRotation = Vector3.Lerp(this.cameraRotation, this.desiredCameraRotation, Time.deltaTime * speed * 20f);
    }
}
