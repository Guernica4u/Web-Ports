using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using System.Diagnostics;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Steam.LeaderboardsNew;
using TMPro;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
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
        this.gameObject.SetActive(true);
        switch (chestType)
        {
            case EChest.Normal:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matNormal;
                break;
            case EChest.Corrupt:
                this.chestRenderer.sharedMesh = this.meshEvil;
                this.chestRenderer.material = this.matEvil;
                break;
            case EChest.Free:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFree;
                break;
            case EChest.FreeCrypt:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFreeCrypt;
                break;
            case EChest.Ghost:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matGhost;
                break;
        }
        this.spinning = false;
        this.opened = false;
        this.itemIcon.transform.localPosition = Vector3.zero;
        this.itemIcon.transform.localScale = Vector3.zero;
        this.fxFinal.SetActive(false);
        this.backgroundParticles.SetActive(false);
        this.itemShine.gameObject.SetActive(false);
        this.chestAnimator.Play("Intro", 0, 0f);
    }
    // RVA: 0x351940 VA: 0x180351940
    public void SetRender(EChest chest)
    {
        switch (chest)
        {
            case EChest.Normal:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matNormal;
                return;
            case EChest.Corrupt:
                this.chestRenderer.sharedMesh = this.meshEvil;
                this.chestRenderer.material = this.matEvil;
                return;
            case EChest.Free:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFree;
                return;
            case EChest.FreeCrypt:
                this.chestRenderer.sharedMesh = this.meshFree;
                this.chestRenderer.material = this.matFreeCrypt;
                return;
            case EChest.Ghost:
                this.chestRenderer.sharedMesh = this.meshNormal;
                this.chestRenderer.material = this.matGhost;
                return;
        }
    }
    // RVA: 0x351380 VA: 0x180351380
    public void OpenChest(ItemData itemData)
    {
        this.canSkip = false;
        this.skipped = false;
        this.itemData = itemData;
        this.chestAnimator.Play("Open");
        this.StartCoroutine(this.AnimateOpening(itemData));
        this.rollingItems = RunUnlockables.availableItems[itemData.rarity].ToList();
        if (this.rollingItems.Count > 2)
        {
            this.rollingItems.Remove(itemData);
        }
        this.rollingItems = this.rollingItems.OrderBy(x => MyRandom.random.Next()).ToList();
    }
    // RVA: 0x351AA0 VA: 0x180351AA0
    public void Update()
    {
        if (this.canSkip && SaveManager.__field_Instance != null && SaveManager.__field_Instance.config != null)
        {
            if (MyInputManager.GetButtonDown(MyInputManager.Interact) || Input.GetMouseButtonDown(0))
            {
                this.skipped = true;
            }
        }
        if (this.opened)
        {
            float speed = this.itemData.rarity == EItemRarity.Common ? 2f
                : this.itemData.rarity == EItemRarity.Rare ? 1.4f : 1f;
            float t = Mathf.Clamp01(Time.deltaTime * speed);
            this.itemIcon.transform.localPosition = Vector3.Lerp(this.itemIcon.transform.localPosition, this.desiredPosition, t);
            this.itemIcon.transform.localScale = Vector3.Lerp(this.itemIcon.transform.localScale, Vector3.one, t);
        }
        if (this.spinning && Time.time > this.nextIconUpdate)
        {
            int idx;
            if (this.rollingItems.Count == 1)
            {
                idx = 0;
            }
            else
            {
                int old = this.index;
                this.index = old + 1;
                this.nextIconUpdate = Time.time + 0.06f;
                idx = old % this.rollingItems.Count;
            }
            this.itemIcon.texture = this.rollingItems[idx].GetIcon();
        }
        this.desiredFov = Mathf.Lerp(this.desiredFov, this.defaultFov, Mathf.Clamp01(Time.deltaTime * 14f));
        this.cam.fieldOfView = Mathf.Lerp(this.cam.fieldOfView, this.desiredFov, Mathf.Clamp01(Time.deltaTime * 15f));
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
