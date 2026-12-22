// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5597

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{

    public partial class ItemSuckyHoof : ItemBase
    {
        [global::System.NonSerialized] public float range; // 0x30
        [global::System.NonSerialized] public float interval; // 0x34
        [global::System.NonSerialized] public float nextSuckTime; // 0x38
        // RVA: 0x444970 VA: 0x180444970 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.interval = 15.0f / (float)(this.amount);
            this.range = (float)(this.amount) * 50.0f + 100.0f;
        }
        // RVA: 0x4449B0 VA: 0x1804449B0 Slot: 7
        public override void Tick()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.nextSuckTime > MyTime.time) == true)
            {
                float real1 = this.nextSuckTime;
            }
            else
            {
                this.nextSuckTime = MyTime.time + this.interval;
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                if (EffectManager.Instance != null)
                {
                    goto L_180444ca5;
                }
                var obj9 = EffectManager.Instance;
                L_180444ca4:
                throw new NullReferenceException();
                L_180444ca5:
                EffectManager.Instance.MagnetEffect();
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = myPlayer1.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector31 = transform1.position;
                float real2 = vector31.z;
                float real3 = vector31.y;
                float real4 = vector31.x;
                float real5 = vector31.x;
                float real6 = vector31.y;
                float real7 = this.range;
                RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
                if (PickupManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = ((int)(PickupManager.Instance.whatIsPickups));
                RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                Collider[] colliderArray1 = Physics.OverlapSphere(new Vector3 { x = real5, y = real6, z = real2 }, real7, num1);
                if (colliderArray1 == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = 0;
                Collider[] colliderArray2 = colliderArray1;
                while (!(num2 >= colliderArray2.Length))
                {
                    if (unchecked((uint)(num2)) >= unchecked((uint)(colliderArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    Collider collider1 = colliderArray2[unchecked((long)(int)(num2))];
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (collider1 == null)
                    {
                        num2 += 1;
                    }
                    else
                    {
                        if (collider1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Pickup pickup1 = collider1.GetComponent<Pickup>();
                        if (pickup1 == null)
                        {
                            num2 += 1;
                        }
                        else
                        {
                            if (pickup1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (pickup1.ePickup != EPickup.Xp)
                            {
                                num2 += 1;
                            }
                            else
                            {
                                MyPlayer myPlayer2 = MyPlayer.Instance;
                                if (myPlayer2 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Transform transform2 = myPlayer2.transform;
                                pickup1.StartFollowingPlayer(transform2);
                                num2 += 1;
                            }
                        }
                    }
                }
            }
            return;
            L_180444c9e:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x444CB0 VA: 0x180444CB0
        public ItemSuckyHoof(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.range = 100.0f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
    }
}
