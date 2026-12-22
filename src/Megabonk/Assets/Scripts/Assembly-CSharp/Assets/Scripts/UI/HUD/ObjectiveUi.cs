using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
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
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5441

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.HUD
{

    public partial class ObjectiveUi : MonoBehaviour
    {
        public GameObject objectivePrefab; // 0x20
        [global::System.NonSerialized] public ObjectivePrefabUi currentObjective; // 0x28
        public AudioSource a_new; // 0x30
        public AudioSource a_complete; // 0x38
        public LocalizedString findBoss; // 0x40
        public LocalizedString defeatBoss; // 0x48
        public LocalizedString defeatBossFinal; // 0x50
        public LocalizedString survive; // 0x58
        public LocalizedString enterPortal; // 0x60
        public LocalizedString graveyardCryptEscape; // 0x68
        public LocalizedString graveyardCryptKeys; // 0x70
        public LocalizedString graveyardFindCrypt; // 0x78
        // RVA: 0x3E75E0 VA: 0x1803E75E0
        public void Awake()
        {
            Action action1 = InteractableBossSpawner.A_BossSpawned;
            Action action2 = new Action(this.OnBossSpawned);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnBossDefeated);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<bool> action13 = delegate2 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate2 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Action action4 = EnemyManager.A_StageBossDied;
            Action action5 = new Action(this.OnStageBossDied);
            Delegate delegate3 = Delegate.Combine(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                EnemyManager.A_StageBossDied = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                EnemyManager.A_StageBossDied = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(this.OnItemAdded);
            Delegate delegate4 = Delegate.Combine(action15, action16);
            if (delegate4 != null)
            {
                Action<EItem> action17 = delegate4 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate4 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
        }
        // RVA: 0x3E7C30 VA: 0x1803E7C30
        public void OnDestroy()
        {
            Action action1 = InteractableBossSpawner.A_BossSpawned;
            Action action2 = new Action(this.OnBossSpawned);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnBossDefeated);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<bool> action13 = delegate2 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate2 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            Action action4 = EnemyManager.A_StageBossDied;
            Action action5 = new Action(this.OnStageBossDied);
            Delegate delegate3 = Delegate.Remove(action4, action5);
            if (delegate3 != null)
            {
                Action action6 = delegate3 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                EnemyManager.A_StageBossDied = action6;
                Action action7 = delegate3 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                EnemyManager.A_StageBossDied = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(this.OnItemAdded);
            Delegate delegate4 = Delegate.Remove(action15, action16);
            if (delegate4 != null)
            {
                Action<EItem> action17 = delegate4 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate4 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
        }
        // RVA: 0x3E82B0 VA: 0x1803E82B0
        public void Start()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                this.Invoke("FinalBossObjective", 0.5f); return;
            }
            else
            {
                this.Invoke("FirstObjective", 4.0f); return;
            }
        }
        // RVA: 0x3E7AE0 VA: 0x1803E7AE0
        public void FirstObjective()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.__field_currentMap == null)
            {
                throw new NullReferenceException();
            }
            if ((MapController.__field_currentMap).eMap == EMap.Graveyard)
            {
                this.AddObjective(this.graveyardCryptEscape, true, EObjective.Generic);
                return;
            }
            this.AddObjective(this.findBoss, true, EObjective.Generic);
        }
        // RVA: 0x3E7BA0 VA: 0x1803E7BA0
        public void GraveyardKeys()
        {
            this.AddObjective(this.graveyardCryptKeys, true, EObjective.CryptKeys);
        }
        // RVA: 0x3E7AB0 VA: 0x1803E7AB0
        public void FinalBossObjective()
        {
            this.AddObjective(this.defeatBossFinal, true, EObjective.Generic);
        }
        // RVA: 0x3E7420 VA: 0x1803E7420
        public void AddObjective(LocalizedString localizedString, bool canComplete, EObjective eObjective = (EObjective)0)
        {
            this.CancelInvoke("FirstObjective");
            ObjectivePrefabUi objectivePrefabUi1 = this.currentObjective;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (objectivePrefabUi1 != null)
            {
                object obj2;
                if (this.currentObjective == null)
                {
                    throw new NullReferenceException();
                }
                this.currentObjective.Complete();
                if (this.a_complete == null)
                {
                    throw new NullReferenceException();
                }
                this.a_complete.Play();
            }
            ObjectiveUi._AnimateObjective_d__20 obj3 = (global::Assets.Scripts.UI.HUD.ObjectiveUi._AnimateObjective_d__20)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.UI.HUD.ObjectiveUi._AnimateObjective_d__20));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            obj3.objective = localizedString;
            obj3.canComplete = canComplete;
            obj3.eObjective = eObjective;
            ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)); return;
        }
        // RVA: 0x3E7A10 VA: 0x1803E7A10
        public void CompleteCurrentObjective()
        {
            object obj4;
            ObjectivePrefabUi objectivePrefabUi1 = this.currentObjective;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(objectivePrefabUi1 != null))
            {
                return;
            }
            if (this.currentObjective == null)
            {
                obj4 = this.currentObjective;
            }
            else
            {
                this.currentObjective.Complete();
                if (this.a_complete == null)
                {
                    obj4 = this.a_complete;
                }
                else
                {
                    this.a_complete.Play();
                    this.currentObjective = null;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E7550 VA: 0x1803E7550
        public IEnumerator AnimateObjective(LocalizedString objective, bool canComplete, EObjective eObjective)
        {
            ObjectiveUi._AnimateObjective_d__20 obj1 = (global::Assets.Scripts.UI.HUD.ObjectiveUi._AnimateObjective_d__20)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.UI.HUD.ObjectiveUi._AnimateObjective_d__20));
            obj1.__1__state = 0;
            obj1.__4__this = this;
            obj1.objective = objective;
            obj1.canComplete = canComplete;
            obj1.eObjective = eObjective;
            return obj1;
        }
        // RVA: 0x3E7C00 VA: 0x1803E7C00
        public void OnBossSpawned()
        {
            this.AddObjective(this.defeatBoss, true, EObjective.Generic);
        }
        // RVA: 0x3E7BD0 VA: 0x1803E7BD0
        public void OnBossDefeated(bool isOpeningPortal) => this.AddObjective(isOpeningPortal ? this.enterPortal : this.survive, isOpeningPortal, EObjective.Generic);
        // RVA: 0x3E8190 VA: 0x1803E8190
        public void OnStageBossDied()
        {
            object obj4;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!MapController.isFinalBossStage)
            {
                return;
            }
            ObjectivePrefabUi objectivePrefabUi1 = this.currentObjective;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(objectivePrefabUi1 != null))
            {
                return;
            }
            if (this.currentObjective == null)
            {
                obj4 = this.currentObjective;
            }
            else
            {
                this.currentObjective.Complete();
                if (this.a_complete == null)
                {
                    obj4 = this.a_complete;
                }
                else
                {
                    this.a_complete.Play();
                    this.currentObjective = null;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E8060 VA: 0x1803E8060
        public void OnItemAdded(EItem eItem)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 != null)
            {
                if ((MapController.__field_currentMap).eMap != EMap.Graveyard)
                {
                    return;
                }
                if (eItem != EItem.CryptKey)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj5;
                    if (myPlayer1.inventory == null)
                    {
                        obj5 = myPlayer1.inventory;
                    }
                    else
                    {
                        ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            obj5 = myPlayer1.inventory;
                        }
                        else
                        {
                            int num1 = itemInventory1.GetAmount(EItem.CryptKey);
                            if (num1 != 4)
                            {
                                return;
                            }
                            this.AddObjective(this.graveyardFindCrypt, true, EObjective.Generic);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public ObjectiveUi() : base()
        {
            {} return;
        }

        // iterator state machine for AnimateObjective (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _AnimateObjective_d__20 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public ObjectiveUi __4__this; // 0x20
            public LocalizedString objective; // 0x28
            public bool canComplete; // 0x30
            public EObjective eObjective; // 0x34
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
            public _AnimateObjective_d__20(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x3F3560 VA: 0x1803F3560 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    this.__2__current = new WaitForSeconds(1f);
                    this.__1__state = 1;
                    return true;
                }
                if (state != 1) return false;
                this.__1__state = -1;
                GameObject prefab = this.__4__this.objectivePrefab;
                GameObject instance = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent);
                this.__4__this.currentObjective = instance.GetComponent<ObjectivePrefabUi>();
                this.__4__this.currentObjective.Set(this.objective, this.canComplete, this.eObjective);
                this.__4__this.a_new.Play();
                return false;
            }
            // RVA: 0x3F3750 VA: 0x1803F3750 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
