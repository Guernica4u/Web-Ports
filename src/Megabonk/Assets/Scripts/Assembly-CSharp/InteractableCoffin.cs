using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4761

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class InteractableCoffin : BaseInteractable
{
    public const int numCoffins = 4;
    public GameObject rayFx; // 0x58
    public Animator coffinAnimator; // 0x60
    public LocalizedString interactString; // 0x68
    public Transform bossSpawnPos; // 0x70
    public GameObject zone; // 0x78
    public GameObject minimapIcon; // 0x80
    public GameObject keyPickup; // 0x88
    public AudioSource ambience; // 0x90
    public static int currentGhostIndex; // static @0x0
    [global::System.NonSerialized] public HashSet<Enemy> minibossEnemies; // 0x98
    public static bool hasActiveFight; // static @0x4
    [global::System.NonSerialized] public bool interacted; // 0xa0
    public AudioSource audio; // 0xa8
    public ParticleSystem[] stormParticles; // 0xb0
    public MeshRenderer fogOfWarRenderer; // 0xb8
    public GameObject zoneCollider; // 0xc0
    public GameObject zoneRenderer; // 0xc8
    [global::System.NonSerialized] public Material fogOfWarMaterial; // 0xd0
    [global::System.NonSerialized] public float fogIntensityDefault; // 0xd8
    [global::System.NonSerialized] public float fogIntensityNew; // 0xdc
    [global::System.NonSerialized] public Color fogColorDefault; // 0xe0
    [global::System.NonSerialized] public Color fogColorNew; // 0xf0
    [global::System.NonSerialized] public float audioVolume; // 0x100
    [global::System.NonSerialized] public float fadeOverTime; // 0x104
    [global::System.NonSerialized] public float fadeZoneTime; // 0x108
    [global::System.NonSerialized] public float fadeTime; // 0x10c
    [global::System.NonSerialized] public bool isActive; // 0x110
    [global::System.NonSerialized] public bool startedAnimating; // 0x111
    // RVA: 0x4C6AC0 VA: 0x1804C6AC0
    public void Awake()
    {
        object obj1;
        InteractableCoffin.hasActiveFight = false;
        InteractableCoffin.currentGhostIndex = 0;
        if (this.audio == null)
        {
            obj1 = this.audio;
        }
        else
        {
            float real1 = this.audio.volume;
            this.audioVolume = real1;
            if (this.fogOfWarRenderer == null)
            {
                obj1 = this.fogOfWarRenderer;
            }
            else
            {
                Material material1 = (Material)(((Renderer)(object)(this.fogOfWarRenderer)).material);
                this.fogOfWarMaterial = material1;
                RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
                Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyDied);
                Delegate delegate1 = Delegate.Combine(action11, action12);
                if (delegate1 != null)
                {
                    Action<Enemy> action13 = delegate1 as Action<Enemy>;
                    if (action13 == null)
                    {
                        throw new InvalidCastException();
                    }
                    Enemy.A_EnemyReleasedFromPool = action13;
                    Action<Enemy> action14 = delegate1 as Action<Enemy>;
                    if (action14 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    Enemy.A_EnemyReleasedFromPool = null;
                }
                Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
                Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteracted);
                Delegate delegate2 = Delegate.Combine(action21, action22);
                if (delegate2 != null)
                {
                    Action<BaseInteractable, bool> action23 = delegate2 as Action<BaseInteractable, bool>;
                    if (action23 == null)
                    {
                        throw new InvalidCastException();
                    }
                    DetectInteractables.A_Interacted = action23;
                    Action<BaseInteractable, bool> action24 = delegate2 as Action<BaseInteractable, bool>;
                    if (action24 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    DetectInteractables.A_Interacted = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C7C90 VA: 0x1804C7C90
    public void Start()
    {
        base.Start();
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        StageData stageData1 = MapController.__field_currentStage;
        if (stageData1 != null)
        {
            this.fogColorDefault = stageData1.fogColor;
            StageData stageData2 = MapController.__field_currentStage;
            if (stageData2 != null)
            {
                this.fogIntensityDefault = stageData2.fogIntensity;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C7700 VA: 0x1804C7700
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyDied);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Enemy> action13 = delegate1 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action13;
            Action<Enemy> action14 = delegate1 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
        Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteracted);
        Delegate delegate2 = Delegate.Remove(action21, action22);
        if (delegate2 != null)
        {
            Action<BaseInteractable, bool> action23 = delegate2 as Action<BaseInteractable, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            DetectInteractables.A_Interacted = action23;
            Action<BaseInteractable, bool> action24 = delegate2 as Action<BaseInteractable, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            DetectInteractables.A_Interacted = null;
        }
    }
    // RVA: 0x4C7360 VA: 0x1804C7360 Slot: 4
    public override bool Interact()
    {
        if (this.interacted)
        {
            return false;
        }
        this.interacted = true;
        InteractableCoffin.hasActiveFight = true;
        if (this.coffinAnimator != null)
        {
            goto L_1804c76ee;
        }
        var obj13 = this.coffinAnimator;
        L_1804c76ed:
        throw new NullReferenceException();
        L_1804c76ee:
        this.coffinAnimator.Play("CoffinOpen");
        if (this.zoneCollider == null)
        {
            throw new NullReferenceException();
        }
        this.zoneCollider.SetActive(true);
        if (this.rayFx == null)
        {
            throw new NullReferenceException();
        }
        this.rayFx.SetActive(false);
        this.Invoke("FadeIn", 0.3f);
        if (this.minimapIcon == null)
        {
            throw new NullReferenceException();
        }
        this.minimapIcon.SetActive(false);
        if (GameManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        int num1 = GameManager.Instance.bossCurses;
        if (num1 + 1 <= 0)
        {
            var obj15 = GameManager.Instance;
        }
        else
        {
            GameManager gameManager1 = GameManager.Instance;
            int num2 = 0;
            float real1 = 1.0f;
            while (true)
            {
                EnemyManager enemyManager1;
                RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                int num3 = InteractableCoffin.currentGhostIndex;
                if (num3 != 0)
                {
                    goto L_1804c76f0;
                }
                L_1804c75a6:
                if (DataManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                int num4 = 44;
                goto L_1804c76f1;
                L_1804c76f0:
                if (num3 == 1)
                {
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    num4 = 45;
                }
                else if (num3 == 2)
                {
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    num4 = 46;
                }
                else
                {
                    if (num3 != 3)
                    {
                        goto L_1804c75a6;
                    }
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    num4 = 47;
                }
                L_1804c76f1:
                EnemyManager enemyManager2 = EnemyManager.Instance;
                EnemyData enemyData1 = DataManager.Instance.GetEnemyData((EEnemy)(num4));
                if (enemyData1 == null)
                {
                    throw new NullReferenceException();
                }
                if (this.bossSpawnPos == null)
                {
                    throw new NullReferenceException();
                }
                EEnemy eEnemy1 = enemyData1.enemyName;
                Vector3 vector31 = this.bossSpawnPos.position;
                if (enemyManager2 == null)
                {
                    throw new NullReferenceException();
                }
                float real5 = vector31.z;
                float real6 = vector31.z;
                float real7 = vector31.y;
                float real8 = vector31.x;
                float real9 = vector31.x;
                float real10 = vector31.y;
                Enemy enemy1 = enemyManager2.SpawnBoss(eEnemy1, 0, EEnemyFlag.Boss, new Vector3 { x = real8, y = real7, z = real6 }, real1);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (enemy1 == null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                    Debug.LogError("Failed to spawn miniboss from coffin");
                }
                else
                {
                    if (this.minibossEnemies == null)
                    {
                        throw new NullReferenceException();
                    }
                    bool flag2 = this.minibossEnemies.Add(enemy1);
                }
                if (!(num2 + 1 < num1 + 1))
                {
                    break;
                }
                num2 += 1;
            }
        }
        InteractableCoffin.currentGhostIndex += 1;
        return true;
    }
    // RVA: 0x4C7940 VA: 0x1804C7940
    public void OnEnemyDied(Enemy enemy)
    {
        object obj3;
        if (this.minibossEnemies == null)
        {
            obj3 = this.minibossEnemies;
        }
        else
        {
            if (!(this.minibossEnemies.Contains(enemy)))
            {
                return;
            }
            if (this.minibossEnemies == null)
            {
                obj3 = this.minibossEnemies;
            }
            else
            {
                object obj4;
                bool flag2 = this.minibossEnemies.Remove(enemy);
                if (this.minibossEnemies == null)
                {
                    obj4 = this.minibossEnemies;
                }
                else
                {
                    if (this.minibossEnemies.Count > 0)
                    {
                        var obj5 = this.minibossEnemies;
                        return;
                    }
                    if (this.keyPickup == null)
                    {
                        obj4 = this.minibossEnemies;
                        obj3 = this.keyPickup;
                    }
                    else
                    {
                        this.keyPickup.SetActive(true);
                        if (UiManager.Instance == null)
                        {
                            obj4 = UiManager.Instance;
                        }
                        else if (this.keyPickup == null)
                        {
                            obj4 = UiManager.Instance;
                            obj3 = this.keyPickup;
                        }
                        else
                        {
                            ObjectiveArrow objectiveArrow1 = UiManager.Instance.objectiveArrow;
                            Transform transform1 = this.keyPickup.transform;
                            float real1 = Vector3.up.z * 4.5f;
                            float real2 = Vector3.up.y * 4.5f;
                            Vector3 vector31 = Vector3.up * 4.5f;
                            if (objectiveArrow1 != null)
                            {
                                float real6 = 1.0f;
                                float real7 = 999999.0f;
                                float real5 = (Vector3.up * 4.5f).x;
                                Vector3 vector32 = Vector3.up * 4.5f;
                                objectiveArrow1.SetTarget(transform1, new Vector3 { x = real5, y = real2, z = real1 }, 0f, real7, real6);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnKeyPickedUp()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnZoneCharged()
    {
    }
    // RVA: 0x4C7AF0 VA: 0x1804C7AF0
    public void OnInteracted(BaseInteractable interactable, bool succeess)
    {
        if (interactable == null || interactable.gameObject != this.keyPickup || !succeess) return;
        this.zone.SetActive(false);
        this.fogOfWarRenderer.gameObject.SetActive(false);
        InteractableCoffin.hasActiveFight = false;
        this.FadeOut();
        if (UiManager.Instance.objectiveArrow != null) UiManager.Instance.objectiveArrow.ClearTarget();
    }
    // RVA: 0x4C7340 VA: 0x1804C7340 Slot: 5
    public override string GetInteractString()
    {
        if (this.interactString == null)
        {
            throw new NullReferenceException();
        }
        return this.interactString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C6D80 VA: 0x1804C6D80 Slot: 7
    public override bool CanInteract()
    {
        if (!this.interacted)
        {
            return !InteractableCoffin.hasActiveFight;
        }
        return false;
    }
    // RVA: 0x4C7280 VA: 0x1804C7280
    public EnemyData GetEnemyData()
    {
        int num1 = InteractableCoffin.currentGhostIndex;
        if (num1 == 0)
        {
            if (DataManager.Instance != null)
            {
                return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave1); /* tail */
            }
        }
        else
        {
            if (num1 == 1)
            {
                if (DataManager.Instance != null)
                {
                    return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave2); /* tail */
                }
            }
            else
            {
                if (num1 == 2)
                {
                    if (DataManager.Instance != null)
                    {
                        return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave3); /* tail */
                    }
                }
                else
                {
                    if (num1 != 3)
                    {
                        if (DataManager.Instance != null)
                        {
                            return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave1); /* tail */
                        }
                    }
                    else
                    {
                        if (DataManager.Instance != null)
                        {
                            return DataManager.Instance.GetEnemyData(EEnemy.GhostGrave4); /* tail */
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C6DE0 VA: 0x1804C6DE0
    public void FadeIn()
    {
        this.isActive = true;
        this.startedAnimating = true;
        this.fogOfWarRenderer.enabled = true;
        this.fogIntensityDefault = MapController.__field_currentStage.fogIntensity;
        this.fogColorDefault = MapController.__field_currentStage.fogColor;
        this.fogColorNew = Color.LerpUnclamped(this.fogColorDefault, Color.black, 0.65f);
        Vector3 away = (MyPlayer.Instance.transform.position - this.transform.position).normalized;
        MyPlayer.Instance.playerMovement.PushPlayer((away + Vector3.up * 0.5f).normalized * 22f);
        this.fadeTime = 0f;
        this.audio.volume = 0f;
        this.audio.Play();
        this.Storm(true);
    }
    // RVA: 0x4C7200 VA: 0x1804C7200
    public void FadeOut()
    {
        this.fadeTime = 0f;
        this.isActive = false;
        this.Storm(false);
    }
    // RVA: 0x4C7D90 VA: 0x1804C7D90
    public void Update()
    {
        if (!this.startedAnimating || this.fadeTime >= this.fadeOverTime) return;
        this.fadeTime = Mathf.Clamp(this.fadeTime + MyTime.deltaTime, 0f, this.fadeOverTime);
        float t = this.fadeTime / this.fadeOverTime, shown = this.isActive ? t : 1f - t;
        this.fogOfWarMaterial.SetColor("_Color", new Color(0f, 0f, 0f, shown));
        this.audio.volume = shown * this.audioVolume;
        RenderSettings.fogDensity = Mathf.Lerp(this.fogIntensityDefault, this.fogIntensityNew, shown);
        RenderSettings.fogColor = Color.Lerp(this.fogColorDefault, this.fogColorNew, shown);
        bool over = this.fadeTime >= this.fadeOverTime;
        if (over && !this.isActive) this.audio.Stop();
        this.zoneRenderer.transform.localScale = Vector3.one * Easing.OutCirc(Mathf.Clamp01(this.fadeTime / this.fadeZoneTime));
        if (over && !this.isActive && this.interacted) this.enabled = false;
    }
    // RVA: 0x4C81D0 VA: 0x1804C81D0
    public InteractableCoffin() : base()
    {
        HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
        this.minibossEnemies = hashSet11;
        this.fogIntensityNew = 0.015f;
        this.fadeOverTime = 3.0f;
        this.fadeZoneTime = 3.0f;
        this.showOutline = true;
        {} return;
    }
}
