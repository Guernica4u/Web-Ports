// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4757

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableBossSpawner : BaseInteractable
{
    public GameObject minimapIcon; // 0x58
    [global::System.NonSerialized] public List<Enemy> bossEnemies; // 0x60
    public static Action A_BossSpawned; // static @0x0
    public static Action<bool> A_BossDefeated; // static @0x8
    public static Action<int> A_NumBossesDefeated; // static @0x10
    public GameObject preventObjectsSpawningHere; // 0x68
    public GameObject portal; // 0x70
    [global::System.NonSerialized] public int numBossesDefeated; // 0x78
    public GameObject bossCurseFx; // 0x80
    // RVA: 0x4C5300 VA: 0x1804C5300
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
        Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteractable);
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
    }
    // RVA: 0x4C5940 VA: 0x1804C5940
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action12 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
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
        Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteractable);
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
    // RVA: 0x4C5E90 VA: 0x1804C5E90
    public void Start()
    {
        base.Start();
        GameObject gameObject1 = this.preventObjectsSpawningHere;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x4C5B80 VA: 0x1804C5B80
    public void OnEnemyReleasedFromPool(Enemy enemy)
    {
        unsafe
        {
            object obj6;
            if (this.bossEnemies == null)
            {
                return;
            }
            if (!(this.bossEnemies.Contains(enemy)))
            {
                return;
            }
            if (this.bossEnemies != null)
            {
                goto L_1804c5de4;
            }
            var obj5 = this.bossEnemies;
            L_1804c5de3:
            throw new NullReferenceException();
            L_1804c5de4:
            bool flag2 = this.bossEnemies.Remove(enemy);
            this.numBossesDefeated += 1;
            if (this.bossEnemies == null)
            {
                throw new NullReferenceException();
            }
            if (global::WebPort.Raw.L(this.bossEnemies)._size != 0)
            {
                var obj7 = this.bossEnemies;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                if (PickupManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                PickupManager.Instance.PickupAllXp();
                if (this.CanSpawnPortal())
                {
                    if (this.portal == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.portal.SetActive(true);
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (this.portal == null)
                    {
                        throw new NullReferenceException();
                    }
                    ObjectiveArrow objectiveArrow1 = UiManager.Instance.objectiveArrow;
                    Transform transform1 = this.portal.transform;
                    float real1 = Vector3.up.z + Vector3.up.z;
                    Vector3 vector31 = Vector3.up + Vector3.up;
                    float real2 = Vector3.up.y + Vector3.up.y;
                    if (objectiveArrow1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real6 = 1.0f;
                    float real7 = 60.0f;
                    float real5 = Vector3.up.x + Vector3.up.x;
                    Vector3 vector32 = Vector3.up + Vector3.up;
                    objectiveArrow1.SetTarget(transform1, new Vector3 { x = real5, y = real2, z = real1 }, 8.0f, real7, real6);
                }
                Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
                if (action11 != null)
                {
                    Action<bool> action12 = InteractableBossSpawner.A_BossDefeated;
                    bool flag4 = this.CanSpawnPortal();
                    action12.Invoke(flag4);
                }
                Action<int> action13 = InteractableBossSpawner.A_NumBossesDefeated;
                if (action13 != null)
                {
                    int num2 = this.numBossesDefeated;
                    action13.Invoke(num2);
                }
            }
            return;
        }
    }
    // RVA: 0x4C5540 VA: 0x1804C5540
    public bool CanSpawnPortal()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        RunConfig runConfig1 = MapController.runConfig;
        if (runConfig1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = runConfig1.mapTierIndex;
        int num2 = MapController.index;
        if (MapController.IsLastStage())
        {
            return false;
        }
        if (num2 >= num1)
        {
            return false;
        }
        return true;
    }
    // RVA: 0x4C5670 VA: 0x1804C5670 Slot: 4
    public override bool Interact()
    {
        unsafe
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.y;
                float real2 = vector31.z;
                float real3 = vector31.x;
                Transform transform2 = this.transform;
                if (transform2 != null)
                {
                    vector31 = transform2.position;
                    float real4 = vector31.z;
                    float real5 = vector31.y;
                    float real6 = vector31.x;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        Transform transform3 = myPlayer1.transform;
                        if (transform3 != null)
                        {
                            Vector3 vector32 = transform3.position;
                            float real7 = real6 - vector32.x;
                            float real8 = real5 - vector32.y;
                            float real9 = real4 - vector32.z;
                            float real10 = real6 - vector32.x;
                            float real11 = real5 - vector32.y;
                            float real12 = real4 - vector32.z;
                            float real13 = vector32.x;
                            float real14 = vector32.y;
                            float real15 = vector32.z;
                            vector32 = VectorExtensions.XZVector(new Vector3 { x = real7, y = real8, z = real9 });
                            real9 = vector32.z;
                            float real16 = vector32.x;
                            float real17 = vector32.y;
                            float real18 = vector32.z;
                            float real19 = vector32.x;
                            float real20 = vector32.y;
                            Vector3 vector33 = new Vector3 { x = real16, y = real17, z = real18 };
                            vector32 = vector33.normalized;
                            float real21 = vector32.z;
                            float real22 = vector32.y;
                            float real23 = vector32.x;
                            float real24 = vector32.x * 7.0f + real3;
                            float real25 = vector32.y * 7.0f + real1;
                            float real26 = vector32.z * 7.0f + real2;
                            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                            EnemyManager enemyManager1 = EnemyManager.Instance;
                            if (enemyManager1 != null)
                            {
                                SummonerController summonerController1 = enemyManager1.summonerController;
                                if (summonerController1 != null)
                                {
                                    List<Enemy> list11 = summonerController1.SpawnStageBoss(new Vector3 { x = real24, y = real25, z = real26 });
                                    this.bossEnemies = list11;
                                    if (this.minimapIcon == null)
                                    {
                                        var obj24 = this.minimapIcon;
                                    }
                                    else
                                    {
                                        GameObject gameObject1 = this.minimapIcon.gameObject;
                                        if (gameObject1 != null)
                                        {
                                            gameObject1.SetActive(false);
                                            GameObject gameObject2 = this.gameObject;
                                            if (gameObject2 != null)
                                            {
                                                gameObject2.tag = "Untagged";
                                                Action action1 = InteractableBossSpawner.A_BossSpawned;
                                                if (action1 != null)
                                                {
                                                    action1.Invoke();
                                                }
                                                return true;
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
    }
    // RVA: 0x4C5DF0 VA: 0x1804C5DF0
    public void OnInteractable(BaseInteractable interactable, bool success)
    {
        unsafe
        {
            object obj6;
            if (!(success))
            {
                return;
            }
            if (interactable == null)
            {
                return;
            }
            Type type1 = interactable.GetType();
            if (unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(type1))))) < unchecked((byte)(unchecked((sbyte)(global::WebPort.Raw.Depth(typeof(InteractableShrineCursed)))))))
            {
                obj6 = global::WebPort.Raw.Depth(typeof(InteractableShrineCursed));
                return;
            }
            System.Type num1 = global::WebPort.Raw.HierAt(type1, typeof(InteractableShrineCursed));
            if (num1 != typeof(InteractableShrineCursed))
            {
                obj6 = interactable.GetType();
                var obj7 = unchecked((byte)(global::WebPort.Raw.Depth(typeof(InteractableShrineCursed))));
                return;
            }
            if (this.bossCurseFx == null)
            {
                throw new NullReferenceException();
            }
            this.bossCurseFx.SetActive(true);
            return;
        }
    }
    // RVA: 0x4C5620 VA: 0x1804C5620 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "SPAWN_BOSS"); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableBossSpawner() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
