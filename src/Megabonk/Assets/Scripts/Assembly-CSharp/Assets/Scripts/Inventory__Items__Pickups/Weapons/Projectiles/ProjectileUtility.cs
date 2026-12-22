// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5568

using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{

    public partial class ProjectileUtility
    {
        // RVA: 0x44C8A0 VA: 0x18044C8A0
        public static float GetArrowSpeed(WeaponBase weaponBase)
        {
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real1 = WeaponUtility.GetProjectileSpeed(weaponBase);
            float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
            return real2 * 0.25f + real1;
        }
        // RVA: 0x44C7D0 VA: 0x18044C7D0
        public static float GetArrowSpeedReduction(WeaponBase weaponBase)
        {
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real1 = WeaponUtility.GetProjectileSpeed(weaponBase);
            float real2 = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
            float real3 = WeaponUtility.GetDuration(weaponBase);
            return (real2 * 0.25f + real1) / (real3 / 0.02f);
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public ProjectileUtility() : base()
        {
        }
    }
}
