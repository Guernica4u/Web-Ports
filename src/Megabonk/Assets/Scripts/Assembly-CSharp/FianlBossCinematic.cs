using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4723

using MilkShake;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class FianlBossCinematic : MonoBehaviour
{
    public bool skipIntro; // 0x20
    public MapGenerationFinalBoss mapGeneration; // 0x28
    public Transform cameraCircling; // 0x30
    public Camera cameraCirclingCamera; // 0x38
    public FinalFightController finalFightController; // 0x40
    public GameObject meteor; // 0x48
    public ShakePreset impactShake; // 0x50
    public Shaker shaker; // 0x58
    [global::System.NonSerialized] public float cameraRotationSpeed; // 0x60
    [global::System.NonSerialized] public float fovSpeed; // 0x64
    [global::System.NonSerialized] public float desiredFov; // 0x68
    [global::System.NonSerialized] public Transform target; // 0x70
    public GameObject finalPortal; // 0x78
    // RVA: 0x491D60 VA: 0x180491D60
    public void Start()
    {
        FianlBossCinematic._AnimateCinematic_d__14 obj5 = (global::FianlBossCinematic._AnimateCinematic_d__14)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::FianlBossCinematic._AnimateCinematic_d__14));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj5)));
        Action<bool> action11 = FinalFightController.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            FinalFightController.A_BossDefeated = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FinalFightController.A_BossDefeated = null;
        }
    }
    // RVA: 0x491BB0 VA: 0x180491BB0
    public void OnDestroy()
    {
        Action<bool> action11 = FinalFightController.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            FinalFightController.A_BossDefeated = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FinalFightController.A_BossDefeated = null;
        }
    }
    // RVA: 0x491B10 VA: 0x180491B10
    public IEnumerator AnimateCinematic()
    {
        FianlBossCinematic._AnimateCinematic_d__14 obj3 = (global::FianlBossCinematic._AnimateCinematic_d__14)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::FianlBossCinematic._AnimateCinematic_d__14));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x491B80 VA: 0x180491B80
    public void Impact()
    {
        if (this.shaker == null)
        {
            throw new NullReferenceException();
        }
        this.shaker.Shake(this.impactShake, 0); return;
    }
    // RVA: 0x491CE0 VA: 0x180491CE0
    public void OnStageBossDied(bool idk)
    {
        this.Invoke("SpawnPortal", 10.0f); return;
    }
    // RVA: 0x491D30 VA: 0x180491D30
    public void SpawnPortal()
    {
        if (this.finalPortal == null)
        {
            throw new NullReferenceException();
        }
        this.finalPortal.SetActive(true); return;
    }
    // RVA: 0x491EE0 VA: 0x180491EE0
    public void Update()
    {
        object obj13;
        if (this.cameraCircling == null)
        {
            obj13 = this.cameraCircling;
        }
        else
        {
            Transform transform1 = this.cameraCircling.transform;
            if (this.cameraCircling == null)
            {
                obj13 = this.cameraCircling;
            }
            else
            {
                Transform transform2 = this.cameraCircling.transform;
                if (transform2 != null)
                {
                    Vector3 vector31 = transform2.localPosition;
                    float real1 = vector31.z;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = Time.deltaTime;
                    float real5 = (0f > real4 * 0.25f) == true ? 0f : ((real4 * 0.25f) > (1.0f)) == false ? real4 * 0.25f : 1.0f;
                    float real6 = (0f - real2) * real5 + real2;
                    float real7 = (0f - real3) * real5 + real3;
                    float real8 = (-180.0f - real1) * real5 + real1;
                    if (transform1 != null)
                    {
                        float real9 = real6;
                        float real10 = real7;
                        float real11 = real8;
                        transform1.localPosition = new Vector3 { x = real6, y = real7, z = real8 };
                        Transform transform3 = this.target;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (!(transform3 != null))
                        {
                            return;
                        }
                        if (this.target == null)
                        {
                            obj13 = this.target;
                        }
                        else
                        {
                            GameObject gameObject1 = this.target.gameObject;
                            if (gameObject1 != null)
                            {
                                if (!(gameObject1.activeInHierarchy))
                                {
                                    return;
                                }
                                Camera camera1 = this.cameraCirclingCamera;
                                if (camera1 != null)
                                {
                                    float real12 = camera1.fieldOfView;
                                    float real13 = this.desiredFov;
                                    float real14 = Time.deltaTime;
                                    float real15 = (0f > real14 * 3.0f) == true ? 0f : ((real14 * 3.0f) > (1.0f)) == false ? real14 * 3.0f : 1.0f;
                                    camera1.fieldOfView = (real13 - real12) * real15 + real12;
                                    if (this.cameraCircling == null)
                                    {
                                        obj13 = this.cameraCircling;
                                    }
                                    else
                                    {
                                        Transform transform4 = this.cameraCircling.transform;
                                        if (this.cameraCircling == null)
                                        {
                                            obj13 = this.cameraCircling;
                                        }
                                        else
                                        {
                                            Transform transform5 = this.cameraCircling.transform;
                                            if (transform5 != null)
                                            {
                                                Quaternion quaternion1 = transform5.rotation;
                                                if (this.target == null)
                                                {
                                                    float real16 = quaternion1.w;
                                                    float real17 = quaternion1.z;
                                                    float real18 = quaternion1.y;
                                                    float real19 = quaternion1.x;
                                                    Transform transform6 = this.target;
                                                }
                                                else
                                                {
                                                    float real20 = quaternion1.w;
                                                    float real21 = quaternion1.z;
                                                    float real22 = quaternion1.y;
                                                    float real23 = quaternion1.x;
                                                    float real24 = quaternion1.x;
                                                    float real25 = quaternion1.y;
                                                    float real26 = quaternion1.z;
                                                    float real27 = quaternion1.w;
                                                    vector31 = this.target.position;
                                                    if (this.cameraCircling == null)
                                                    {
                                                        float real28 = vector31.z;
                                                        float real29 = vector31.y;
                                                        float real30 = vector31.x;
                                                        obj13 = this.cameraCircling;
                                                    }
                                                    else
                                                    {
                                                        float real31 = vector31.z;
                                                        float real32 = vector31.y;
                                                        float real33 = vector31.x;
                                                        Transform transform7 = this.cameraCircling.transform;
                                                        if (transform7 != null)
                                                        {
                                                            Vector3 vector32 = transform7.position;
                                                            real9 = real33 - vector32.x;
                                                            real10 = real32 - vector32.y;
                                                            real11 = real31 - vector32.z;
                                                            float real34 = real33 - vector32.x;
                                                            float real35 = real32 - vector32.y;
                                                            float real36 = real31 - vector32.z;
                                                            float real37 = vector32.x;
                                                            float real38 = vector32.y;
                                                            float real39 = vector32.z;
                                                            Quaternion quaternion2 = Quaternion.LookRotation(new Vector3 { x = real9, y = real10, z = real11 });
                                                            float real40 = quaternion2.x;
                                                            float real41 = quaternion2.y;
                                                            float real42 = quaternion2.z;
                                                            float real43 = quaternion2.w;
                                                            float real44 = quaternion2.x;
                                                            float real45 = quaternion2.y;
                                                            float real46 = quaternion2.z;
                                                            float real47 = quaternion2.w;
                                                            float real48 = Time.deltaTime;
                                                            Quaternion quaternion3 = Quaternion.Lerp(new Quaternion { x = real24, y = real25, z = real26, w = real27 }, new Quaternion { x = real40, y = real41, z = real42, w = real43 }, real48 * 3.0f);
                                                            if (transform4 == null)
                                                            {
                                                                float real49 = quaternion3.y;
                                                                float real50 = quaternion3.x;
                                                                float real51 = quaternion3.w;
                                                                float real52 = quaternion3.z;
                                                            }
                                                            else
                                                            {
                                                                float real53 = quaternion3.y;
                                                                float real54 = quaternion3.x;
                                                                float real55 = quaternion3.w;
                                                                float real56 = quaternion3.z;
                                                                float real57 = quaternion3.x;
                                                                float real58 = quaternion3.y;
                                                                float real59 = quaternion3.z;
                                                                float real60 = quaternion3.w;
                                                                transform4.rotation = new Quaternion { x = real54, y = real53, z = real56, w = real55 };
                                                                return;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x492250 VA: 0x180492250
    public FianlBossCinematic() : base()
    {
        this.skipIntro = true;
        this.fovSpeed = 0.5f;
        this.desiredFov = 10.0f;
        {} return;
    }

    // iterator state machine for AnimateCinematic (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateCinematic_d__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public FianlBossCinematic __4__this; // 0x20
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
        public _AnimateCinematic_d__14(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4A0230 VA: 0x1804A0230 Slot: 6
        bool IEnumerator.MoveNext()
        {
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    GameManager.Instance.cutscene = true;
                    UiManager.Instance.cinematicBars.InstaShow();
                    PlayerCamera.Instance.gameObject.SetActive(false);
                    this.__4__this.cameraCircling.gameObject.SetActive(true);
                    this.__2__current = new WaitForSeconds(1.5f);
                    this.__1__state = 1;
                    return true;
                case 1:
                    this.__1__state = -1;
                    this.__4__this.meteor.SetActive(true);
                    this.__2__current = new WaitForSeconds(4f);
                    this.__1__state = 2;
                    return true;
                case 2:
                {
                    this.__1__state = -1;
                    MapGenerationFinalBoss mapGeneration = this.__4__this.mapGeneration;
                    Quaternion rotation = Quaternion.LookRotation(-mapGeneration.spawnDirection);
                    GameObject portal = UnityEngine.Object.Instantiate<GameObject>(mapGeneration.spawnPortal, mapGeneration.spawnPosition, rotation);
                    portal.GetComponent<SpawnPlayerPortal>().StartPortal();
                    this.__4__this.target = portal.transform;
                    this.__2__current = new WaitForSeconds(1.5f);
                    this.__1__state = 3;
                    return true;
                }
                case 3:
                    this.__1__state = -1;
                    this.__4__this.cameraCircling.transform.parent.gameObject.SetActive(false);
                    PlayerCamera.Instance.gameObject.SetActive(true);
                    this.__4__this.target = null;
                    this.__4__this.cameraCirclingCamera.fieldOfView = 85f;
                    this.__4__this.cameraCircling.transform.localRotation = Quaternion.identity;
                    this.__4__this.finalFightController.SpawnBoss();
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 4;
                    return true;
                case 4:
                    this.__1__state = -1;
                    MusicController.Instance.PlayStageMusic();
                    return false;
                default:
                    return false;
            }
        }
        // RVA: 0x4A0770 VA: 0x1804A0770 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
