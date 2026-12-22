// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4623

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DetectPickups : MonoBehaviour
{
    public SphereCollider collider; // 0x20
    // RVA: 0x333920 VA: 0x180333920
    public void Start()
    {
        if (GameManager.Instance != null)
        {
            goto L_180333b8f;
        }
        GameManager gameManager1 = GameManager.Instance;
        L_180333b8e:
        throw new NullReferenceException();
        L_180333b8f:
        PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
        if (playerInventory1 == null)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnInventoryInit);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<PlayerInventory> action13 = delegate1 as Action<PlayerInventory>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action13;
                Action<PlayerInventory> action14 = delegate1 as Action<PlayerInventory>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
        }
        else if (PlayerStats.HasStats())
        {
            SphereCollider sphereCollider1 = this.collider;
            float real1 = PlayerStats.GetStat(EStat.PickupRange);
            if (sphereCollider1 == null)
            {
                throw new NullReferenceException();
            }
            sphereCollider1.radius = real1;
        }
        Action<EStat> action15 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action16 = new Action<EStat>(this.OnStatUpdated);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<EStat> action17 = delegate2 as Action<EStat>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action17;
            Action<EStat> action18 = delegate2 as Action<EStat>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
    }
    // RVA: 0x333880 VA: 0x180333880
    public void OnInventoryInit(PlayerInventory obj)
    {
        if (!(PlayerStats.HasStats()))
        {
            return;
        }
        SphereCollider sphereCollider1 = this.collider;
        float real1 = PlayerStats.GetStat(EStat.PickupRange);
        if (sphereCollider1 == null)
        {
            throw new NullReferenceException();
        }
        sphereCollider1.radius = real1; return;
    }
    // RVA: 0x333640 VA: 0x180333640
    public void OnDestroy()
    {
        Action<EStat> action11 = PlayerStatsNew.A_StatUpdate;
        Action<EStat> action12 = new Action<EStat>(this.OnStatUpdated);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<EStat> action13 = delegate1 as Action<EStat>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatsNew.A_StatUpdate = action13;
            Action<EStat> action14 = delegate1 as Action<EStat>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatsNew.A_StatUpdate = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action15 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action16 = new Action<PlayerInventory>(this.OnInventoryInit);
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
    }
    // RVA: 0x3338D0 VA: 0x1803338D0
    public void OnStatUpdated(EStat stat)
    {
        if (stat != EStat.PickupRange)
        {
            return;
        }
        if (!(PlayerStats.HasStats()))
        {
            return;
        }
        SphereCollider sphereCollider1 = this.collider;
        float real1 = PlayerStats.GetStat(EStat.PickupRange);
        if (sphereCollider1 == null)
        {
            throw new NullReferenceException();
        }
        sphereCollider1.radius = real1;
    }
    // RVA: 0x333880 VA: 0x180333880
    public void UpdateRadius()
    {
        if (!(PlayerStats.HasStats()))
        {
            return;
        }
        SphereCollider sphereCollider1 = this.collider;
        float real1 = PlayerStats.GetStat(EStat.PickupRange);
        if (sphereCollider1 == null)
        {
            throw new NullReferenceException();
        }
        sphereCollider1.radius = real1; return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DetectPickups() : base()
    {
        {} return;
    }
}
