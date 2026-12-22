using System.Linq;
using TMPro;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5427

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.InGame.Levelup
{

    public partial class EncounterWindows : MonoBehaviour
    {
        public BaseEncounterWindow levelupScreen; // 0x20
        public BaseEncounterWindow genericEncounterWindow; // 0x28
        public BaseEncounterWindow chestWindow; // 0x30
        public BaseEncounterWindow itemPickWindow; // 0x38
        public BaseEncounterWindow microwaveWindow; // 0x40
        [global::System.NonSerialized] public BaseEncounterWindow activeEncounterWindow; // 0x48
        [global::System.NonSerialized] public Queue<EEncounter> rewardQueue; // 0x50
        [global::System.NonSerialized] public bool __field_encounterInProgress; // 0x58
        [global::System.NonSerialized] public bool closedEncounterThisFrame; // 0x59
        public static List<EEncounter> nextMapQueue; // static @0x0
        public static Action A_WindowOpened; // static @0x8
        public static Action A_WindowClosed; // static @0x10
        public int currentLevel; // 0x5c
        public bool encounterInProgress
        {
            // RVA: 0x3D2960 VA: 0x1803D2960
            get
            {
                return this.__field_encounterInProgress;
            }
            // RVA: 0x3E0D00 VA: 0x1803E0D00
            set
            {
                this.__field_encounterInProgress = value;
            }
        }
        // RVA: 0x3DF870 VA: 0x1803DF870
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelUp);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<PlayerInventory> action17 = delegate2 as Action<PlayerInventory>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action17;
                Action<PlayerInventory> action18 = delegate2 as Action<PlayerInventory>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            Action action1 = SpawnPlayerPortal.A_PortalClosed;
            Action action2 = new Action(this.OnPortalClosed);
            Delegate delegate3 = Delegate.Combine(action1, action2);
            if (delegate3 != null)
            {
                Action action = delegate3 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SpawnPlayerPortal.A_PortalClosed = action;
                Action action3 = delegate3 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SpawnPlayerPortal.A_PortalClosed = null;
            }
            Action action4 = GameManager.A_GameOver;
            Action action5 = new Action(this.OnGameOver);
            Delegate delegate4 = Delegate.Combine(action4, action5);
            if (delegate4 != null)
            {
                Action action6 = delegate4 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action6;
                Action action7 = delegate4 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
        }
        // RVA: 0x3DFDA0 VA: 0x1803DFDA0
        public void OnDestroy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action11 = PlayerXp.A_LevelUp;
            Action<int> action12 = new Action<int>(this.OnLevelUp);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<int> action13 = delegate1 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action13;
                Action<int> action14 = delegate1 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInitialized);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<PlayerInventory> action17 = delegate2 as Action<PlayerInventory>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action17;
                Action<PlayerInventory> action18 = delegate2 as Action<PlayerInventory>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            Action action1 = SpawnPlayerPortal.A_PortalClosed;
            Action action2 = new Action(this.OnPortalClosed);
            Delegate delegate3 = Delegate.Remove(action1, action2);
            if (delegate3 != null)
            {
                Action action = delegate3 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SpawnPlayerPortal.A_PortalClosed = action;
                Action action3 = delegate3 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SpawnPlayerPortal.A_PortalClosed = null;
            }
            Action action4 = GameManager.A_GameOver;
            Action action5 = new Action(this.OnGameOver);
            Delegate delegate4 = Delegate.Remove(action4, action5);
            if (delegate4 != null)
            {
                Action action6 = delegate4 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_GameOver = action6;
                Action action7 = delegate4 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_GameOver = null;
            }
        }
        // RVA: 0x3E01E0 VA: 0x1803E01E0
        public void OnGameOver()
        {
            if (this.rewardQueue == null)
            {
                var obj1 = this.rewardQueue;
            }
            else
            {
                this.rewardQueue.Clear();
                RuntimeHelpers.RunClassConstructor(typeof(EncounterWindows).TypeHandle);
                List<EEncounter> list11 = EncounterWindows.nextMapQueue;
                if (list11 != null)
                {
                    global::WebPort.Raw.L(list11)._version += 1;
                    global::WebPort.Raw.L(list11)._size = 0;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E04E0 VA: 0x1803E04E0
        public void OnPortalClosed()
        {
            if (!MapController.IsFirstStage())
                foreach (EEncounter e in EncounterWindows.nextMapQueue.ToList()) this.AddEncounter(e);
            EncounterWindows.nextMapQueue = new List<EEncounter>();
        }
        // RVA: 0x3E0960 VA: 0x1803E0960
        public bool QueueEncountersForNextMap()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            if (MyPlayer.Instance == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = MyPlayer.Instance.isTeleporting;
            return flag1;
        }
        // RVA: 0x3DFCB0 VA: 0x1803DFCB0
        public bool HasEncounter()
        {
            bool flag1 = this.__field_encounterInProgress;
            bool flag2;
            if (flag1)
            {
                flag2 = true;
            }
            else
            {
                bool flag3 = this.closedEncounterThisFrame;
                flag2 = flag3;
            }
            return flag2;
        }
        // RVA: 0x3DF700 VA: 0x1803DF700
        public void AddEncounter(EEncounter rewardWindowType)
        {
            if (MyPlayer.Instance != null && MyPlayer.Instance.isTeleporting) { EncounterWindows.nextMapQueue.Add(rewardWindowType); return; }
            this.rewardQueue.Enqueue(rewardWindowType);
            if (!this.__field_encounterInProgress) this.PopReward();
        }
        // RVA: 0x3E09D0 VA: 0x1803E09D0
        public void RewardFinished()
        {
            this.activeEncounterWindow.OnClose();
            this.activeEncounterWindow = null;
            this.__field_encounterInProgress = false;
            this.closedEncounterThisFrame = true;
            if (this.rewardQueue.Count > 0)
            {
                while (this.rewardQueue.Count > 1 && (int)this.rewardQueue.Peek() == 0 && this.IsPlayerMaxed()) this.rewardQueue.Dequeue();
                this.PopReward();
                return;
            }
            MyTime.Unpause();
            EncounterWindows.A_WindowClosed?.Invoke();
        }
        // RVA: 0x3E06D0 VA: 0x1803E06D0
        public void PopReward()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (myPlayer1 == null)
                {
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.IsDead())
                    {
                        return;
                    }
                    this.__field_encounterInProgress = true;
                    if (this.rewardQueue == null)
                    {
                        var obj5 = this.rewardQueue;
                    }
                    else
                    {
                        BaseEncounterWindow baseEncounterWindow1;
                        int num1 = (int)(this.rewardQueue.Dequeue());
                        if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) > 11)
                        {
                            baseEncounterWindow1 = this.genericEncounterWindow;
                        }
                        else
                        {
                            switch (unchecked((long)(int)(num1)))
                            {
                                case 0:
                                case 6:
                                case 7:
                                {
                                    baseEncounterWindow1 = this.levelupScreen;
                                    break;
                                }
                                case 1:
                                case 2:
                                case 8:
                                {
                                    baseEncounterWindow1 = this.genericEncounterWindow;
                                    break;
                                }
                                case 3:
                                case 4:
                                case 5:
                                case 10:
                                case 11:
                                {
                                    baseEncounterWindow1 = this.chestWindow;
                                    break;
                                }
                                case 9:
                                default:
                                {
                                    baseEncounterWindow1 = this.microwaveWindow;
                                    break;
                                }
                            }
                        }
                        this.activeEncounterWindow = baseEncounterWindow1;
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        MyTime.paused = true;
                        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                        Physics.simulationMode = SimulationMode.Script;
                        Action<bool> action11 = MyTime.A_Pause;
                        if (action11 != null)
                        {
                            action11.Invoke(true);
                        }
                        BaseEncounterWindow baseEncounterWindow2 = this.activeEncounterWindow;
                        baseEncounterWindow2?.Open((EEncounter)(unchecked((int)(unchecked((long)(int)(num1))))));
                        RuntimeHelpers.RunClassConstructor(typeof(EncounterWindows).TypeHandle);
                        Action action1 = EncounterWindows.A_WindowOpened;
                        if (action1 == null)
                        {
                            return;
                        }
                        action1.Invoke();
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3E0280 VA: 0x1803E0280
        public void OnInventoryInitialized(PlayerInventory inventory)
        {
            if (inventory != null)
            {
                if (inventory.playerXp == null)
                {
                    PlayerXp playerXp1 = inventory.playerXp;
                }
                else
                {
                    int num1 = inventory.playerXp.level;
                    this.currentLevel = num1;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DFD90 VA: 0x1803DFD90
        public void LateUpdate()
        {
            this.closedEncounterThisFrame = false;
        }
        // RVA: 0x3E0B40 VA: 0x1803E0B40
        public void Start()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                return;
            }
            if (MyPlayer.Instance.inventory == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (myPlayer2.inventory == null)
                {
                    var obj3 = myPlayer2.inventory;
                }
                else
                {
                    PlayerXp playerXp1 = myPlayer2.inventory.playerXp;
                    if (playerXp1 != null)
                    {
                        int num1 = playerXp1.level;
                        this.currentLevel = num1;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E02B0 VA: 0x1803E02B0
        public void OnLevelUp(int level)
        {
            if (this.IsPlayerMaxed())
            {
                this.currentLevel = level;
                return;
            }
            int num1 = this.currentLevel;
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj8;
                if (saveManager1.config == null)
                {
                    obj8 = saveManager1.config;
                }
                else
                {
                    CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                    if (cfGameSettings1 != null)
                    {
                        if (saveManager1.config.cfGameSettings.auto_select_upgrades != 1)
                        {
                            goto L_1803e0425;
                        }
                        int num2 = this.currentLevel;
                        SaveManager saveManager2 = SaveManager.__field_Instance;
                        if (saveManager2 != null)
                        {
                            goto L_1803e0427;
                        }
                        goto L_1803e0428;
                        L_1803e0427:
                        if (saveManager2.config != null)
                        {
                            goto L_1803e0429;
                        }
                        obj8 = saveManager2.config;
                        goto L_1803e042a;
                        L_1803e0429:
                        CFGameSettings cfGameSettings2 = saveManager2.config.cfGameSettings;
                        if (cfGameSettings2 != null)
                        {
                            goto L_1803e042b;
                        }
                        obj8 = saveManager2.config;
                        goto L_1803e042c;
                        L_1803e042b:
                        object obj12 = (((float)(num2) >= saveManager2.config.cfGameSettings.auto_select_after_level) == true ? 1 : 0);
                        var obj13 = saveManager2.config;
                        float real1 = (float)(num2);
                        L_1803e0424:
                        if (!(level - num1 <= 0))
                        {
                            int num3 = level - num1;
                            object obj18 = obj12;
                            int num4 = 0;
                            while (true)
                            {
                                if (unchecked((sbyte)(obj18)) == 0)
                                {
                                    this.AddEncounter(EEncounter.Levelup);
                                }
                                else
                                {
                                    BaseEncounterWindow baseEncounterWindow1 = this.levelupScreen;
                                    BaseEncounterWindow baseEncounterWindow2 = this.activeEncounterWindow;
                                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                    if (!(baseEncounterWindow2 != baseEncounterWindow1))
                                    {
                                        this.AddEncounter(EEncounter.Levelup);
                                    }
                                    else
                                    {
                                        if (this.IsPlayerMaxed())
                                        {
                                            break;
                                        }
                                        UpgradePicker.AutoSelectUpgrade();
                                    }
                                }
                                if (!(num4 + 1 < num3))
                                {
                                    break;
                                }
                                num4 += 1;
                            }
                        }
                        this.currentLevel = level;
                        return;
                        L_1803e042c:
                        L_1803e042a:
                        L_1803e0428:
                        goto L_1803e0426;
                        L_1803e0425:
                        obj12 = 0;
                        goto L_1803e0424;
                        L_1803e0426: ;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DFCC0 VA: 0x1803DFCC0
        public bool IsPlayerMaxed()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.inventory == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                    if (weaponInventory1 == null)
                    {
                        obj2 = myPlayer1.inventory;
                    }
                    else
                    {
                        bool flag1 = weaponInventory1.IsMaxed();
                        if (flag1)
                        {
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                if (myPlayer2.inventory == null)
                                {
                                    obj2 = myPlayer2.inventory;
                                }
                                else
                                {
                                    TomeInventory tomeInventory1 = myPlayer2.inventory.tomeInventory;
                                    if (tomeInventory1 == null)
                                    {
                                        obj2 = myPlayer2.inventory;
                                    }
                                    else
                                    {
                                        return tomeInventory1.IsMaxed(); /* tail */
                                    }
                                }
                            }
                        }
                        else
                        {
                            return flag1;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E0C80 VA: 0x1803E0C80
        public EncounterWindows() : base()
        {
            Queue<EEncounter> queue11 = new Queue<EEncounter>();
            this.rewardQueue = queue11;
            {} return;
        }
        // RVA: 0x3E0BF0 VA: 0x1803E0BF0
        static EncounterWindows()
        {
            List<EEncounter> list11 = new List<EEncounter>();
            EncounterWindows.nextMapQueue = list11;
        }
    }
}
