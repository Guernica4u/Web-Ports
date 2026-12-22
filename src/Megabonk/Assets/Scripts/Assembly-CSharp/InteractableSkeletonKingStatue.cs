// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4778

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableSkeletonKingStatue : BaseInteractable
{
    public EnemyData enemyData; // 0x58
    public LocalizedString interactString; // 0x60
    public GameObject chargeFx; // 0x68
    public GameObject explodeFx; // 0x70
    [global::System.NonSerialized] public Enemy myEnemy; // 0x78
    [global::System.NonSerialized] public bool done; // 0x80
    // RVA: 0x4CF2F0 VA: 0x1804CF2F0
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
    // RVA: 0x4CF4E0 VA: 0x1804CF4E0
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
    // RVA: 0x4CF630 VA: 0x1804CF630
    public void OnEnemyDied(Enemy enemy, DamageContainer dc)
    {
        Enemy enemy1 = this.myEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (enemy1 != enemy)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag2 = MyAchievements.TryUnlock("a_graveyard");
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            MinimapCamera minimapCamera1 = myPlayer1.minimapCameraScript;
            Transform transform1 = this.transform;
            if (minimapCamera1 != null)
            {
                minimapCamera1.RemoveArrow(transform1);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CF440 VA: 0x1804CF440 Slot: 4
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
    // RVA: 0x4CF740 VA: 0x1804CF740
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
                                object obj16;
                                float real4 = vector31.z;
                                float real10 = 1.0f;
                                float real5 = vector31.z;
                                float real6 = vector31.y;
                                float real7 = vector31.x;
                                float real8 = vector31.x;
                                float real9 = vector31.y;
                                Enemy enemy1 = enemyManager1.SpawnBoss(eEnemy1, 0, EEnemyFlag.Boss, new Vector3 { x = real7, y = real6, z = real5 }, real10);
                                this.myEnemy = enemy1;
                                if (this.myEnemy == null)
                                {
                                    obj16 = this.myEnemy;
                                }
                                else
                                {
                                    this.myEnemy.teleportTime = 0.01f;
                                    if (this.myEnemy == null)
                                    {
                                        obj16 = this.myEnemy;
                                        obj5 = this.myEnemy;
                                    }
                                    else
                                    {
                                        this.myEnemy.SetSwarmMultiplierHp(65.0f);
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
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableSkeletonKingStatue() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
