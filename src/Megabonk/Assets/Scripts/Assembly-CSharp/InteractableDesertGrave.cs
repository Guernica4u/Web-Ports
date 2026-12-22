// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4763

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableDesertGrave : BaseInteractable
{
    public EnemyData enemyData; // 0x58
    public LocalizedString interactString; // 0x60
    public GameObject chargeFx; // 0x68
    public GameObject explodeFx; // 0x70
    [global::System.NonSerialized] public Enemy myEnemy; // 0x78
    [global::System.NonSerialized] public bool done; // 0x80
    public ShrineSpawnAnimation nextShrine; // 0x88
    public float speedMultiplier; // 0x90
    public float sizeMultiplier; // 0x94
    // RVA: 0x4C9600 VA: 0x1804C9600
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
    }
    // RVA: 0x4C9810 VA: 0x1804C9810
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyDied = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyDied = null;
        }
    }
    // RVA: 0x4C9960 VA: 0x1804C9960
    public void OnEnemyDied(Enemy enemy, DamageContainer dc)
    {
        object obj15;
        Enemy enemy1 = this.myEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 != enemy)
        {
            return;
        }
        this.myEnemy = null;
        ShrineSpawnAnimation shrineSpawnAnimation1 = this.nextShrine;
        if (!(shrineSpawnAnimation1 != null))
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                MinimapCamera minimapCamera1 = myPlayer1.minimapCameraScript;
                Transform transform1 = this.transform;
                if (minimapCamera1 != null)
                {
                    minimapCamera1.RemoveArrow(transform1);
                    RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                    Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
                    Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
                    Delegate delegate1 = Delegate.Remove(action21, action22);
                    if (delegate1 != null)
                    {
                        Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                        if (action23 == null)
                        {
                            throw new InvalidCastException();
                        }
                        Enemy.A_EnemyDied = action23;
                        Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                        if (action24 == null)
                        {
                            throw new InvalidCastException();
                        }
                    }
                    else
                    {
                        Enemy.A_EnemyDied = null;
                    }
                    return;
                }
            }
        }
        else if (this.nextShrine == null)
        {
            obj15 = this.nextShrine;
        }
        else
        {
            this.nextShrine.Activate();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (this.nextShrine == null)
                {
                    obj15 = this.nextShrine;
                }
                else
                {
                    MinimapCamera minimapCamera2 = myPlayer2.minimapCameraScript;
                    Transform transform2 = this.nextShrine.transform;
                    if (minimapCamera2 != null)
                    {
                        object obj20;
                        Color color1 = Color.white;
                        minimapCamera2.AddArrow(transform2, color1);
                        if (UiManager.Instance == null)
                        {
                            obj20 = UiManager.Instance;
                        }
                        else if (this.nextShrine == null)
                        {
                            obj20 = UiManager.Instance;
                            obj15 = this.nextShrine;
                        }
                        else
                        {
                            ObjectiveArrow objectiveArrow1 = UiManager.Instance.objectiveArrow;
                            Transform transform3 = this.nextShrine.transform;
                            float real1 = Vector3.up.z + Vector3.up.z;
                            Vector3 vector31 = Vector3.up + Vector3.up;
                            float real2 = Vector3.up.y + Vector3.up.y;
                            if (objectiveArrow1 != null)
                            {
                                float real6 = 0.5f;
                                float real7 = 60.0f;
                                float real5 = Vector3.up.x + Vector3.up.x;
                                Vector3 vector32 = Vector3.up + Vector3.up;
                                objectiveArrow1.SetTarget(transform3, new Vector3 { x = real5, y = real2, z = real1 }, 15.0f, real7, real6);
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer3 = MyPlayer.Instance;
                                if (myPlayer3 != null)
                                {
                                    MinimapCamera minimapCamera3 = myPlayer3.minimapCameraScript;
                                    Transform transform4 = this.transform;
                                    if (minimapCamera3 != null)
                                    {
                                        minimapCamera3.RemoveArrow(transform4);
                                        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
                                        var obj30 = Enemy.A_EnemyDied;
                                        var obj31 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
                                        Delegate delegate2 = Delegate.Remove(obj30, obj31);
                                        if (delegate2 != null)
                                        {
                                            Action<Enemy, DamageContainer> action25 = delegate2 as Action<Enemy, DamageContainer>;
                                            if (action25 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                            Enemy.A_EnemyDied = action25;
                                            Action<Enemy, DamageContainer> action26 = delegate2 as Action<Enemy, DamageContainer>;
                                            if (action26 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                        }
                                        else
                                        {
                                            Enemy.A_EnemyDied = null;
                                        }
                                        return;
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
    // RVA: 0x4C9770 VA: 0x1804C9770 Slot: 4
    public override bool Interact()
    {
        GameObject gameObject1;
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.chargeFx == null)
        {
            gameObject1 = this.chargeFx;
        }
        else
        {
            this.chargeFx.SetActive(true);
            if (this.chargeFx == null)
            {
                gameObject1 = this.chargeFx;
            }
            else
            {
                Transform transform1 = this.chargeFx.transform;
                if (transform1 != null)
                {
                    global::WebPort.Raw.SetParent(transform1, null);
                    this.Invoke("SpawnEnemy", 1.0f);
                    return true;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C9D10 VA: 0x1804C9D10
    public void SpawnEnemy()
    {
        object obj5;
        if (this.explodeFx == null)
        {
            obj5 = this.explodeFx;
        }
        else
        {
            this.explodeFx.SetActive(true);
            if (this.explodeFx == null)
            {
                obj5 = this.explodeFx;
            }
            else
            {
                Transform transform1 = this.explodeFx.transform;
                if (transform1 != null)
                {
                    global::WebPort.Raw.SetParent(transform1, null);
                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                    if (this.enemyData == null)
                    {
                        obj5 = this.enemyData;
                    }
                    else
                    {
                        EnemyManager enemyManager1 = EnemyManager.Instance;
                        EEnemy eEnemy1 = this.enemyData.enemyName;
                        Transform transform2 = this.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector31 = transform2.position;
                            if (enemyManager1 == null)
                            {
                                float real1 = vector31.z;
                                float real2 = vector31.y;
                                float real3 = vector31.x;
                            }
                            else
                            {
                                object obj15;
                                float real4 = vector31.z;
                                float real5 = this.sizeMultiplier;
                                float real6 = vector31.z;
                                float real7 = vector31.y;
                                float real8 = vector31.x;
                                float real9 = vector31.x;
                                float real10 = vector31.y;
                                Enemy enemy1 = enemyManager1.SpawnBoss(eEnemy1, 0, EEnemyFlag.Boss, new Vector3 { x = real8, y = real7, z = real6 }, real5);
                                this.myEnemy = enemy1;
                                if (this.myEnemy == null)
                                {
                                    obj15 = this.myEnemy;
                                }
                                else
                                {
                                    this.myEnemy.teleportTime = 0.25f;
                                    if (this.myEnemy == null)
                                    {
                                        obj15 = this.myEnemy;
                                        obj5 = this.myEnemy;
                                    }
                                    else
                                    {
                                        this.myEnemy.SetSwarmMultiplierHp(100.0f);
                                        if (this.myEnemy == null)
                                        {
                                            obj5 = this.myEnemy;
                                        }
                                        else
                                        {
                                            float real11 = this.speedMultiplier;
                                            this.myEnemy.speedMultiplier = real11;
                                            if (this.myEnemy == null)
                                            {
                                                obj15 = this.myEnemy;
                                                obj5 = this.myEnemy;
                                            }
                                            else
                                            {
                                                this.myEnemy.__field_extraKnockbackRes = 3.0f;
                                                GameObject gameObject1 = this.gameObject;
                                                if (gameObject1 != null)
                                                {
                                                    gameObject1.SetActive(false); return;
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
    // RVA: 0x4C9750 VA: 0x1804C9750 Slot: 5
    public override string GetInteractString()
    {
        if (this.interactString == null)
        {
            throw new NullReferenceException();
        }
        return this.interactString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C9EC0 VA: 0x1804C9EC0
    public InteractableDesertGrave() : base()
    {
        this.speedMultiplier = 1.0f;
        this.sizeMultiplier = 1.0f;
        this.showOutline = true;
        {} return;
    }
}
