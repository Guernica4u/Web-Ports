using System.Collections;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5589

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{

    public partial class PickupStackableList
    {
        [global::System.NonSerialized] public int maxObjects; // 0x10
        [global::System.NonSerialized] public EPickup ePickup; // 0x14
        public LinkedList<Pickup> pickupsList; // 0x18
        [global::System.NonSerialized] public int combineThreshold; // 0x20
        // RVA: 0x445780 VA: 0x180445780
        public PickupStackableList(int nMax, EPickup ePickup) : base()
        {
            LinkedList<Pickup> linkedList11 = new LinkedList<Pickup>();
            this.pickupsList = linkedList11;
            this.combineThreshold = 500;
            this.maxObjects = nMax;
            this.ePickup = ePickup;
        }
        // RVA: 0x4452F0 VA: 0x1804452F0
        public Pickup AddPickup(Vector3 pos)
        {
            if (this.pickupsList.Count >= this.maxObjects)
            {
                LinkedListNode<Pickup> first = this.pickupsList.First;
                LinkedListNode<Pickup> next = first.Next;
                if (next != null)
                {
                    next.Value.AddValue(first.Value);
                    this.pickupsList.Remove(first);
                    first.Value.linkedListNode = null;
                    PickupManager.Instance.DespawnPickup(first.Value);
                    if (next.Value.value >= this.combineThreshold)
                    {
                        this.pickupsList.Remove(next);
                        this.pickupsList.AddLast(next);
                    }
                }
            }
            GameObject gameObject = PickupManager.Instance.GetNewPickup(this.ePickup, pos);
            Pickup pickup = gameObject.GetComponent<Pickup>();
            pickup.linkedListNode = this.pickupsList.AddLast(pickup);
            return pickup;
        }
        // RVA: 0x445590 VA: 0x180445590
        public void CombineOldestObjects()
        {
            LinkedListNode<Pickup> first = this.pickupsList.First;
            LinkedListNode<Pickup> next = first.Next;
            if (next == null) return;
            next.Value.AddValue(first.Value);
            this.pickupsList.Remove(first);
            first.Value.linkedListNode = null;
            PickupManager.Instance.DespawnPickup(first.Value);
            if (next.Value.value < this.combineThreshold) return;
            this.pickupsList.Remove(next);
            this.pickupsList.AddLast(next);
        }
        // RVA: 0x445720 VA: 0x180445720
        public void RemovePickup(Pickup pickup)
        {
            if (this.pickupsList == null)
            {
                throw new NullReferenceException();
            }
            this.pickupsList.Remove(pickup); return;
        }
    }
}
