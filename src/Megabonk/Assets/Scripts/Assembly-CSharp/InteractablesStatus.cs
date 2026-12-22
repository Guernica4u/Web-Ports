using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4940

using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

public static partial class InteractablesStatus
{
    public static Dictionary<string, InteractablesStatus.InteractableStatusContainer> interactablesByName; // static @0x0
    public static Action<string> A_InteractableUsed; // static @0x8
    public static Action<string> A_InteractableSpawned; // static @0x10
    // RVA: 0x51A4F0 VA: 0x18051A4F0
    public static void Init()
    {
        Action action1 = MapGenerationController.A_PreGeneration;
        Action action2 = new Action(InteractablesStatus.PreMapGeneration);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_PreGeneration = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_PreGeneration = null;
        }
        Action<string> action11 = BaseInteractable.A_DebugSpawn;
        Action<string> action12 = new Action<string>(InteractablesStatus.OnInteractableSpawn);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<string> action13 = delegate2 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            BaseInteractable.A_DebugSpawn = action13;
            Action<string> action14 = delegate2 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BaseInteractable.A_DebugSpawn = null;
        }
        Action<string> action15 = BaseInteractable.A_DebugDisable;
        Action<string> action16 = new Action<string>(InteractablesStatus.OnInteractableDisable);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<string> action17 = delegate3 as Action<string>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            BaseInteractable.A_DebugDisable = action17;
            Action<string> action18 = delegate3 as Action<string>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BaseInteractable.A_DebugDisable = null;
        }
        Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
        Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(InteractablesStatus.OnInteractableUse);
        Delegate delegate4 = Delegate.Combine(action21, action22);
        if (delegate4 != null)
        {
            Action<BaseInteractable, bool> action23 = delegate4 as Action<BaseInteractable, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            DetectInteractables.A_Interacted = action23;
            Action<BaseInteractable, bool> action24 = delegate4 as Action<BaseInteractable, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            DetectInteractables.A_Interacted = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
        Action<bool> action19 = ChargeShrine.A_Charged;
        Action<bool> action110 = new Action<bool>(InteractablesStatus.OnChargeShrineCharged);
        Delegate delegate5 = Delegate.Combine(action19, action110);
        if (delegate5 != null)
        {
            Action<bool> action111 = delegate5 as Action<bool>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            ChargeShrine.A_Charged = action111;
            Action<bool> action112 = delegate5 as Action<bool>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChargeShrine.A_Charged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
        Action<InteractableShadyGuy> action113 = InteractableShadyGuy.A_ShadyGuyDone;
        Action<InteractableShadyGuy> action114 = new Action<InteractableShadyGuy>(InteractablesStatus.OnShadyGuyUsed);
        Delegate delegate6 = Delegate.Combine(action113, action114);
        if (delegate6 != null)
        {
            Action<InteractableShadyGuy> action115 = delegate6 as Action<InteractableShadyGuy>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            InteractableShadyGuy.A_ShadyGuyDone = action115;
            Action<InteractableShadyGuy> action116 = delegate6 as Action<InteractableShadyGuy>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableShadyGuy.A_ShadyGuyDone = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        Action action4 = InteractableMicrowave.A_Exploded;
        Action action5 = new Action(InteractablesStatus.OnMicrowaveExplode);
        Delegate delegate7 = Delegate.Combine(action4, action5);
        if (delegate7 != null)
        {
            Action action6 = delegate7 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            InteractableMicrowave.A_Exploded = action6;
            Action action7 = delegate7 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableMicrowave.A_Exploded = null;
        }
        Action action8 = GameManager.A_DungeonEnded;
        Action action9 = new Action(InteractablesStatus.OnDungeonEnded);
        Delegate delegate8 = Delegate.Combine(action8, action9);
        if (delegate8 != null)
        {
            Action action10 = delegate8 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action10;
            Action action20 = delegate8 as Action;
            if (action20 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x519CD0 VA: 0x180519CD0
    public static void Cleanup()
    {
        Action action1 = MapGenerationController.A_PreGeneration;
        Action action2 = new Action(InteractablesStatus.PreMapGeneration);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_PreGeneration = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_PreGeneration = null;
        }
        Action<string> action11 = BaseInteractable.A_DebugSpawn;
        Action<string> action12 = new Action<string>(InteractablesStatus.OnInteractableSpawn);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<string> action13 = delegate2 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            BaseInteractable.A_DebugSpawn = action13;
            Action<string> action14 = delegate2 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BaseInteractable.A_DebugSpawn = null;
        }
        Action<string> action15 = BaseInteractable.A_DebugDisable;
        Action<string> action16 = new Action<string>(InteractablesStatus.OnInteractableDisable);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<string> action17 = delegate3 as Action<string>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            BaseInteractable.A_DebugDisable = action17;
            Action<string> action18 = delegate3 as Action<string>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            BaseInteractable.A_DebugDisable = null;
        }
        Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
        Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(InteractablesStatus.OnInteractableUse);
        Delegate delegate4 = Delegate.Remove(action21, action22);
        if (delegate4 != null)
        {
            Action<BaseInteractable, bool> action23 = delegate4 as Action<BaseInteractable, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            DetectInteractables.A_Interacted = action23;
            Action<BaseInteractable, bool> action24 = delegate4 as Action<BaseInteractable, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            DetectInteractables.A_Interacted = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
        Action<bool> action19 = ChargeShrine.A_Charged;
        Action<bool> action110 = new Action<bool>(InteractablesStatus.OnChargeShrineCharged);
        Delegate delegate5 = Delegate.Remove(action19, action110);
        if (delegate5 != null)
        {
            Action<bool> action111 = delegate5 as Action<bool>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            ChargeShrine.A_Charged = action111;
            Action<bool> action112 = delegate5 as Action<bool>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ChargeShrine.A_Charged = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
        Action<InteractableShadyGuy> action113 = InteractableShadyGuy.A_ShadyGuyDone;
        Action<InteractableShadyGuy> action114 = new Action<InteractableShadyGuy>(InteractablesStatus.OnShadyGuyUsed);
        Delegate delegate6 = Delegate.Remove(action113, action114);
        if (delegate6 != null)
        {
            Action<InteractableShadyGuy> action115 = delegate6 as Action<InteractableShadyGuy>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            InteractableShadyGuy.A_ShadyGuyDone = action115;
            Action<InteractableShadyGuy> action116 = delegate6 as Action<InteractableShadyGuy>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableShadyGuy.A_ShadyGuyDone = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        Action action4 = InteractableMicrowave.A_Exploded;
        Action action5 = new Action(InteractablesStatus.OnMicrowaveExplode);
        Delegate delegate7 = Delegate.Remove(action4, action5);
        if (delegate7 != null)
        {
            Action action6 = delegate7 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            InteractableMicrowave.A_Exploded = action6;
            Action action7 = delegate7 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            InteractableMicrowave.A_Exploded = null;
        }
        Action action8 = GameManager.A_DungeonEnded;
        Action action9 = new Action(InteractablesStatus.OnDungeonEnded);
        Delegate delegate8 = Delegate.Remove(action8, action9);
        if (delegate8 != null)
        {
            Action action10 = delegate8 as Action;
            if (action10 == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_DungeonEnded = action10;
            Action action20 = delegate8 as Action;
            if (action20 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_DungeonEnded = null;
        }
    }
    // RVA: 0x51B5E0 VA: 0x18051B5E0
    public static void PreMapGeneration()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
        Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
        if (dictionary21 == null)
        {
            throw new NullReferenceException();
        }
        dictionary21.Clear(); return;
    }
    // RVA: 0x51B030 VA: 0x18051B030
    public static void OnInteractableSpawn(string debugName)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
            if (dictionary21 != null)
            {
                goto L_18051b1bf;
            }
            L_18051b1be:
            throw new NullReferenceException();
            L_18051b1bf:
            if (!(dictionary21.ContainsKey(debugName)))
            {
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = (global::InteractablesStatus.InteractableStatusContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractablesStatus.InteractableStatusContainer));
                interactableStatusContainer1.debugName = debugName;
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary22[debugName] = interactableStatusContainer1;
            }
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary23 = InteractablesStatus.interactablesByName;
            if (dictionary23 == null)
            {
                throw new NullReferenceException();
            }
            InteractablesStatus.InteractableStatusContainer interactableStatusContainer2 = dictionary23[debugName];
            if (interactableStatusContainer2 == null)
            {
                throw new NullReferenceException();
            }
            interactableStatusContainer2.numTotal += 1;
            Action<string> action11 = InteractablesStatus.A_InteractableSpawned;
            if (action11 != null)
            {
                action11.Invoke(debugName);
            }
            return;
        }
    }
    // RVA: 0x51AF60 VA: 0x18051AF60
    public static void OnInteractableDisable(string debugName)
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
        Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
        if (dictionary21 != null)
        {
            if (!(dictionary21.ContainsKey(debugName)))
            {
                return;
            }
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
            if (dictionary22 != null)
            {
                InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = dictionary22[debugName];
                if (interactableStatusContainer1 != null)
                {
                    interactableStatusContainer1.numTotal -= 1;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51B1D0 VA: 0x18051B1D0
    public static void OnInteractableUse(BaseInteractable interactable, bool success)
    {
        unsafe
        {
            if (!(success))
            {
                return;
            }
            if (interactable != null)
            {
                Type type1 = interactable.GetType();
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type2 = Type.GetTypeFromHandle(typeof(InteractableMicrowave).TypeHandle);
                if (object.ReferenceEquals(type1, type2))
                {
                    var obj7 = typeof(InteractableMicrowave).TypeHandle;
                    return;
                }
                string text1 = interactable.GetDebugName();
                RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
                if (dictionary21 != null)
                {
                    if (!(dictionary21.ContainsKey(text1)))
                    {
                        return;
                    }
                    Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                    if (dictionary22 != null)
                    {
                        InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = dictionary22[text1];
                        if (interactableStatusContainer1 != null)
                        {
                            interactableStatusContainer1.numUsed += 1;
                            Action<string> action11 = InteractablesStatus.A_InteractableUsed;
                            if (action11 == null)
                            {
                                return;
                            }
                            action11.Invoke(text1);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x51AD10 VA: 0x18051AD10
    public static void OnChargeShrineCharged(bool whatever)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
            string text1 = ChargeShrine.debugName;
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(text1)))
                {
                    return;
                }
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                if (dictionary22 != null)
                {
                    InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = dictionary22[text1];
                    if (interactableStatusContainer1 != null)
                    {
                        interactableStatusContainer1.numUsed += 1;
                        Action<string> action11 = InteractablesStatus.A_InteractableUsed;
                        if (action11 == null)
                        {
                            return;
                        }
                        action11.Invoke(text1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x51B4A0 VA: 0x18051B4A0
    public static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
            string text1 = InteractableShadyGuy.debugName;
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(text1)))
                {
                    return;
                }
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                if (dictionary22 != null)
                {
                    InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = dictionary22[text1];
                    if (interactableStatusContainer1 != null)
                    {
                        interactableStatusContainer1.numUsed += 1;
                        Action<string> action11 = InteractablesStatus.A_InteractableUsed;
                        if (action11 == null)
                        {
                            return;
                        }
                        action11.Invoke(text1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x51B360 VA: 0x18051B360
    public static void OnMicrowaveExplode()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            string text1 = InteractableMicrowave.debugName;
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(text1)))
                {
                    return;
                }
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                if (dictionary22 != null)
                {
                    InteractablesStatus.InteractableStatusContainer interactableStatusContainer1 = dictionary22[text1];
                    if (interactableStatusContainer1 != null)
                    {
                        interactableStatusContainer1.numUsed += 1;
                        Action<string> action11 = InteractablesStatus.A_InteractableUsed;
                        if (action11 == null)
                        {
                            return;
                        }
                        action11.Invoke(text1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x51AE50 VA: 0x18051AE50
    public static void OnDungeonEnded()
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
        Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
        RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
        if (dictionary21 != null)
        {
            bool flag1 = dictionary21.Remove(InteractableChest.debugNameCrypt);
            Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
            RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
            if (dictionary22 != null)
            {
                dictionary22.Remove(InteractablePot.debugNameCrypt); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x51B650 VA: 0x18051B650
    public static void PrintAll()
    {
        foreach (KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> pair in InteractablesStatus.interactablesByName)
        {
            Debug.Log(pair.Key + "- " + pair.Value.numTotal.ToString());
        }
    }
    // RVA: 0x51B800 VA: 0x18051B800
    static InteractablesStatus()
    {
        Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = new Dictionary<string, InteractablesStatus.InteractableStatusContainer>();
        InteractablesStatus.interactablesByName = dictionary21;
    }

    public partial class InteractableStatusContainer
    {
        public int numTotal; // 0x10
        public int numUsed; // 0x14
        public string debugName; // 0x18
        // RVA: 0x519C90 VA: 0x180519C90
        public InteractableStatusContainer(string debugName) : base()
        {
            this.debugName = debugName;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0
        public bool DisplayInDebug()
        {
            return true;
        }
        // RVA: 0x519C80 VA: 0x180519C80
        public bool IsDone()
        {
            int num1 = this.numTotal;
            return this.numUsed >= num1;
        }
    }
}
