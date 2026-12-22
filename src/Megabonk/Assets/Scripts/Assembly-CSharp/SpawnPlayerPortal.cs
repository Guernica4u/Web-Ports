using System.Linq;
using Assets.Scripts.MapGeneration.ProceduralTiles;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4682

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SpawnPlayerPortal : MonoBehaviour
{
    public AudioSource audioOpen; // 0x20
    public AudioSource audioLoop; // 0x28
    public AudioSource audioClose; // 0x30
    public AudioSource audioPassing; // 0x38
    public GameObject blockObjectSpawns; // 0x40
    public Transform portalRender; // 0x48
    [global::System.NonSerialized] public Vector3 portalScale; // 0x50
    public ParticleSystem passingFx; // 0x60
    public static Action A_PortalOpen; // static @0x0
    public static Action A_PortalClosed; // static @0x8
    [global::System.NonSerialized] public bool movePlayer; // 0x68
    [global::System.NonSerialized] public float moveTime; // 0x6c
    [global::System.NonSerialized] public float moveTimer; // 0x70
    [global::System.NonSerialized] public Vector3 playerStartPosition; // 0x74
    [global::System.NonSerialized] public Vector3 desiredPosition; // 0x80
    [global::System.NonSerialized] public float openTime; // 0x8c
    [global::System.NonSerialized] public float scaleTimer; // 0x90
    [global::System.NonSerialized] public bool open; // 0x94
    // RVA: 0x361220 VA: 0x180361220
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
    // RVA: 0x360F90 VA: 0x180360F90
    public bool CanSkipPortalAnimation()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        return MapController.index == 0;
    }
    // RVA: 0x361010 VA: 0x180361010
    public IEnumerator DoPortal()
    {
        SpawnPlayerPortal._DoPortal_d__12 obj3 = (global::SpawnPlayerPortal._DoPortal_d__12)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::SpawnPlayerPortal._DoPortal_d__12));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x361200 VA: 0x180361200
    public void PassShake()
    {
        ControllerShaker.Shake(0, 0.4f, 0.25f); return;
    }
    // RVA: 0x361080 VA: 0x180361080
    public void MovePlayer()
    {
        if (!this.movePlayer)
        {
            return;
        }
        float real1 = this.moveTimer;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = MyTime.deltaTime / this.moveTime + real1;
        float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
        this.moveTimer = real3;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            float real4 = this.playerStartPosition.x;
            float real5 = this.playerStartPosition.y;
            float real6 = (0f > this.moveTimer) == true ? 0f : ((this.moveTimer) > (1.0f)) == false ? this.moveTimer : 1.0f;
            float real7 = (this.desiredPosition.x - this.playerStartPosition.x) * real6 + real4;
            float real8 = (this.desiredPosition.y - this.playerStartPosition.y) * real6 + this.playerStartPosition.y;
            float real9 = (this.desiredPosition.z - this.playerStartPosition.z) * real6 + this.playerStartPosition.z;
            if (transform1 != null)
            {
                transform1.position = new Vector3 { x = real7, y = real8, z = real9 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x361850 VA: 0x180361850
    public void Update()
    {
        float real22;
        this.MovePlayer();
        if (this.open)
        {
            goto L_180361a1d;
        }
        L_1803618f1:
        if (((this.scaleTimer) > (0f)) != false)
        {
            goto L_180361a1f;
        }
        float real1 = this.scaleTimer;
        L_180361a1c:
        AudioSource audioSource1 = this.audioLoop;
        float real2 = Easing.InOutCirc(this.scaleTimer);
        float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
        if (audioSource1 != null)
        {
            audioSource1.volume = real3 * 0.5f + 0f; return;
        }
        throw new NullReferenceException();
        L_180361a1f:
        float real4 = this.scaleTimer;
        float real5 = Time.deltaTime;
        float real6 = real4 - real5 / this.openTime;
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        this.scaleTimer = real7;
        float real8 = Vector3.zero.x;
        Transform transform1 = this.portalRender;
        float real9 = this.portalScale.z;
        Vector3 vector31 = Vector3.zero;
        float real10 = Vector3.zero.z;
        float real11 = this.portalScale.x;
        float real12 = this.portalScale.y;
        float real13 = Vector3.zero.x;
        float real14 = Vector3.zero.y;
        float real15 = Easing.InOutCirc(this.scaleTimer);
        float real16 = (0f > real15) == true ? 0f : ((real15) > (1.0f)) == false ? real15 : 1.0f;
        if (transform1 != null)
        {
            real8 = (real11 - vector31.x) * real16 + vector31.x;
            transform1.localScale = new Vector3 { x = (real11 - vector31.x) * real16 + vector31.x, y = (real12 - real14) * real16 + real14, z = (real9 - real10) * real16 + real10 };
            goto L_180361a1c;
        }
        L_180361a20:
        throw new NullReferenceException();
        L_180361a1d:
        if (((1.0f) > (this.scaleTimer)) == false)
        {
            if (this.open)
            {
                goto L_180361a1c;
            }
            goto L_1803618f1;
        }
        float real19 = this.scaleTimer;
        float real20 = Time.deltaTime;
        float real21 = real20 / this.openTime + real19;
        if ((0f > real21) == true)
        {
            real22 = 0f;
        }
        else if (((real21) > (1.0f)) == false)
        {
            real22 = real21;
        }
        else
        {
            this.scaleTimer = 1.0f;
            goto L_180361a1c;
        }
        this.scaleTimer = real22;
        goto L_180361a1c;
    }
    // RVA: 0x34C2C0 VA: 0x18034C2C0
    public void ClosePortal()
    {
        if (this.audioClose == null)
        {
            throw new NullReferenceException();
        }
        this.audioClose.Play(); return;
    }
    // RVA: 0x361AA0 VA: 0x180361AA0
    public SpawnPlayerPortal() : base()
    {
        this.moveTime = 1.0f;
        this.openTime = 0.5f;
        {} return;
    }

    // iterator state machine for DoPortal (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoPortal_d__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public SpawnPlayerPortal __4__this; // 0x20
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoPortal_d__12(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x362AD0 VA: 0x180362AD0 Slot: 6
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.DoPortalImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
        // RVA: 0x3633D0 VA: 0x1803633D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
