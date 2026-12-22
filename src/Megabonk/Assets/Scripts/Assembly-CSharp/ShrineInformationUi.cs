using System.Collections;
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
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4944

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ShrineInformationUi : MonoBehaviour
{
    public Transform parent; // 0x20
    public GameObject prefab; // 0x28
    [global::System.NonSerialized] public List<ShrineInformationPrefab> entries; // 0x30
    [global::System.NonSerialized] public int ticksUntilInit; // 0x38
    // RVA: 0x526390 VA: 0x180526390
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnMapGenerated);
        Delegate delegate2 = Delegate.Combine(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
        Action<string> action11 = InteractablesStatus.A_InteractableUsed;
        Action<string> action12 = new Action<string>(this.OnInteractableStatusUpdate);
        Delegate delegate3 = Delegate.Combine(action11, action12);
        if (delegate3 != null)
        {
            Action<string> action13 = delegate3 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractablesStatus.A_InteractableUsed = action13;
            Action<string> action14 = delegate3 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractablesStatus.A_InteractableUsed = null;
        }
        Action<string> action15 = InteractablesStatus.A_InteractableSpawned;
        Action<string> action16 = new Action<string>(this.OnInteractableSpawned);
        Delegate delegate4 = Delegate.Combine(action15, action16);
        if (delegate4 != null)
        {
            Action<string> action17 = delegate4 as Action<string>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            InteractablesStatus.A_InteractableSpawned = action17;
            Action<string> action18 = delegate4 as Action<string>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractablesStatus.A_InteractableSpawned = null;
        }
        Action action4 = GameManager.A_DungeonStarted;
        Action action5 = new Action(this.Refresh);
        Delegate delegate5 = Delegate.Combine(action4, action5);
        if (delegate5 != null)
        {
            Action action6 = delegate5 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonStarted = action6;
            Action action7 = delegate5 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonStarted = null;
        }
        Action action8 = GameManager.A_DungeonEnded;
        Action action9 = new Action(this.Refresh);
        Delegate delegate6 = Delegate.Combine(action8, action9);
        if (delegate6 != null)
        {
            Action action10 = delegate6 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action10;
            Action action19 = delegate6 as Action;
            if (action19 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x527120 VA: 0x180527120
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdate);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnMapGenerated);
        Delegate delegate2 = Delegate.Remove(action1, action2);
        if (delegate2 != null)
        {
            Action action = delegate2 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate2 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
        Action<string> action11 = InteractablesStatus.A_InteractableUsed;
        Action<string> action12 = new Action<string>(this.OnInteractableStatusUpdate);
        Delegate delegate3 = Delegate.Remove(action11, action12);
        if (delegate3 != null)
        {
            Action<string> action13 = delegate3 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractablesStatus.A_InteractableUsed = action13;
            Action<string> action14 = delegate3 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractablesStatus.A_InteractableUsed = null;
        }
        Action<string> action15 = InteractablesStatus.A_InteractableSpawned;
        Action<string> action16 = new Action<string>(this.OnInteractableSpawned);
        Delegate delegate4 = Delegate.Remove(action15, action16);
        if (delegate4 != null)
        {
            Action<string> action17 = delegate4 as Action<string>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            InteractablesStatus.A_InteractableSpawned = action17;
            Action<string> action18 = delegate4 as Action<string>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractablesStatus.A_InteractableSpawned = null;
        }
        Action action4 = GameManager.A_DungeonStarted;
        Action action5 = new Action(this.Refresh);
        Delegate delegate5 = Delegate.Remove(action4, action5);
        if (delegate5 != null)
        {
            Action action6 = delegate5 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonStarted = action6;
            Action action7 = delegate5 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonStarted = null;
        }
        Action action8 = GameManager.A_DungeonEnded;
        Action action9 = new Action(this.Refresh);
        Delegate delegate6 = Delegate.Remove(action8, action9);
        if (delegate6 != null)
        {
            Action action10 = delegate6 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action10;
            Action action19 = delegate6 as Action;
            if (action19 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x527910 VA: 0x180527910
    public void Start()
    {
        this.CheckVisible(); return;
    }
    // RVA: 0x527710 VA: 0x180527710
    public void OnInteractableSpawned(string debugName)
    {
        this.ticksUntilInit = 5;
    }
    // RVA: 0x526B20 VA: 0x180526B20
    public void FixedUpdate()
    {
        if (this.ticksUntilInit > 0)
        {
            this.ticksUntilInit--;
            if (this.ticksUntilInit != 0) return;
        }
        else if (this.ticksUntilInit < 0)
        {
            return;
        }
        this.ticksUntilInit = -1;
        this.Init();
    }
    // RVA: 0x527730 VA: 0x180527730
    public void OnMapGenerated()
    {
        this.CheckVisible();
        this.Refresh(); return;
    }
    // RVA: 0x526B40 VA: 0x180526B40
    public void Init()
    {
        if (this.entries != null)
        {
            foreach (ShrineInformationPrefab entry in this.entries)
            {
                UnityEngine.Object.Destroy(entry.gameObject);
            }
        }
        this.prefab.SetActive(true);
        this.entries = new List<ShrineInformationPrefab>();
        List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>> sorted =
            new List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>>(InteractablesStatus.interactablesByName);
        sorted.Sort(ShrineInformationUi.__c.__9._Init_b__10_0);
        foreach (KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> pair in sorted)
        {
            ShrineInformationPrefab info = UnityEngine.Object.Instantiate<GameObject>(this.prefab, this.prefab.transform.parent).GetComponent<ShrineInformationPrefab>();
            info.debugName = pair.Key;
            info.container = pair.Value;
            info.t_name.text = pair.Key;
            info.Refresh();
            this.entries.Add(info);
        }
        this.prefab.SetActive(false);
        this.Refresh();
        this.Invoke("Rebuild", 0.1f);
    }
    // RVA: 0x374320 VA: 0x180374320
    public void Rebuild()
    {
        Transform transform1 = this.transform;
        UiUtility.RebuildUi(transform1); return;
    }
    // RVA: 0x527720 VA: 0x180527720
    public void OnInteractableStatusUpdate(string name)
    {
        this.Refresh(); return;
    }
    // RVA: 0x5277B0 VA: 0x1805277B0
    public void Refresh()
    {
        ShrineInformationUi shrineInformationUi1 = this;
        if (this.parent == null)
        {
            Transform transform1 = this.parent;
        }
        else
        {
            GameObject gameObject1 = this.parent.gameObject;
            if (gameObject1 != null)
            {
                ShrineInformationUi shrineInformationUi2;
                if (!(gameObject1.activeSelf))
                {
                    return;
                }
                if (this.entries == null)
                {
                    return;
                }
                List<ShrineInformationPrefab>.Enumerator list11 = this.entries.GetEnumerator();
                List<ShrineInformationPrefab>.Enumerator list12 = list11;
                ;
                long num1 = 0;
                object obj9 = null;
                try
                {
                    while (true)
                    {
                        if (!(list12.MoveNext()))
                        {
                            break;
                        }
                        if (list12.Current == null)
                        {
                            throw new NullReferenceException();
                        }
                        list12.Current.Refresh();
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                    shrineInformationUi2 = shrineInformationUi1;
                }
                list12.Dispose();
                shrineInformationUi2 = this;
                Transform transform2 = shrineInformationUi2.transform;
                UiUtility.RebuildUi(transform2);
                return;
            }
        }
        throw new NullReferenceException();
        L_1805278fe:
        throw new NullReferenceException();
    }
    // RVA: 0x526980 VA: 0x180526980
    public void CheckVisible()
    {
        object obj4;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (saveManager1 == null)
        {
            return;
        }
        if (this.parent == null)
        {
            obj4 = this.parent;
        }
        else
        {
            GameObject gameObject1 = this.parent.gameObject;
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 != null)
            {
                object obj7;
                if (saveManager2.config == null)
                {
                    obj7 = saveManager2.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                    if (cfGameSettings1 == null)
                    {
                        obj7 = saveManager2.config;
                    }
                    else if (gameObject1 == null)
                    {
                        obj7 = saveManager2.config;
                    }
                    else
                    {
                        int num1 = saveManager2.config.cfGameSettings.debug_shrines;
                        gameObject1.SetActive((num1 == 1));
                        if (this.parent == null)
                        {
                            obj4 = this.parent;
                        }
                        else
                        {
                            GameObject gameObject2 = this.parent.gameObject;
                            if (gameObject2 != null)
                            {
                                if (!(gameObject2.activeSelf))
                                {
                                    return;
                                }
                                this.Refresh();
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x527750 VA: 0x180527750
    public void OnSettingUpdate(string name, object oldVal, object newVal)
    {
        if ((name) == ("debug_shrines"))
        {
            this.CheckVisible();
        }
    }
    // RVA: 0x527920 VA: 0x180527920
    public ShrineInformationUi() : base()
    {
        this.ticksUntilInit = 5;
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static ShrineInformationUi.__c __9; // static @0x0
        public static Comparison<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>> __9__10_0; // static @0x8
        // RVA: 0x52D130 VA: 0x18052D130
        static __c()
        {
            ShrineInformationUi.__c obj1 = new ShrineInformationUi.__c();
            ShrineInformationUi.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x52CF00 VA: 0x18052CF00
        public int _Init_b__10_0(KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> a, KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> b)
        {
            return string.Compare(a.Key, b.Key, StringComparison.Ordinal);
        }
    }
}
