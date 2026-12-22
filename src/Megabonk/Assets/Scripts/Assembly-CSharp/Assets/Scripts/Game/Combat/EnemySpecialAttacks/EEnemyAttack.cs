// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5753

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{

    public enum EEnemyAttack
    {
        RootSpikes = 0,
        StoneSpikes = 1,
        PoisonSpikes = 2,
        PoisonSpikeProjectiles = 3,
        CactusProjectile = 4,
        SandPillar = 5,
        BanditSlice = 6,
        SniperShot = 7,
        GroundSlam = 8,
        MudSplash = 9,
        GhostBoss = 10,
        GhostBossSpike = 11,
        BonePillar = 12,
    }
}
