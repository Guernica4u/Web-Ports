using System.Collections;
using System.Collections.Generic;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4665

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using MilkShake;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerCamera : MonoBehaviour
{
    public Vector3 offset3rdPerson; // 0x20
    [global::System.NonSerialized] public float currentBob; // 0x2c
    [global::System.NonSerialized] public float desiredBob; // 0x30
    public Shaker shaker; // 0x38
    [global::System.NonSerialized] public PlayerCamera.ECameraState cameraState; // 0x40
    public CameraOutlines cameraOutlines; // 0x48
    public Camera camera; // 0x50
    [global::System.NonSerialized] public bool inited; // 0x58
    public static PlayerCamera Instance; // static @0x0
    [global::System.NonSerialized] public float defaultZ; // 0x5c
    [global::System.NonSerialized] public Transform portal; // 0x60
    public bool isPortalCameraFocusingPlayer; // 0x68
    [global::System.NonSerialized] public float currentZ; // 0x6c
    [global::System.NonSerialized] public float maxExtraZoomoutDistance; // 0x70
    public bool useCenter; // 0x74
    public Transform testingTarget; // 0x78
    public Camera deathCamera; // 0x80
    public RenderTexture deathRenderTexture; // 0x88
    [global::System.NonSerialized] public float deathOffset; // 0x90
    public static Action<GameObject> A_CameraFadeObjectEnter; // static @0x8
    [global::System.NonSerialized] public float cameraRadius; // 0x94
    public float testDist; // 0x98
    // RVA: 0x35B510 VA: 0x18035B510
    public void Awake()
    {
        this.TryInit(); return;
    }
    // RVA: 0x35D8C0 VA: 0x18035D8C0
    public void TryInit()
    {
        if (this.inited)
        {
            return;
        }
        this.inited = true;
        PlayerCamera playerCamera1 = PlayerCamera.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (playerCamera1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            PlayerCamera.Instance = this;
            this.defaultZ = this.offset3rdPerson.z;
            this.currentZ = this.offset3rdPerson.z;
            Action<float> action11 = PlayerMovement.A_Landed;
            Action<float> action12 = new Action<float>(this.OnPlayerLanded);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<float> action13 = delegate1 as Action<float>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerMovement.A_Landed = action13;
                Action<float> action14 = delegate1 as Action<float>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerMovement.A_Landed = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
            Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
            Delegate delegate2 = Delegate.Combine(action31, action32);
            if (delegate2 != null)
            {
                Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_SettingUpdated = action33;
                Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_SettingUpdated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj18;
                if (saveManager1.config == null)
                {
                    obj18 = saveManager1.config;
                }
                else
                {
                    object obj20;
                    CFVideoSettings cfVideoSettings1 = saveManager1.config.cfVideoSettings;
                    if (cfVideoSettings1 == null)
                    {
                        obj18 = saveManager1.config;
                    }
                    else if (this.camera == null)
                    {
                        obj18 = saveManager1.config;
                        obj20 = this.camera;
                    }
                    else
                    {
                        float real1 = cfVideoSettings1.fov;
                        int num1 = (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                        this.camera.fieldOfView = (float)((real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue));
                        if (this.deathCamera == null)
                        {
                            obj20 = this.deathCamera;
                        }
                        else
                        {
                            this.deathCamera.fieldOfView = (float)(num1);
                            this.UpdateZoom();
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x35CC70 VA: 0x18035CC70
    public void OnDestroy()
    {
        PlayerCamera playerCamera1 = PlayerCamera.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (playerCamera1 != this)
        {
            return;
        }
        Action<float> action11 = PlayerMovement.A_Landed;
        Action<float> action12 = new Action<float>(this.OnPlayerLanded);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<float> action13 = delegate1 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Landed = action13;
            Action<float> action14 = delegate1 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Landed = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate2 = Delegate.Remove(action31, action32);
        if (delegate2 != null)
        {
            Action<string, object, object> action33 = delegate2 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate2 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x35B460 VA: 0x18035B460
    public void Start()
    {
        Camera camera1 = this.camera;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        StageData stageData1 = MapController.__field_currentStage;
        if (stageData1 != null)
        {
            if (camera1 != null)
            {
                camera1.farClipPlane = stageData1.farClipPlane; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35B460 VA: 0x18035B460
    public void AdjustCameraFar()
    {
        Camera camera1 = this.camera;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        StageData stageData1 = MapController.__field_currentStage;
        if (stageData1 != null)
        {
            if (camera1 != null)
            {
                camera1.farClipPlane = stageData1.farClipPlane; return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35C8D0 VA: 0x18035C8D0
    public PlayerCamera.ECameraState GetCameraState()
    {
        return this.cameraState;
    }
    // RVA: 0x35DED0 VA: 0x18035DED0
    public void Update()
    {
        float real1 = this.desiredBob;
        float real2 = Time.deltaTime;
        float real3 = (0f > real2 * 7.0f) == true ? 0f : ((real2 * 7.0f) > (1.0f)) == false ? real2 * 7.0f : 1.0f;
        float real4 = (0f - real1) * real3 + real1;
        this.desiredBob = real4;
        float real5 = this.currentBob;
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 12.0f) == true ? 0f : ((real6 * 12.0f) > (1.0f)) == false ? real6 * 12.0f : 1.0f;
        this.currentBob = (real4 - real5) * real7 + real5;
        if (this.cameraState != PlayerCamera.ECameraState.Player3rd)
        {
            if (this.cameraState == PlayerCamera.ECameraState.Death)
            {
                this.DeathCam();
            }
            else if (this.cameraState != PlayerCamera.ECameraState.Portal)
            {
            }
            else
            {
                this.PortalCamera();
            }
        }
    }
    // RVA: 0x35DCB0 VA: 0x18035DCB0
    public void UpdateBob()
    {
        float real1 = this.desiredBob;
        float real2 = Time.deltaTime;
        float real3 = (0f > real2 * 7.0f) == true ? 0f : ((real2 * 7.0f) > (1.0f)) == false ? real2 * 7.0f : 1.0f;
        float real4 = (0f - real1) * real3 + real1;
        this.desiredBob = real4;
        float real5 = this.currentBob;
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 12.0f) == true ? 0f : ((real6 * 12.0f) > (1.0f)) == false ? real6 * 12.0f : 1.0f;
        this.currentBob = (real4 - real5) * real7 + real5;
    }
    // RVA: 0x35D620 VA: 0x18035D620
    public void SetCameraState(PlayerCamera.ECameraState state)
    {
        this.cameraState = state;
    }
    // RVA: 0x35B530 VA: 0x18035B530
    public void CameraInput(Vector3 playerRotation)
    {
        if (this.cameraState != PlayerCamera.ECameraState.Player3rd)
        {
            return;
        }
        float real1 = playerRotation.z * 0.017453292f;
        float real2 = playerRotation.x * 0.017453292f;
        float real3 = playerRotation.y * 0.017453292f;
        Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = real2, y = real3, z = real1 });
        float real6 = quaternion1.x;
        float real7 = quaternion1.y;
        float real8 = quaternion1.z;
        float real9 = quaternion1.w;
        float real10 = quaternion1.x;
        float real11 = quaternion1.y;
        float real12 = quaternion1.z;
        float real13 = quaternion1.w;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            transform1.rotation = new Quaternion { x = real6, y = real7, z = real8, w = real9 };
            Vector3 vector31 = this.GetCameraPosition();
            float real14 = vector31.z;
            float real15 = vector31.x;
            float real16 = vector31.y;
            float real17 = vector31.x;
            float real18 = vector31.y;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                transform2.position = new Vector3 { x = real15, y = real16, z = real14 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35D6A0 VA: 0x18035D6A0
    public void StartPortalCamera(Transform portal)
    {
        this.isPortalCameraFocusingPlayer = false;
        this.portal = portal;
        Transform transform1 = this.transform;
        if (portal != null)
        {
            Transform transform2 = portal.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.position;
                float real1 = vector31.x;
                float real2 = vector31.y;
                float real3 = vector31.z;
                vector31 = portal.forward;
                if (transform1 == null)
                {
                    float real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    float real7 = vector31.x * 0.25f + real1;
                    float real8 = vector31.y * 0.25f + real2;
                    float real9 = vector31.z * 0.25f + real3;
                }
                else
                {
                    float real10 = vector31.x * 0.25f + real1;
                    float real11 = vector31.y * 0.25f + real2;
                    float real12 = vector31.z * 0.25f + real3;
                    transform1.position = new Vector3 { x = real10, y = real11, z = real12 };
                    Transform transform3 = this.transform;
                    if (transform3 != null)
                    {
                        transform3.LookAt(portal);
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 != null)
                        {
                            PlayerInput playerInput1 = myPlayer1.playerInput;
                            Vector3 vector32 = portal.forward;
                            real10 = (-(vector32.x));
                            real12 = (-(vector32.z));
                            real11 = (-(vector32.y));
                            float real13 = vector32.x;
                            float real14 = vector32.y;
                            float real15 = vector32.z;
                            vector32 = VectorExtensions.XZVector(new Vector3 { x = real10, y = real11, z = real12 });
                            if (playerInput1 == null)
                            {
                                float real16 = vector32.z;
                                float real17 = vector32.y;
                                float real18 = vector32.x;
                            }
                            else
                            {
                                real12 = vector32.z;
                                float real19 = vector32.z;
                                float real20 = vector32.y;
                                float real21 = vector32.x;
                                float real22 = vector32.x;
                                float real23 = vector32.y;
                                playerInput1.SetSpawnDirection(new Vector3 { x = real21, y = real20, z = real19 }, 0f);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35D8B0 VA: 0x18035D8B0
    public void StopPortalCamera()
    {
        this.cameraState = PlayerCamera.ECameraState.Player3rd;
    }
    // RVA: 0x35D140 VA: 0x18035D140
    public void PortalCamera()
    {
        if (this.isPortalCameraFocusingPlayer || this.portal == null)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, this.GetCameraPosition(), Time.deltaTime * 5f);
            this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(MyPlayer.Instance.playerInput.cameraRotation), Time.deltaTime * 5f);
            return;
        }
        Vector3 goal = this.portal.position + this.portal.forward * (this.offset3rdPerson.z + 3f) + Vector3.up * this.offset3rdPerson.y;
        this.transform.position = Vector3.Lerp(this.transform.position, goal, Time.deltaTime * 0.9f);
        this.transform.LookAt(this.portal);
    }
    // RVA: 0x35CAF0 VA: 0x18035CAF0
    public Vector3 GetPortalOffsetPosition(Vector3 portalForward)
    {
        Vector3 __ret = default;
        float real1 = this.offset3rdPerson.z + 3.0f;
        Vector3 vector31 = Vector3.up;
        float real2 = this.offset3rdPerson.y * vector31.x + (this.offset3rdPerson.z + 3.0f) * portalForward.x;
        float real3 = Vector3.up.x;
        __ret.x = real2;
        float real4 = this.offset3rdPerson.y * Vector3.up.z + real1 * portalForward.z;
        __ret.z = real4;
        float real5 = this.offset3rdPerson.y * Vector3.up.y + real1 * portalForward.y;
        float real6 = Vector3.up.y;
        __ret.y = real5;
        return __ret;
    }
    // RVA: 0x35D060 VA: 0x18035D060
    public void PlayerCam(Vector3 playerRotation)
    {
        float real1 = playerRotation.z * 0.017453292f;
        float real2 = playerRotation.x * 0.017453292f;
        float real3 = playerRotation.y * 0.017453292f;
        Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = real2, y = real3, z = real1 });
        float real6 = quaternion1.x;
        float real7 = quaternion1.y;
        float real8 = quaternion1.z;
        float real9 = quaternion1.w;
        float real10 = quaternion1.x;
        float real11 = quaternion1.y;
        float real12 = quaternion1.z;
        float real13 = quaternion1.w;
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            transform1.rotation = new Quaternion { x = real6, y = real7, z = real8, w = real9 };
            Vector3 vector31 = this.GetCameraPosition();
            float real14 = vector31.z;
            float real15 = vector31.x;
            float real16 = vector31.y;
            float real17 = vector31.x;
            float real18 = vector31.y;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                transform2.position = new Vector3 { x = real15, y = real16, z = real14 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35CC00 VA: 0x18035CC00
    public void MovePositionOnly()
    {
        Vector3 vector31 = this.GetCameraPosition();
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.x;
        float real5 = vector31.y;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.position = new Vector3 { x = real2, y = real3, z = real1 };
    }
    // RVA: 0x35B850 VA: 0x18035B850
    public void DeathCam()
    {
        Transform player = MyPlayer.Instance.transform;
        Vector3 focus = player.position + MyPlayer.Instance.playerRenderer.transform.up * 0.55f;
        this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.LookRotation(focus - this.transform.position, player.up), Time.deltaTime * 5f);
        this.transform.position = Vector3.Lerp(this.transform.position, focus + Vector3.up * 4.5f, Time.deltaTime * 0.5f);
    }
    // RVA: 0x35C8E0 VA: 0x18035C8E0
    public Vector3 GetPlayerHeadPosition()
    {
        Vector3 __ret = default;
        if (this.useCenter)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real1 = vector31.x;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.y;
                    __ret.x = real2;
                    __ret.y = real4;
                    float real5 = vector31.z;
                    __ret.z = real5;
                    return __ret;
                }
            }
        }
        else if (GameManager.Instance == null)
        {
            var obj6 = GameManager.Instance;
        }
        else
        {
            MyPlayer myPlayer2 = GameManager.Instance.GetPlayer();
            if (myPlayer2 != null)
            {
                if (myPlayer2.head == null)
                {
                    var obj8 = myPlayer2.head;
                }
                else
                {
                    Vector3 vector32 = myPlayer2.head.position;
                    Vector3 vector33 = Vector3.up;
                    float real6 = this.offset3rdPerson.y * vector33.x + ((Vector3.down * 0.5f).x + vector32.x);
                    float real7 = Vector3.up.x;
                    __ret.x = real6;
                    float real8 = vector32.z;
                    float real9 = this.offset3rdPerson.y * Vector3.up.z + (Vector3.down.z * 0.5f + vector32.z);
                    __ret.z = real9;
                    float real10 = this.offset3rdPerson.y * Vector3.up.y + (Vector3.down.y * 0.5f + vector32.y);
                    float real11 = Vector3.up.y;
                    __ret.y = real10;
                    return __ret;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35C060 VA: 0x18035C060
    public Vector3 GetCameraPosition()
    {
        Vector3 head = this.GetPlayerHeadPosition();
        float zoomOut = Mathf.Clamp(MyTime.runTimer / 1320f, 0f, 1.5f);   // the camera backs off as the run goes on
        if (MapController.isFinalBossStage && !GameManager.Instance.IsFinalBossDead()) zoomOut *= 0.5f;
        float fov = this.camera.fieldOfView;
        float distance = zoomOut * this.maxExtraZoomoutDistance + this.offset3rdPerson.z + (fov < 90f ? (90f - fov) / 5f : (90f - fov) / 10f);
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
    // RVA: 0x35B610 VA: 0x18035B610
    public void CheckFadeObjects(Ray ray, float distance, float radius)
    {
        ray.origin += ray.direction * (radius + 0.25f);
        foreach (RaycastHit hit in Physics.SphereCastAll(ray, radius, distance + radius, GameManager.Instance.whatIsCameraCollision))
            if (hit.collider.gameObject.CompareTag("CameraFade")) PlayerCamera.A_CameraFadeObjectEnter?.Invoke(hit.collider.gameObject);
    }
    // RVA: 0x35BC30 VA: 0x18035BC30
    public void DeathCamera()
    {
        object obj2;
        int num1 = Screen.width;
        int num2 = Screen.height;
        RenderTexture renderTexture1 = new RenderTexture(num1, num2, 24);
        this.deathRenderTexture = renderTexture1;
        if (this.deathRenderTexture == null)
        {
            obj2 = this.deathRenderTexture;
        }
        else
        {
            this.deathRenderTexture.useMipMap = false;
            if (this.deathRenderTexture == null)
            {
                obj2 = this.deathRenderTexture;
            }
            else
            {
                this.deathRenderTexture.autoGenerateMips = false;
                if (this.deathRenderTexture == null)
                {
                    obj2 = this.deathRenderTexture;
                }
                else
                {
                    this.deathRenderTexture.format = RenderTextureFormat.ARGB32;
                    if (this.deathCamera == null)
                    {
                        obj2 = this.deathCamera;
                    }
                    else
                    {
                        this.deathCamera.targetTexture = this.deathRenderTexture;
                        if (this.deathCamera == null)
                        {
                            obj2 = this.deathCamera;
                        }
                        else
                        {
                            GameObject gameObject1 = this.deathCamera.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(true);
                                this.cameraState = PlayerCamera.ECameraState.Death;
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35CBC0 VA: 0x18035CBC0
    public void HideDeathCamera()
    {
        if (this.deathCamera == null)
        {
            Camera camera1 = this.deathCamera;
        }
        else
        {
            GameObject gameObject1 = this.deathCamera.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35CF10 VA: 0x18035CF10
    public void OnPlayerLanded(float fallSpeed)
    {
        if ((6.0f > fallSpeed) != true)
        {
            this.desiredBob = 2.0f;
        }
    }
    // RVA: 0x35B520 VA: 0x18035B520
    public void BobOnce(float strength = 0.5f)
    {
        this.desiredBob = strength;
    }
    // RVA: 0x35BFE0 VA: 0x18035BFE0
    public Vector3 GetBobOffset()
    {
        Vector3 __ret = default;
        Vector3 vector31 = Vector3.down;
        float real1 = this.currentBob * Vector3.down.y;
        float real2 = Vector3.down.y;
        __ret.y = real1;
        float real3 = Vector3.down.x;
        __ret.x = (this.currentBob * vector31).x;
        float real4 = this.currentBob * Vector3.down.z;
        __ret.z = real4;
        return __ret;
    }
    // RVA: 0x35BE40 VA: 0x18035BE40
    public float Get3rdPersonOffset()
    {
        float real3;
        object obj5;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.runTimer / 1320.0f;
        float real2 = (0f > real1) == true ? 0f : ((real1) > (1.5f)) == false ? real1 : 1.5f;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (!MapController.isFinalBossStage)
        {
            real3 = real2;
            if (this.camera == null)
            {
                obj5 = this.camera;
            }
            else
            {
                float real4 = real2 * this.maxExtraZoomoutDistance;
                float real5 = this.camera.fieldOfView;
                float real6 = (90.0f > real5) == true ? -(real5 - 90.0f) / 5.0f : ((real5) > (90.0f)) == false ? 0f : -(real5 - 90.0f) / 10.0f;
                return real4 + this.offset3rdPerson.z + real6;
            }
        }
        else if (GameManager.Instance == null)
        {
            obj5 = GameManager.Instance;
        }
        else if (GameManager.Instance.IsFinalBossDead())
        {
            real3 = real2;
            if (this.camera == null)
            {
                obj5 = this.camera;
            }
            else
            {
                float real7 = real2 * this.maxExtraZoomoutDistance;
                float real8 = this.camera.fieldOfView;
                float real9 = (90.0f > real8) == true ? -(real8 - 90.0f) / 5.0f : ((real8) > (90.0f)) == false ? 0f : -(real8 - 90.0f) / 10.0f;
                return real7 + this.offset3rdPerson.z + real9;
            }
        }
        else
        {
            real3 = real2 * 0.5f;
            if (this.camera == null)
            {
                obj5 = this.camera;
            }
            else
            {
                float real10 = real3 * this.maxExtraZoomoutDistance;
                float real11 = this.camera.fieldOfView;
                float real12 = (90.0f > real11) == true ? -(real11 - 90.0f) / 5.0f : ((real11) > (90.0f)) == false ? 0f : -(real11 - 90.0f) / 10.0f;
                return real10 + this.offset3rdPerson.z + real12;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35BD50 VA: 0x18035BD50
    public Vector3 Get3rdPersonOffset(float zValue)
    {
        Vector3 __ret = default;
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.forward;
        float real1 = vector31.x;
        float real2 = ((-(vector31.x))) * zValue + Vector3.up.x;
        __ret.x = real2;
        float real3 = vector31.y;
        float real4 = ((-(vector31.y))) * zValue + Vector3.up.y;
        __ret.y = real4;
        float real5 = vector31.z;
        float real6 = ((-(vector31.z))) * zValue + Vector3.up.z;
        __ret.z = real6;
        return __ret;
    }
    // RVA: 0x35CF30 VA: 0x18035CF30
    public void OnSettingUpdated(string name, object oldValue, object newValue)
    {
        unsafe
        {
            if (name != "fov")
            {
                if (name != "camera_distance")
                {
                    return;
                }
                if (newValue != null)
                {
                    if (!(newValue is float))
                    {
                        throw new InvalidCastException();
                    }
                    float obj7 = (float)newValue;
                    this.UpdateZoom();
                    return;
                }
            }
            else if (newValue == null)
            {
            }
            else
            {
                Camera camera1;
                if (!(newValue is float))
                {
                    throw new InvalidCastException();
                }
                float obj8 = (float)newValue;
                if (this.camera == null)
                {
                    camera1 = this.camera;
                }
                else
                {
                    var obj10 = obj8;
                    int num1 = (obj10 >= -2147483648f && obj10 < 2147483648f ? unchecked((int)obj10) : int.MinValue);
                    this.camera.fieldOfView = (float)((obj10 >= -2147483648f && obj10 < 2147483648f ? unchecked((int)obj10) : int.MinValue));
                    if (this.deathCamera == null)
                    {
                        camera1 = this.deathCamera;
                    }
                    else
                    {
                        this.deathCamera.fieldOfView = (float)(num1);
                        if (name != "camera_distance")
                        {
                            return;
                        }
                        if (newValue != null)
                        {
                            if (!(newValue is float))
                            {
                                throw new InvalidCastException();
                            }
                            float obj11 = (float)newValue;
                            this.UpdateZoom();
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x35D630 VA: 0x18035D630
    public void SetFov(int fov)
    {
        Camera camera1;
        if (this.camera == null)
        {
            camera1 = this.camera;
        }
        else
        {
            this.camera.fieldOfView = (float)(fov);
            if (this.deathCamera == null)
            {
                camera1 = this.deathCamera;
            }
            else
            {
                this.deathCamera.fieldOfView = (float)(fov); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35D690 VA: 0x18035D690
    public void SetZoom(float ratio)
    {
        this.UpdateZoom(); return;
    }
    // RVA: 0x35DD70 VA: 0x18035DD70
    public void UpdateZoom()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        SaveManager saveManager2 = SaveManager.__field_Instance;
        if (saveManager2 != null)
        {
            object obj5;
            if (saveManager2.config == null)
            {
                obj5 = saveManager2.config;
            }
            else
            {
                CFVideoSettings cfVideoSettings1 = saveManager2.config.cfVideoSettings;
                if (cfVideoSettings1 == null)
                {
                    obj5 = saveManager2.config;
                }
                else
                {
                    float real1 = cfVideoSettings1.camera_distance + this.defaultZ;
                    float real2 = cfVideoSettings1.camera_distance + this.defaultZ;
                    this.currentZ = real2;
                    this.offset3rdPerson.z = real2;
                    var obj7 = saveManager2.config;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35DFC0 VA: 0x18035DFC0
    public PlayerCamera() : base()
    {
        this.offset3rdPerson.x = 0.0f;
        this.offset3rdPerson.y = 0.5f;
        this.offset3rdPerson.z = 9.5f;
        this.maxExtraZoomoutDistance = 15.0f;
        this.deathOffset = 4.0f;
        this.cameraRadius = 1.0f;
        {} return;
    }

    public enum ECameraState
    {
        Portal = 0,
        Player3rd = 1,
        Player1st = 2,
        Death = 3,
    }
}
