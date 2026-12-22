// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5207

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ChallengeModifierSmolBoi : ChallengeModifier
{
    // RVA: 0x380920 VA: 0x180380920 Slot: 4
    public override void Init(ChallengeData challengeData)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInit);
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
    // RVA: 0x3807E0 VA: 0x1803807E0 Slot: 5
    public override void Cleanup()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action11 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action12 = new Action<PlayerInventory>(this.OnPlayerInit);
        Delegate delegate1 = Delegate.Remove(action11, action12);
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
    // RVA: 0x380A60 VA: 0x180380A60
    public void OnPlayerInit(PlayerInventory obj)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            if (DataManager.Instance == null)
            {
                var obj4 = DataManager.Instance;
            }
            else
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                CharacterData characterData1 = DataManager.Instance.GetCharacterData(myPlayer1.character);
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    float real1 = myPlayer3.spawnDir.z;
                    var obj8 = myPlayer3.spawnDir;
                    float real2 = myPlayer3.spawnDir.x;
                    float real3 = myPlayer3.spawnDir.y;
                    Vector3 vector31 = myPlayer3.spawnDir;
                    myPlayer2.RefreshSize(characterData1, new Vector3 { x = real2, y = real3, z = real1 }, 0.5f);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public ChallengeModifierSmolBoi() : base()
    {
    }
}
