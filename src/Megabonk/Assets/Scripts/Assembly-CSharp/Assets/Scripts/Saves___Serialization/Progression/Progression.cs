// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5491

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    public static partial class Progression
    {
        // RVA: 0x410F40 VA: 0x180410F40
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.Init();
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            MyAchievements.Init();
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.Init();
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            ChallengesTracker.Init();
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.Init();
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            RunUnlockables.Init(); return;
        }
        // RVA: 0x410E30 VA: 0x180410E30
        public static void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            MyAchievements.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
            ChallengesTracker.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.Init();
            RuntimeHelpers.RunClassConstructor(typeof(RunUnlockables).TypeHandle);
            RunUnlockables.Cleanup(); return;
        }
    }
}
