// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4760

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableCharacterFight : BaseInteractable
{
    public CharacterData character; // 0x58
    public EnemyData enemyData; // 0x60
    [global::System.NonSerialized] public bool done; // 0x68
    public LocalizedString interactString; // 0x70
    public GameObject chargeFx; // 0x78
    public GameObject explodeFx; // 0x80
    public Material enemyMat2; // 0x88
    public Enemy myEnemy; // 0x90
    // RVA: 0x4C6210 VA: 0x1804C6210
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
    // RVA: 0x4C6420 VA: 0x1804C6420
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
    // RVA: 0x4C6570 VA: 0x1804C6570
    public void OnEnemyDied(Enemy enemy, DamageContainer dc)
    {
        object obj6;
        Enemy enemy1 = this.myEnemy;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemy1 == enemy))
        {
            return;
        }
        if (this.character == null)
        {
            obj6 = this.character;
        }
        else
        {
            MyAchievement myAchievement1 = this.character.GetUnlockRequirement();
            if (myAchievement1 != null)
            {
                object obj10;
                string text1 = myAchievement1.internalName;
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                bool flag2 = MyAchievements.TryUnlock(text1);
                Material material1 = this.enemyMat2;
                if (!(material1 != null))
                {
                    return;
                }
                if (this.myEnemy == null)
                {
                    obj10 = this.myEnemy;
                }
                else if (this.myEnemy.renderer == null)
                {
                    obj10 = this.myEnemy;
                    obj6 = this.myEnemy.renderer;
                }
                else
                {
                    Material[] materialArray1 = (Material[])(this.myEnemy.renderer.sharedMaterials);
                    if (materialArray1 != null)
                    {
                        if (unchecked((uint)(materialArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (this.myEnemy == null)
                        {
                            obj6 = this.myEnemy;
                        }
                        else
                        {
                            Material material2 = materialArray1[0x0];
                            Renderer renderer1 = this.myEnemy.renderer;
                            Material[] materialArray2 = new Material[1];
                            if (materialArray2 != null)
                            {
                                if (material2 != null)
                                {
                                    Material material = material2 as Material;
                                    if (material == null)
                                    {
                                        throw new System.ArrayTypeMismatchException();
                                    }
                                }
                                if (unchecked((uint)(materialArray2.Length)) <= 0)
                                {
                                    throw new IndexOutOfRangeException();
                                }
                                materialArray2[0x0] = material2;
                                if (renderer1 != null)
                                {
                                    ((Renderer)(object)(renderer1)).materials = (Material[])(object)(materialArray2);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C6380 VA: 0x1804C6380 Slot: 4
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
    // RVA: 0x4C6740 VA: 0x1804C6740
    public void SpawnEnemy()
    {
        object obj20;
        if (this.explodeFx != null)
        {
            goto L_1804c6a8d;
        }
        var obj9 = this.explodeFx;
        L_1804c6a8c:
        throw new NullReferenceException();
        L_1804c6a8d:
        this.explodeFx.SetActive(true);
        if (this.explodeFx == null)
        {
            throw new NullReferenceException();
        }
        Transform transform1 = this.explodeFx.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        global::WebPort.Raw.SetParent(transform1, null);
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        if (this.enemyData == null)
        {
            throw new NullReferenceException();
        }
        EnemyManager enemyManager1 = EnemyManager.Instance;
        EEnemy eEnemy1 = this.enemyData.enemyName;
        Transform transform2 = this.transform;
        if (transform2 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform2.position;
        if (enemyManager1 == null)
        {
            throw new NullReferenceException();
        }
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
            throw new NullReferenceException();
        }
        this.myEnemy.teleportTime = 0.25f;
        if (this.character == null)
        {
            throw new NullReferenceException();
        }
        MyAchievement myAchievement1 = this.character.achievementRequirement;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (MyAchievements.IsUnlocked(myAchievement1))
        {
            goto L_1804c6a8f;
        }
        L_1804c693e:
        Material material1 = this.enemyMat2;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (material1 != null)
        {
            if (this.myEnemy == null)
            {
                throw new NullReferenceException();
            }
            if (this.myEnemy.renderer == null)
            {
                throw new NullReferenceException();
            }
            Material material2 = (Material)(((Renderer)(object)(this.myEnemy.renderer)).sharedMaterial);
            Material material3 = this.enemyMat2;
            Material material4 = new Material(material3);
            if (this.myEnemy == null)
            {
                throw new NullReferenceException();
            }
            Renderer renderer1 = this.myEnemy.renderer;
            Material[] materialArray1 = new Material[2];
            if (materialArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (material2 != null)
            {
                goto L_1804c6a91;
            }
            L_1804c69f1:
            if (unchecked((uint)(materialArray1.Length)) <= 0)
            {
                throw new IndexOutOfRangeException();
            }
            materialArray1[0x0] = material2;
            if (material4 != null)
            {
                Material material = material4 as Material;
                if (material == null)
                {
                    throw new System.ArrayTypeMismatchException();
                }
            }
            if (unchecked((uint)(materialArray1.Length)) <= 1)
            {
                throw new IndexOutOfRangeException();
            }
            materialArray1[0x1] = material4;
            if (renderer1 == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(renderer1)).materials = (Material[])(object)(materialArray1);
            goto L_1804c6a92;
            L_1804c6a91:
            Material material5 = material2 as Material;
            if (material5 == null)
            {
                throw new System.ArrayTypeMismatchException();
            }
            goto L_1804c69f1;
            L_1804c6a92: ;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
        goto L_1804c6a90;
        L_1804c6a8f:
        if (this.myEnemy == null)
        {
            throw new NullReferenceException();
        }
        this.myEnemy.SetSwarmMultiplierHp(1.5f);
        goto L_1804c693e;
        L_1804c6a90: ;
    }
    // RVA: 0x4C6360 VA: 0x1804C6360 Slot: 5
    public override string GetInteractString()
    {
        if (this.interactString == null)
        {
            throw new NullReferenceException();
        }
        return this.interactString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableCharacterFight() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
