// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5204

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;

public partial class ChallengeModifierNoDamageToEnemies : ChallengeModifier
{
    // RVA: 0x380610 VA: 0x180380610 Slot: 4
    public override void Init(ChallengeData challengeData)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnDamageEnemy);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
    }
    // RVA: 0x3804C0 VA: 0x1803804C0 Slot: 5
    public override void Cleanup()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
        Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
        Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnDamageEnemy);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            Enemy.A_Damage = action23;
            Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Enemy.A_Damage = null;
        }
    }
    // RVA: 0x380760 VA: 0x180380760
    public void OnDamageEnemy(Enemy arg1, DamageContainer arg2)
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
                PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                if (playerHealth1 == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    playerHealth1.KillPlayer(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public ChallengeModifierNoDamageToEnemies() : base()
    {
    }
}
