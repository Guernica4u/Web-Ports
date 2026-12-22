// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5692

using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public partial class OpenChest : MonoBehaviour
    {
        public EChest chestType; // 0x20
        [global::System.NonSerialized] public float delay; // 0x24
        [global::System.NonSerialized] public float readyForPickupTime; // 0x28
        [global::System.NonSerialized] public bool pickedup; // 0x2c
        public static Action A_Open; // static @0x0
        // RVA: 0x46B720 VA: 0x18046B720
        public void Awake()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.readyForPickupTime = MyTime.time + this.delay;
        }
        // RVA: 0x46B7F0 VA: 0x18046B7F0
        public void OnTriggerStay(Collider other)
        {
            unsafe
            {
                object obj5;
                if (this.pickedup)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                if (((real1) > (this.readyForPickupTime)) == false)
                {
                    return;
                }
                if (other != null)
                {
                    goto L_18046b9e5;
                }
                L_18046b9e4:
                throw new NullReferenceException();
                L_18046b9e5:
                GameObject gameObject1 = other.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = gameObject1.layer;
                int num2 = LayerMask.NameToLayer("Player");
                if (num1 != num2)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.config.cfGameSettings.skip_chest_animation == 1)
                {
                    ChestUtility.OpenChestNoAnimation(this.chestType);
                }
                else
                {
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                    EEncounter eEncounter1 = ChestUtility.ChestTypeToEncounter(this.chestType);
                    if (encounterWindows1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    encounterWindows1.AddEncounter(eEncounter1);
                }
                GameObject gameObject2 = this.gameObject;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject2.SetActive(false);
                Action action1 = OpenChest.A_Open;
                if (action1 == null)
                {
                    return;
                }
                action1.Invoke();
                return;
            }
        }
        // RVA: 0x46B780 VA: 0x18046B780
        public bool CanPickup()
        {
            if (!this.pickedup)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                return (MyTime.time > this.readyForPickupTime) == true;
            }
            return false;
        }
        // RVA: 0x46B9F0 VA: 0x18046B9F0
        public OpenChest() : base()
        {
            this.delay = 0.6f;
            {} return;
        }
    }
}
