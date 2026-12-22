// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5636

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGhost : ItemBase
    {
        public const int maxGhosts = 100;
        [global::System.NonSerialized] public int numGhosts; // 0x30
        [global::System.NonSerialized] public int numGhostsPerAmount = 6; // 0x34
        [global::System.NonSerialized] public string damageSource; // 0x38
        // RVA: 0x457D90 VA: 0x180457D90 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.numGhostsPerAmount;
            int num2 = this.amount;
            this.numGhosts = num1 * num2;
        }
        // RVA: 0x457DA0 VA: 0x180457DA0
        public void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (!success)
            {
                return;
            }
            if (this.numGhosts <= 0)
            {
                return;
            }
            int num1 = 0;
            float real1 = 30.0f;
            do
            {
                RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                EffectManager obj11;
                if (1 != 0)
                {
                    obj11 = EffectManager.Instance;
                }
                else
                {
                    EffectManager effectManager1 = EffectManager.Instance;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    obj11 = effectManager1;
                }
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    break;
                }
                float real2 = myPlayer1.baseDamage;
                float real3 = PlayerStats.GetStat(EStat.DurationMultiplier);
                if (obj11 == null)
                {
                    break;
                }
                obj11.SpawnGhostProjectile(real2 + real2, real3 * real1, this.damageSource);
                if (!(num1 + 1 < this.numGhosts))
                {
                    return;
                }
                num1 += 1;
            }
            while (true);
            throw new NullReferenceException();
        }
        // RVA: 0x457EE0 VA: 0x180457EE0
        public void SpawnGhost()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            EffectManager effectManager1 = EffectManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                float real1 = myPlayer1.baseDamage;
                float real2 = PlayerStats.GetStat(EStat.DurationMultiplier);
                if (effectManager1 != null)
                {
                    effectManager1.SpawnGhostProjectile(real1 + real1, real2 * 30.0f, this.damageSource);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x457C40 VA: 0x180457C40
        public float GetDuration()
        {
            float real1 = PlayerStats.GetStat(EStat.DurationMultiplier);
            return real1 * 30.0f;
        }
        // RVA: 0x457BD0 VA: 0x180457BD0
        public float GetDamage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            return myPlayer1.baseDamage + myPlayer1.baseDamage;
        }
        // RVA: 0x457C60 VA: 0x180457C60 Slot: 4
        public override void Init()
        {
            Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteracted);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<BaseInteractable, bool> action23 = delegate1 as Action<BaseInteractable, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action23;
                Action<BaseInteractable, bool> action24 = delegate1 as Action<BaseInteractable, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
        }
        // RVA: 0x457AA0 VA: 0x180457AA0 Slot: 5
        public override void Cleanup()
        {
            Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action22 = new Action<BaseInteractable, bool>(this.OnInteracted);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<BaseInteractable, bool> action23 = delegate1 as Action<BaseInteractable, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action23;
                Action<BaseInteractable, bool> action24 = delegate1 as Action<BaseInteractable, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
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
        // RVA: 0x457FE0 VA: 0x180457FE0
        public ItemGhost(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.Ghost).ToString();
            this.damageSource = text1;
        }
    }
}
