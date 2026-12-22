using System.Diagnostics;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4676

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ChestOpening : MonoBehaviour
{
    public SkinnedMeshRenderer chestRenderer; // 0x20
    public Animator chestAnimator; // 0x28
    public AudioSource sfxOpen; // 0x30
    public AudioSource sfxBuildup; // 0x38
    public AudioSource sfxBuildupIntro; // 0x40
    [global::System.NonSerialized] public bool spinning; // 0x48
    [global::System.NonSerialized] public bool opened; // 0x49
    public AudioClip buildupCommon; // 0x50
    public AudioClip buildupRare; // 0x58
    public AudioClip buildupEpic; // 0x60
    public AudioClip buildupLegendary; // 0x68
    public AudioClip skipCommon; // 0x70
    public AudioClip skipRare; // 0x78
    public AudioClip skipEpic; // 0x80
    public AudioClip skipLegendary; // 0x88
    public GameObject backgroundParticles; // 0x90
    public ParticleSystem itemShine; // 0x98
    public ParticleSystem backgroundGlow; // 0xa0
    public ParticleSystem[] psChestEmission; // 0xa8
    public GameObject particlesCoinsParent; // 0xb0
    public Mesh meshNormal; // 0xb8
    public Mesh meshFree; // 0xc0
    public Mesh meshEvil; // 0xc8
    public Material matNormal; // 0xd0
    public Material matFree; // 0xd8
    public Material matEvil; // 0xe0
    public Material matFreeCrypt; // 0xe8
    public Material matGhost; // 0xf0
    public Camera cam; // 0xf8
    public static Action<ItemData> A_ChestFinished; // static @0x0
    [global::System.NonSerialized] public ItemData itemData; // 0x100
    [global::System.NonSerialized] public List<ItemData> rollingItems; // 0x108
    public RawImage itemIcon; // 0x110
    [global::System.NonSerialized] public int index; // 0x118
    public const float updateRate = 0.06f;
    [global::System.NonSerialized] public float nextIconUpdate; // 0x11c
    [global::System.NonSerialized] public Vector3 desiredPosition; // 0x120
    public GameObject fxCommon; // 0x130
    public GameObject fxRare; // 0x138
    public GameObject fxEpic; // 0x140
    public GameObject fxLegendary; // 0x148
    public GameObject fxCorrupted; // 0x150
    public GameObject fxFinal; // 0x158
    public Texture[] testSpinTextures; // 0x160
    [global::System.NonSerialized] public bool canSkip; // 0x168
    [global::System.NonSerialized] public bool skipped; // 0x169
    [global::System.NonSerialized] public float desiredFov; // 0x16c
    [global::System.NonSerialized] public float defaultFov; // 0x170
    [global::System.NonSerialized] public float timeBetweenTiers; // 0x174
    // RVA: 0x351660 VA: 0x180351660
    public void SetChest(EChest chestType)
    {
        object obj4;
        SkinnedMeshRenderer skinnedMeshRenderer1;
        Material material1;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_180351938;
        }
        L_180351937:
        throw new NullReferenceException();
        L_180351938:
        gameObject1.SetActive(true);
        if (unchecked((int)(chestType)) == 0)
        {
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.chestRenderer.sharedMesh = this.meshNormal;
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            skinnedMeshRenderer1 = this.chestRenderer;
            material1 = this.matNormal;
            ((Renderer)(object)(skinnedMeshRenderer1)).material = (Material)(object)(material1);
        }
        else if (chestType == EChest.Free)
        {
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.chestRenderer.sharedMesh = this.meshFree;
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            skinnedMeshRenderer1 = this.chestRenderer;
            material1 = this.matFree;
            ((Renderer)(object)(skinnedMeshRenderer1)).material = (Material)(object)(material1);
        }
        else if (chestType == EChest.FreeCrypt)
        {
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.chestRenderer.sharedMesh = this.meshFree;
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            skinnedMeshRenderer1 = this.chestRenderer;
            material1 = this.matFreeCrypt;
            ((Renderer)(object)(skinnedMeshRenderer1)).material = (Material)(object)(material1);
        }
        else if (chestType == EChest.Corrupt)
        {
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.chestRenderer.sharedMesh = this.meshEvil;
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            skinnedMeshRenderer1 = this.chestRenderer;
            material1 = this.matEvil;
            ((Renderer)(object)(skinnedMeshRenderer1)).material = (Material)(object)(material1);
        }
        else if (chestType != EChest.Ghost)
        {
        }
        else
        {
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            this.chestRenderer.sharedMesh = this.meshNormal;
            if (this.chestRenderer == null)
            {
                throw new NullReferenceException();
            }
            skinnedMeshRenderer1 = this.chestRenderer;
            material1 = this.matGhost;
            ((Renderer)(object)(skinnedMeshRenderer1)).material = (Material)(object)(material1);
        }
        this.spinning = false;
        this.opened = false;
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.itemIcon.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = Vector3.zero;
        float real1 = vector31.z;
        float real2 = Vector3.zero.x;
        float real3 = Vector3.zero.y;
        Vector3 vector32 = Vector3.zero;
        transform1.localPosition = new Vector3 { x = real2, y = real3, z = real1 };
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = this.itemIcon.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector33 = Vector3.zero;
        real1 = vector33.z;
        float real4 = Vector3.zero.x;
        float real5 = Vector3.zero.y;
        Vector3 vector34 = Vector3.zero;
        transform2.localScale = new Vector3 { x = real4, y = real5, z = real1 };
        if (this.fxFinal == null)
        {
            throw new NullReferenceException();
        }
        this.fxFinal.SetActive(false);
        GameObject gameObject2 = this.backgroundParticles;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(false);
        if (this.itemShine == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject3 = this.itemShine.gameObject;
        if (gameObject3 == null)
        {
            throw new NullReferenceException();
        }
        gameObject3.SetActive(false);
        if (this.chestAnimator == null)
        {
            throw new NullReferenceException();
        }
        this.chestAnimator.Play("Intro", 0, 0f);
    }
    // RVA: 0x351940 VA: 0x180351940
    public void SetRender(EChest chest)
    {
        SkinnedMeshRenderer skinnedMeshRenderer1;
        if (unchecked((int)(chest)) != 0)
        {
            if (chest != EChest.Free)
            {
                if (chest != EChest.FreeCrypt)
                {
                    if (chest != EChest.Corrupt)
                    {
                        if (chest != EChest.Ghost)
                        {
                            return;
                        }
                        if (this.chestRenderer == null)
                        {
                            skinnedMeshRenderer1 = this.chestRenderer;
                        }
                        else
                        {
                            this.chestRenderer.sharedMesh = this.meshNormal;
                            if (this.chestRenderer == null)
                            {
                                skinnedMeshRenderer1 = this.chestRenderer;
                            }
                            else
                            {
                                ((Renderer)(object)(this.chestRenderer)).material = (Material)(object)(this.matGhost); return;
                            }
                        }
                    }
                    else if (this.chestRenderer == null)
                    {
                        skinnedMeshRenderer1 = this.chestRenderer;
                    }
                    else
                    {
                        this.chestRenderer.sharedMesh = this.meshEvil;
                        if (this.chestRenderer == null)
                        {
                            skinnedMeshRenderer1 = this.chestRenderer;
                        }
                        else
                        {
                            ((Renderer)(object)(this.chestRenderer)).material = (Material)(object)(this.matEvil); return;
                        }
                    }
                }
                else if (this.chestRenderer == null)
                {
                    skinnedMeshRenderer1 = this.chestRenderer;
                }
                else
                {
                    this.chestRenderer.sharedMesh = this.meshFree;
                    if (this.chestRenderer == null)
                    {
                        skinnedMeshRenderer1 = this.chestRenderer;
                    }
                    else
                    {
                        ((Renderer)(object)(this.chestRenderer)).material = (Material)(object)(this.matFreeCrypt); return;
                    }
                }
            }
            else if (this.chestRenderer == null)
            {
                skinnedMeshRenderer1 = this.chestRenderer;
            }
            else
            {
                this.chestRenderer.sharedMesh = this.meshFree;
                if (this.chestRenderer == null)
                {
                    skinnedMeshRenderer1 = this.chestRenderer;
                }
                else
                {
                    ((Renderer)(object)(this.chestRenderer)).material = (Material)(object)(this.matFree); return;
                }
            }
        }
        else if (this.chestRenderer == null)
        {
            skinnedMeshRenderer1 = this.chestRenderer;
        }
        else
        {
            this.chestRenderer.sharedMesh = this.meshNormal;
            if (this.chestRenderer == null)
            {
                skinnedMeshRenderer1 = this.chestRenderer;
            }
            else
            {
                ((Renderer)(object)(this.chestRenderer)).material = (Material)(object)(this.matNormal); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351380 VA: 0x180351380
    public void OpenChest(ItemData itemData)
    {
        this.canSkip = false;
        this.skipped = false;
        this.itemData = itemData;
        if (this.chestAnimator == null)
        {
            var obj5 = this.chestAnimator;
        }
        else
        {
            this.chestAnimator.Play("Open");
            ChestOpening._AnimateOpening_d__48 obj6 = (global::ChestOpening._AnimateOpening_d__48)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestOpening._AnimateOpening_d__48));
            obj6.__1__state = 0;
            obj6.__4__this = this;
            obj6.itemData = itemData;
            Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj6)));
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            if (itemData != null)
            {
                Dictionary<EItemRarity, List<ItemData>> dictionary21 = RunUnlockables.availableItems;
                if (dictionary21 != null)
                {
                    var obj9 = dictionary21[itemData.rarity];
                    List<ItemData> list11 = Enumerable.ToList<ItemData>(obj9);
                    this.rollingItems = list11;
                    if (this.rollingItems == null)
                    {
                        var obj11 = this.rollingItems;
                    }
                    else
                    {
                        Func<ItemData, int> func22;
                        int num1 = global::WebPort.Raw.L(this.rollingItems)._size;
                        if (num1 <= 2)
                        {
                            var obj14 = this.rollingItems;
                        }
                        else
                        {
                            bool flag1 = this.rollingItems.Remove(itemData);
                        }
                        List<ItemData> list12 = this.rollingItems;
                        RuntimeHelpers.RunClassConstructor(typeof(ChestOpening.__c).TypeHandle);
                        Func<ItemData, int> func21 = ChestOpening.__c.__9__33_0;
                        if (func21 != null)
                        {
                            func22 = func21;
                        }
                        else
                        {
                            ChestOpening.__c obj18 = ChestOpening.__c.__9;
                            Func<ItemData, int> func23 = new Func<ItemData, int>(obj18._OpenChest_b__33_0);
                            ChestOpening.__c.__9__33_0 = func23;
                            func22 = func23;
                        }
                        IOrderedEnumerable<ItemData> orderedEnumerable11 = Enumerable.OrderBy<ItemData, int>(list12, func22);
                        List<ItemData> list13 = Enumerable.ToList<ItemData>(orderedEnumerable11);
                        this.rollingItems = list13;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351AA0 VA: 0x180351AA0
    public void Update()
    {
        object obj24;
        List<ItemData> list11;
        int num1;
        if (this.canSkip)
        {
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                if ((SaveManager.__field_Instance).config != null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
                    if (MyInputManager.GetButtonDown(MyInputManager.Interact))
                    {
                        this.skipped = true;
                    }
                    else if (!(Input.GetMouseButtonDown(0)))
                    {
                    }
                    else
                    {
                        this.skipped = true;
                    }
                }
            }
        }
        if (this.opened)
        {
            goto L_180351fee;
        }
        L_180351e2b:
        if (this.spinning)
        {
            goto L_180351ff0;
        }
        L_180351ef0:
        float real1 = this.defaultFov;
        float real2 = this.desiredFov;
        float real3 = Time.deltaTime;
        float real4 = (0f > real3 * 14.0f) == true ? 0f : ((real3 * 14.0f) > (1.0f)) == false ? real3 * 14.0f : 1.0f;
        this.desiredFov = (real1 - real2) * real4 + real2;
        if (this.cam != null)
        {
            goto L_180351ff2;
        }
        var obj22 = this.cam;
        L_180351fed:
        throw new NullReferenceException();
        L_180351ff2:
        Camera camera1 = this.cam;
        float real5 = this.cam.fieldOfView;
        float real6 = this.desiredFov;
        float real7 = Time.deltaTime;
        float real8 = (0f > real7 * 15.0f) == true ? 0f : ((real7 * 15.0f) > (1.0f)) == false ? real7 * 15.0f : 1.0f;
        camera1.fieldOfView = (real6 - real5) * real8 + real5; return;
        goto L_180351ff1;
        L_180351ff0:
        float real9 = Time.time;
        if (((real9) > (this.nextIconUpdate)) == false)
        {
            goto L_180351ef0;
        }
        if (this.rollingItems == null)
        {
            throw new NullReferenceException();
        }
        if (global::WebPort.Raw.L(this.rollingItems)._size == 1)
        {
            if (this.rollingItems == null)
            {
                throw new NullReferenceException();
            }
            var obj25 = this.rollingItems;
            list11 = this.rollingItems;
            num1 = 0;
        }
        else
        {
            float real10 = Time.time;
            int num2 = this.index;
            this.index = num2 + 0x1;
            this.nextIconUpdate = real10 + 0.06f;
            if (this.rollingItems == null)
            {
                throw new NullReferenceException();
            }
            int num3 = global::WebPort.Raw.L(this.rollingItems)._size;
            int num4 = checked((int)(unchecked((int)(num2)) / unchecked((int)(num3))));
            list11 = this.rollingItems;
            num1 = unchecked((int)(num2) - num4 * (int)(num3));
        }
        RawImage rawImage1 = this.itemIcon;
        ItemData itemData1 = list11[num1];
        if (itemData1 == null)
        {
            throw new NullReferenceException();
        }
        Texture texture1 = itemData1.GetIcon();
        if (rawImage1 == null)
        {
            throw new NullReferenceException();
        }
        rawImage1.texture = texture1;
        goto L_180351ef0;
        L_180351ff1:
        goto L_180351fef;
        L_180351fee:
        if (this.itemData == null)
        {
            throw new NullReferenceException();
        }
        float real11 = this.itemData.rarity != EItemRarity.Common ? this.itemData.rarity != EItemRarity.Rare ? 1.0f : 1.4f : 2.0f;
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.itemIcon.transform;
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform2 = this.itemIcon.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform2.localPosition;
        float real12 = this.desiredPosition.y;
        float real13 = this.desiredPosition.z;
        float real14 = vector31.x;
        float real15 = vector31.y;
        float real16 = vector31.z;
        float real17 = this.desiredPosition.x;
        float real18 = Time.deltaTime;
        float real19 = (0f > real18 * real11) == true ? 0f : ((real18 * real11) > (1.0f)) == false ? real18 * real11 : 1.0f;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.localPosition = new Vector3 { x = (real17 - real14) * real19 + real14, y = (real12 - real15) * real19 + real15, z = (real13 - real16) * real19 + real16 };
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform3 = this.itemIcon.transform;
        if (this.itemIcon == null)
        {
            throw new NullReferenceException();
        }
        Transform transform4 = this.itemIcon.transform;
        if (transform4 == null)
        {
            throw new NullReferenceException();
        }
        vector31 = transform4.localScale;
        float real23 = vector31.z;
        float real24 = vector31.y;
        float real25 = vector31.x;
        float real26 = Vector3.one.y;
        float real27 = Vector3.one.z;
        Vector3 vector32 = Vector3.one;
        float real28 = Time.deltaTime;
        float real29 = (0f > real28 * real11) == true ? 0f : ((real28 * real11) > (1.0f)) == false ? real28 * real11 : 1.0f;
        if (transform3 == null)
        {
            throw new NullReferenceException();
        }
        float real30 = (vector32.x - real25) * real29 + real25;
        transform3.localScale = new Vector3 { x = real30, y = (real26 - real24) * real29 + real24, z = (real27 - real23) * real29 + real23 };
        goto L_180351e2b;
        L_180351fef: ;
    }
    // RVA: 0x3512F0 VA: 0x1803512F0
    public IEnumerator AnimateOpening(ItemData itemData)
    {
        ChestOpening._AnimateOpening_d__48 obj5 = (global::ChestOpening._AnimateOpening_d__48)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestOpening._AnimateOpening_d__48));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.itemData = itemData;
        return obj5;
    }
    // RVA: 0x351260 VA: 0x180351260
    public IEnumerator AnimateEffects(ItemData itemData)
    {
        ChestOpening._AnimateEffects_d__54 obj5 = (global::ChestOpening._AnimateEffects_d__54)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ChestOpening._AnimateEffects_d__54));
        obj5.__1__state = 0;
        obj5.__4__this = this;
        obj5.itemData = itemData;
        return obj5;
    }
    // RVA: 0x352000 VA: 0x180352000
    public ChestOpening() : base()
    {
        this.desiredPosition = new Vector3(0f, 2.5f, 0f);
        this.desiredFov = 40f;
        this.defaultFov = 40f;
        this.timeBetweenTiers = 0.32f;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static ChestOpening.__c __9; // static @0x0
        public static Func<ItemData, int> __9__33_0; // static @0x8
        // RVA: 0x3634F0 VA: 0x1803634F0
        static __c()
        {
            ChestOpening.__c obj1 = new ChestOpening.__c();
            ChestOpening.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x363410 VA: 0x180363410
        public int _OpenChest_b__33_0(ItemData x)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
            if (MyRandom.random == null)
            {
                throw new NullReferenceException();
            }
            int num1 = MyRandom.random.Next();
            return num1;
        }
    }

    // iterator state machine for AnimateEffects (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateEffects_d__54 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ChestOpening __4__this; // 0x20
        public ItemData itemData; // 0x28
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
        public _AnimateEffects_d__54(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x361D80 VA: 0x180361D80 Slot: 6
        bool IEnumerator.MoveNext()
        {
            ChestOpening chest = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    chest.sfxOpen.Play();
                    this.__2__current = new WaitForSeconds(0.4f);
                    this.__1__state = 1;
                    return true;

                case 1:
                    this.__1__state = -1;
                    if (this.itemData.rarity == EItemRarity.Corrupted)
                    {
                        chest.fxCorrupted.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        return this.UiC_Buildup(chest);
                    }
                    chest.fxCommon.SetActive(true);
                    chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    chest.desiredFov = 35f;
                    if (this.itemData.rarity != EItemRarity.Common)
                    {
                        this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                        this.__1__state = 2;
                        return true;
                    }
                    goto case 2;

                case 2:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Common)
                    {
                        chest.fxCommon.SetActive(false);
                        chest.fxRare.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        if (this.itemData.rarity != EItemRarity.Rare)
                        {
                            this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                            this.__1__state = 3;
                            return true;
                        }
                    }
                    goto case 3;

                case 3:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Rare)
                    {
                        chest.fxRare.SetActive(false);
                        chest.fxEpic.SetActive(true);
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                        chest.desiredFov = 35f;
                        if (this.itemData.rarity != EItemRarity.Epic)
                        {
                            this.__2__current = new WaitForSeconds(chest.timeBetweenTiers);
                            this.__1__state = 4;
                            return true;
                        }
                    }
                    goto case 4;

                case 4:
                    this.__1__state = -1;
                    if (this.itemData.rarity > EItemRarity.Epic)
                    {
                        chest.fxEpic.SetActive(false);
                        chest.fxLegendary.SetActive(true);
                        chest.desiredFov = 35f;
                        chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    }
                    return this.UiC_Buildup(chest);

                default:
                    this.__1__state = -1;
                    return false;
            }
        }
        // RVA: 0x3622D0 VA: 0x1803622D0 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }

    // iterator state machine for AnimateOpening (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _AnimateOpening_d__48 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ChestOpening __4__this; // 0x20
        public ItemData itemData; // 0x28
        public float _timer_5__2; // 0x30
        public float _waitTime_5__3; // 0x34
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
        public _AnimateOpening_d__48(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x362340 VA: 0x180362340 Slot: 6
        bool IEnumerator.MoveNext()
        {
            ChestOpening chest = this.__4__this;
            switch (this.__1__state)
            {
                case 0:
                    this.__1__state = -1;
                    ChestOpening._AnimateEffects_d__54 effects = new ChestOpening._AnimateEffects_d__54(0);
                    effects.__4__this = chest;
                    effects.itemData = this.itemData;
                    this.__2__current = effects;
                    this.__1__state = 1;
                    return true;

                case 1:
                    this.__1__state = -1;
                    chest.particlesCoinsParent.SetActive(true);
                    foreach (ParticleSystem ps in chest.psChestEmission)
                    {
                        ps.enableEmission = true;
                    }
                    if (SaveManager.__field_Instance != null && SaveManager.__field_Instance.progression != null)
                    {
                        if (MyStats.GetStat(EMyStat.chestsOpened.ToString()) > 10f)
                        {
                            chest.canSkip = true;
                        }
                    }
                    this._timer_5__2 = 0f;
                    this._waitTime_5__3 = 1.5f;
                    switch (this.itemData.rarity)
                    {
                        case EItemRarity.Rare: this._waitTime_5__3 = 2.26f; break;
                        case EItemRarity.Epic:
                        case EItemRarity.Legendary:
                        case EItemRarity.Corrupted: this._waitTime_5__3 = 3.005f; break;
                    }
                    ControllerShaker.Shake(1, 0.15f, this._waitTime_5__3);
                    goto case 2;

                case 2:
                    this.__1__state = -1;
                    if (this._waitTime_5__3 > this._timer_5__2)
                    {
                        if (!chest.skipped)
                        {
                            this._timer_5__2 += Time.deltaTime;
                            this.__2__current = null;
                            this.__1__state = 2;
                            return true;
                        }
                        chest.sfxBuildup.Stop();
                        switch (this.itemData.rarity)
                        {
                            case EItemRarity.Common: chest.sfxBuildup.clip = chest.skipCommon; break;
                            case EItemRarity.Rare: chest.sfxBuildup.clip = chest.skipRare; break;
                            case EItemRarity.Epic: chest.sfxBuildup.clip = chest.skipEpic; break;
                            case EItemRarity.Legendary: chest.sfxBuildup.clip = chest.skipLegendary; break;
                        }
                        chest.sfxBuildup.Play();
                    }
                    chest.canSkip = false;
                    chest.fxFinal.SetActive(true);
                    chest.spinning = false;
                    chest.itemShine.startColor = MyColorUtility.GetItemRarityColor(this.itemData.rarity);
                    chest.itemShine.gameObject.SetActive(true);
                    chest.fxCommon.SetActive(false);
                    chest.itemIcon.texture = this.itemData.icon;
                    foreach (ParticleSystem ps in chest.psChestEmission)
                    {
                        ps.enableEmission = false;
                    }
                    this.__2__current = new WaitForSeconds(0.1f);
                    this.__1__state = 3;
                    return true;

                case 3:
                    this.__1__state = -1;
                    chest.itemIcon.transform.localScale = Vector3.one * 1.75f;
                    chest.fxCommon.SetActive(false);
                    chest.fxRare.SetActive(false);
                    chest.fxEpic.SetActive(false);
                    chest.fxLegendary.SetActive(false);
                    chest.fxCorrupted.SetActive(false);
                    chest.chestAnimator.Play("OpenedBounce", 0, 0f);
                    chest.backgroundGlow.enableEmission = false;
                    chest.desiredFov = 10f;
                    if (ChestOpening.A_ChestFinished != null)
                    {
                        ChestOpening.A_ChestFinished(this.itemData);
                    }
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 4;
                    return true;

                default:
                    this.__1__state = -1;
                    return false;
            }
        }
        // RVA: 0x362A90 VA: 0x180362A90 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
