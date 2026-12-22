using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4994

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class TargetOfInterestUi : MonoBehaviour
{
    public List<TargetOfInterestPrefab> prefabs; // 0x20
    [global::System.NonSerialized] public HashSet<Enemy> activeTargets; // 0x28
    [global::System.NonSerialized] public List<Enemy> queuedTargets; // 0x30
    [global::System.NonSerialized] public Queue<Enemy> addTargetQueue; // 0x38
    // RVA: 0x544330 VA: 0x180544330
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_TargetOfInterestSpawn;
        Action<Enemy> action12 = new Action<Enemy>(this.OnTargetOfInterestSpawned);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<Enemy> action13 = delegate1 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_TargetOfInterestSpawn = action13;
            Action<Enemy> action14 = delegate1 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_TargetOfInterestSpawn = null;
        }
        Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<Enemy> action17 = delegate2 as Action<Enemy>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action17;
            Action<Enemy> action18 = delegate2 as Action<Enemy>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager1 = EnemyManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(enemyManager1 != null))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager2 = EnemyManager.Instance;
        if (enemyManager2 != null)
        {
            if (EnemyManager.Instance.enemies == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            EnemyManager enemyManager3 = EnemyManager.Instance;
            if (enemyManager3 != null)
            {
                if (enemyManager3.enemies == null)
                {
                    var obj18 = enemyManager3.enemies;
                }
                else
                {
                    Dictionary<uint, Enemy>.ValueCollection dictionary21 = enemyManager3.enemies.Values;
                    if (dictionary21 != null)
                    {
                        Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary22 = dictionary21.GetEnumerator();
                        Dictionary<uint, Enemy>.ValueCollection.Enumerator dictionary23 = dictionary22;
                        ;
                        long num1 = 0;
                        object obj23 = null;
                        try
                        {
                            while (true)
                            {
                                if (!(dictionary23.MoveNext()))
                                {
                                    break;
                                }
                                if (dictionary23.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                if (dictionary23.Current.IsBoss())
                                {
                                    this.OnTargetOfInterestSpawned(dictionary23.Current);
                                }
                            }
                        }
                        catch (System.Exception __ex)
                        {
                            ;
                            throw;
                        }
                        dictionary23.Dispose();
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_18054470a:
        throw new NullReferenceException();
    }
    // RVA: 0x544870 VA: 0x180544870
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy> action11 = Enemy.A_TargetOfInterestSpawn;
        Action<Enemy> action12 = new Action<Enemy>(this.OnTargetOfInterestSpawned);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Enemy> action13 = delegate1 as Action<Enemy>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_TargetOfInterestSpawn = action13;
            Action<Enemy> action14 = delegate1 as Action<Enemy>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_TargetOfInterestSpawn = null;
        }
        Action<Enemy> action15 = Enemy.A_EnemyReleasedFromPool;
        Action<Enemy> action16 = new Action<Enemy>(this.OnEnemyReleasedFromPool);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<Enemy> action17 = delegate2 as Action<Enemy>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_EnemyReleasedFromPool = action17;
            Action<Enemy> action18 = delegate2 as Action<Enemy>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_EnemyReleasedFromPool = null;
        }
    }
    // RVA: 0x544B90 VA: 0x180544B90
    public void OnTargetOfInterestSpawned(Enemy enemy)
    {
        if (this.addTargetQueue == null)
        {
            throw new NullReferenceException();
        }
        this.addTargetQueue.Enqueue(enemy); return;
    }
    // RVA: 0x544DA0 VA: 0x180544DA0
    public void Update()
    {
        if (UiManager.Instance.cinematicBars.topBar.gameObject.activeSelf) return;
        while (this.addTargetQueue.Count > 0)
        {
            Enemy enemy = this.addTargetQueue.Dequeue();
            if (this.activeTargets.Count >= this.prefabs.Count)
            {
                this.queuedTargets.Add(enemy);
            }
            else
            {
                this.activeTargets.Add(enemy);
                this.RefreshPrefabs();
            }
        }
    }
    // RVA: 0x544750 VA: 0x180544750
    public void DequeueEnemies(Enemy enemy)
    {
        object obj3;
        if (this.activeTargets == null)
        {
            obj3 = this.activeTargets;
        }
        else if (this.prefabs == null)
        {
            var obj4 = this.prefabs;
            obj3 = this.activeTargets;
        }
        else
        {
            int num1 = global::WebPort.Raw.L(this.prefabs)._size;
            if (!(this.activeTargets.Count >= num1))
            {
                bool flag1 = this.activeTargets.Add(enemy);
                this.RefreshPrefabs(); return;
            }
            else if (this.queuedTargets == null)
            {
                obj3 = this.queuedTargets;
            }
            else
            {
                object obj5 = null;
                object[] objectArray1 = global::WebPort.Raw.L(this.queuedTargets)._items;
                global::WebPort.Raw.L(this.queuedTargets)._version += 1;
                if (objectArray1 == null)
                {
                    obj3 = this.queuedTargets;
                }
                else
                {
                    int num2 = global::WebPort.Raw.L(this.queuedTargets)._size;
                    long num3 = unchecked((long)(int)(num2));
                    if (unchecked((uint)(unchecked((int)(num3)))) < unchecked((uint)(global::WebPort.Raw.L(this.queuedTargets)._items.Length)))
                    {
                        global::WebPort.Raw.L(this.queuedTargets)._size = unchecked((int)(num3)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(global::WebPort.Raw.L(this.queuedTargets)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[num3] = enemy;
                        return;
                    }
                    this.queuedTargets.Add(enemy); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x544AA0 VA: 0x180544AA0
    public void OnEnemyReleasedFromPool(Enemy enemy)
    {
        object obj5;
        if (this.queuedTargets == null)
        {
            obj5 = this.queuedTargets;
        }
        else
        {
            if (this.queuedTargets.Contains(enemy))
            {
                goto L_180544b6f;
            }
            int num1 = 0;
            L_180544b33:
            if (this.activeTargets == null)
            {
                obj5 = this.activeTargets;
            }
            else
            {
                if (this.activeTargets.Contains(enemy))
                {
                    goto L_180544b71;
                }
                if (unchecked((sbyte)(num1)) == 0)
                {
                    goto L_180544b73;
                }
                L_180544b6e:
                this.RefreshPrefabs();
                L_180544b73:
                return;
                L_180544b71:
                if (this.activeTargets == null)
                {
                    obj5 = this.activeTargets;
                }
                else
                {
                    bool flag3 = this.activeTargets.Remove(enemy);
                    goto L_180544b6e;
                }
            }
            goto L_180544b70;
            L_180544b6f:
            if (this.queuedTargets == null)
            {
                obj5 = this.queuedTargets;
            }
            else
            {
                bool flag4 = this.queuedTargets.Remove(enemy);
                num1 = 1;
                goto L_180544b33;
            }
            L_180544b70: ;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x544BF0 VA: 0x180544BF0
    public void RefreshPrefabs()
    {
        object obj7;
        if (this.activeTargets != null)
        {
            goto L_180544d95;
        }
        object obj5 = this.activeTargets;
        L_180544d94:
        throw new NullReferenceException();
        L_180544d95:
        HashSet<Enemy> hashSet11 = this.activeTargets;
        while (true)
        {
            if (this.prefabs == null)
            {
                obj7 = this.prefabs;
                break;
            }
            int num1 = global::WebPort.Raw.L(this.prefabs)._size;
            if (hashSet11.Count >= num1)
            {
                goto L_180544d01;
            }
            if (this.queuedTargets == null)
            {
                obj7 = this.queuedTargets;
                break;
            }
            if (global::WebPort.Raw.L(this.queuedTargets)._size <= 0)
            {
                var obj8 = this.queuedTargets;
                goto L_180544d01;
            }
            HashSet<Enemy> hashSet12 = this.activeTargets;
            Enemy enemy1 = this.queuedTargets[0];
            if (hashSet12 == null)
            {
                break;
            }
            bool flag1 = hashSet12.Add(enemy1);
            if (this.queuedTargets == null)
            {
                obj5 = this.queuedTargets;
                break;
            }
            this.queuedTargets.RemoveAt(0);
            if (this.activeTargets == null)
            {
                goto L_180544cfc;
            }
            hashSet11 = this.activeTargets;
        }
        throw new NullReferenceException();
        L_180544cfc:
        throw new NullReferenceException();
        L_180544d01:
        if (this.prefabs == null)
        {
            throw new NullReferenceException();
        }
        int num2 = 0;
        while (true)
        {
            Enemy enemy3;
            TargetOfInterestPrefab targetOfInterestPrefab2;
            if (num2 >= global::WebPort.Raw.L(this.prefabs)._size)
            {
                return;
            }
            if (this.activeTargets == null)
            {
                obj7 = this.activeTargets;
                break;
            }
            if (this.prefabs == null)
            {
                obj7 = this.activeTargets;
                obj5 = this.prefabs;
                break;
            }
            object obj11 = null;
            if (num2 < this.activeTargets.Count)
            {
                TargetOfInterestPrefab targetOfInterestPrefab1 = this.prefabs[num2];
                Enemy enemy2 = Enumerable.ElementAt<Enemy>(this.activeTargets, num2);
                if (targetOfInterestPrefab1 == null)
                {
                    break;
                }
                enemy3 = enemy2;
                targetOfInterestPrefab2 = targetOfInterestPrefab1;
            }
            else
            {
                TargetOfInterestPrefab targetOfInterestPrefab3 = this.prefabs[num2];
                if (targetOfInterestPrefab3 == null)
                {
                    break;
                }
                enemy3 = null;
                targetOfInterestPrefab2 = targetOfInterestPrefab3;
            }
            targetOfInterestPrefab2.SetEnemy(enemy3);
            if (this.prefabs == null)
            {
                obj7 = this.prefabs;
                break;
            }
            num2 += 1;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x544F90 VA: 0x180544F90
    public TargetOfInterestUi() : base()
    {
        HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
        this.activeTargets = hashSet11;
        List<Enemy> list11 = new List<Enemy>();
        this.queuedTargets = list11;
        Queue<Enemy> queue11 = new Queue<Enemy>();
        this.addTargetQueue = queue11;
        {} return;
    }
}
