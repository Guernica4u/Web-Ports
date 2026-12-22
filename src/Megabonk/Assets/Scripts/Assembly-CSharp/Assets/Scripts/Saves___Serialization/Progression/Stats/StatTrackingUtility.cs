// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5498

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    public partial class StatTrackingUtility
    {
        public static HashSet<EEnemy> skeletonEnemies; // static @0x0
        public static HashSet<EEnemy> wispEnemies; // static @0x8
        public static HashSet<EEnemy> goblinEnemies; // static @0x10
        public static Dictionary<ECharacter, string> keysKillsCharacters; // static @0x18
        public static Dictionary<EEnemy, string> keysKillsEnemies; // static @0x20
        public static Dictionary<string, string> keysKillsSources; // static @0x28
        // RVA: 0x412700 VA: 0x180412700
        public static bool IsSkeleton(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    HashSet<EEnemy> hashSet11 = StatTrackingUtility.skeletonEnemies;
                    if (hashSet11 != null)
                    {
                        return (bool)(hashSet11.Contains(enemyData1.enemyName));
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x412790 VA: 0x180412790
        public static bool IsWisp(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    HashSet<EEnemy> hashSet11 = StatTrackingUtility.wispEnemies;
                    if (hashSet11 != null)
                    {
                        return (bool)(hashSet11.Contains(enemyData1.enemyName));
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x412670 VA: 0x180412670
        public static bool IsGoblin(Enemy enemy)
        {
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    HashSet<EEnemy> hashSet11 = StatTrackingUtility.goblinEnemies;
                    if (hashSet11 != null)
                    {
                        return (bool)(hashSet11.Contains(enemyData1.enemyName));
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x412000 VA: 0x180412000
        public static string GetKeyKillsCharacter(ECharacter character)
        {
            char character1 = ((char)(0));
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            Dictionary<ECharacter, string> dictionary21 = StatTrackingUtility.keysKillsCharacters;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(character)))
                {
                    Type type1 = typeof(ECharacter);
                    Dictionary<ECharacter, string> dictionary22 = StatTrackingUtility.keysKillsCharacters;
                    string text1 = (character).ToString();
                    if (text1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    char character2 = text1[0];
                    RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                    char character3 = char.ToLower(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character2)))))));
                    character1 = character3;
                    string text2 = (string)((character1).ToString());
                    Type type2 = typeof(ECharacter);
                    string text3 = (character).ToString();
                    if (text3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    string text4 = text3.Substring(1);
                    string text5 = string.Concat(text2, text4, "Kills");
                    if (dictionary22 == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary22.Add(character, text5);
                }
                Dictionary<ECharacter, string> dictionary23 = StatTrackingUtility.keysKillsCharacters;
                if (dictionary23 != null)
                {
                    var obj20 = dictionary23[character];
                    return obj20;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x412220 VA: 0x180412220
        public static string GetKeyKillsEnemy(Enemy enemy)
        {
            char character1 = ((char)(0));
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            if (enemy != null)
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    Dictionary<EEnemy, string> dictionary21 = StatTrackingUtility.keysKillsEnemies;
                    if (dictionary21 != null)
                    {
                        if (!(dictionary21.ContainsKey(enemyData1.enemyName)))
                        {
                            EnemyData enemyData2 = enemy.__field_enemyData;
                            if (enemyData2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Type type1 = typeof(EEnemy);
                            EEnemy eEnemy1 = enemyData2.enemyName;
                            Dictionary<EEnemy, string> dictionary22 = StatTrackingUtility.keysKillsEnemies;
                            string text1 = (eEnemy1).ToString();
                            if (text1 == null)
                            {
                                throw new NullReferenceException();
                            }
                            char character2 = text1[0];
                            RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                            char character3 = char.ToLower(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character2)))))));
                            character1 = character3;
                            string text2 = (string)((character1).ToString());
                            EnemyData enemyData3 = enemy.__field_enemyData;
                            if (enemyData3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            Type type2 = typeof(EEnemy);
                            EEnemy eEnemy2 = enemyData3.enemyName;
                            string text3 = (enemy.enemyData.enemyName).ToString();
                            if (text3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            string text4 = text3.Substring(1);
                            string text5 = string.Concat(text2, text4, "Kills");
                            if (dictionary22 == null)
                            {
                                throw new NullReferenceException();
                            }
                            dictionary22.Add(eEnemy1, text5);
                        }
                        EnemyData enemyData4 = enemy.__field_enemyData;
                        if (enemyData4 != null)
                        {
                            Dictionary<EEnemy, string> dictionary23 = StatTrackingUtility.keysKillsEnemies;
                            if (dictionary23 != null)
                            {
                                var obj27 = dictionary23[enemyData4.enemyName];
                                return obj27;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x412490 VA: 0x180412490
        public static string GetKeyKillsSource(DamageContainer dc)
        {
            char character1 = ((char)(0));
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            if (dc != null)
            {
                goto L_180412667;
            }
            L_180412666:
            throw new NullReferenceException();
            L_180412667:
            Dictionary<string, string> dictionary21 = StatTrackingUtility.keysKillsSources;
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            if (!(dictionary21.ContainsKey(dc.damageSource)))
            {
                object obj9;
                if (dc.damageSource == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<string, string> dictionary22 = StatTrackingUtility.keysKillsSources;
                string text1 = dc.damageSource;
                char character2 = dc.damageSource[0];
                RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                char character3 = char.ToLower(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character2)))))));
                character1 = character3;
                string text2 = (string)((character1).ToString());
                if (dc.damageSource == null)
                {
                    throw new NullReferenceException();
                }
                string text3 = dc.damageSource.Substring(1);
                string text4 = string.Concat(text2, text3, "Kills");
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary22.Add(text1, text4);
            }
            Dictionary<string, string> dictionary23 = StatTrackingUtility.keysKillsSources;
            if (dictionary23 == null)
            {
                throw new NullReferenceException();
            }
            string text5 = dictionary23[dc.damageSource];
            return text5;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public StatTrackingUtility() : base()
        {
        }
        // RVA: 0x412820 VA: 0x180412820
        static StatTrackingUtility()
        {
            HashSet<EEnemy> hashSet11 = new HashSet<EEnemy>();
            if (hashSet11 != null)
            {
                var obj2 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(0)));
                var obj3 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(4)));
                var obj4 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(3)));
                var obj5 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(1)));
                var obj6 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(2)));
                var obj7 = (hashSet11.Add((global::Actors.Enemies.EEnemy)(5)));
                StatTrackingUtility.skeletonEnemies = hashSet11;
                HashSet<EEnemy> hashSet12 = new HashSet<EEnemy>();
                if (hashSet12 != null)
                {
                    var obj9 = (hashSet12.Add((global::Actors.Enemies.EEnemy)(28)));
                    StatTrackingUtility.wispEnemies = hashSet12;
                    HashSet<EEnemy> hashSet13 = new HashSet<EEnemy>();
                    if (hashSet13 != null)
                    {
                        var obj11 = (hashSet13.Add((global::Actors.Enemies.EEnemy)(12)));
                        var obj12 = (hashSet13.Add((global::Actors.Enemies.EEnemy)(13)));
                        var obj13 = (hashSet13.Add((global::Actors.Enemies.EEnemy)(14)));
                        StatTrackingUtility.goblinEnemies = hashSet13;
                        Dictionary<ECharacter, string> dictionary21 = new Dictionary<ECharacter, string>();
                        StatTrackingUtility.keysKillsCharacters = dictionary21;
                        Dictionary<EEnemy, string> dictionary22 = new Dictionary<EEnemy, string>();
                        StatTrackingUtility.keysKillsEnemies = dictionary22;
                        Dictionary<string, string> dictionary23 = new Dictionary<string, string>();
                        StatTrackingUtility.keysKillsSources = dictionary23;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
}
