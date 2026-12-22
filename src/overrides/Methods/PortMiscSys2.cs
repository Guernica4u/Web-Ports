using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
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

// Hand-ported bodies from the recovered C#; lost values were read from the machine code.

public partial class DebugCommand<T> : DebugCommandBase
{
    public DebugCommand(string id, string description, string format, Type commandType, Action<T> command) : base(id, description, format, commandType)
    {
        this.command = command;
    }

    public void Invoke(T value)
    {
        this.command.Invoke(value);
    }
}

public partial class ExplorerUtility
{
    public sealed partial class __c
    {
        public void _OpenFileInExplorerNew_b__2_0(object sender, EventArgs args)
        {
            UnityEngine.Debug.Log("Explorer closed");
        }
    }
}

public partial class FinalFightController
{
    public void OnEnemyReleasedFromPool(Enemy enemy)
    {
        if (this.goons.Contains(enemy))
        {
            this.goons.Remove(enemy);
            if (this.goons.Count == 0) this.goonsDeadAtTime = MyTime.time;
        }
        if (enemy != this.boss) return;
        FinalFightController.isFightingFinalBoss = false;
        foreach (BossPylon pylon in this.activePylons) pylon.Despawn();
        this.activePylons.Clear();
        foreach (Enemy goon in this.goons.ToList()) goon.Kill();
        foreach (WeaponBase weapon in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
            MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(weapon.weaponData.eWeapon, true);
        this.boss = null;
        float stageTimer = MyTime.stageTimer;
        float stageTime = MapController.__field_currentStage.stageTimeline.GetStageTime() - this.bossDeadGracePeriod;
        if (stageTime > stageTimer) MyTime.stageTimer = stageTime;
        FinalFightController.A_BossDefeated?.Invoke(false);
        FinalFightController.A_BossDefeatedTime?.Invoke(stageTimer);
    }
}

public partial class GraveyardBossRoom
{
    public void RefreshLighting()
    {
        float num = (float)this.lampCount / (float)this.lamps.Length;
        this.currentLightIntensity = (num * this.lightDropFromLamps + (1f - this.lightDropFromLamps)) * GraveyardBossRoom.darknessLightIntensityMultiplier;
        if (this.isBossDefeated)
        {
            this.currentLightIntensity = this.bdLightIntensity * GraveyardBossRoom.darknessLightIntensityMultiplier;
        }
        this.directionalLight.intensity = this.defaultLightIntensity * this.currentLightIntensity;
        float t = Mathf.Clamp01(this.currentLightIntensity);
        RenderSettings.ambientLight = Color.Lerp(Color.black, this.defaultAmbientLight, t);
        StageData stageData = MapController.__field_currentStage;
        if (stageData != null)
        {
            RenderSettings.fogColor = Color.Lerp(Color.black, stageData.fogColor, t);
        }
    }
}

public partial class MapTitle
{
    public sealed partial class _TypeDescription_d__22
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                MapTitle mapTitle = this.__4__this;
                mapTitle.isTyping = true;
                string description;
                if (MapController.__field_currentMap.eMap == EMap.Graveyard && mapTitle.numDescriptionsShowed++ == 0)
                {
                    description = mapTitle.cryptDesc.GetLocalizedString();
                }
                else if (MapController.isFinalBossStage)
                {
                    description = "???";
                }
                else
                {
                    description = MapController.__field_currentStage.GetDescription();
                }
                this._description_5__2 = description;
                mapTitle.t_description.text = "";
                mapTitle.t_description.gameObject.SetActive(true);
                this._i_5__3 = 0;
            }
            else if (state == 1)
            {
                this._i_5__3++;
                this.__1__state = -1;
            }
            else
            {
                return false;
            }

            if (this._i_5__3 >= this._description_5__2.Length) return false;
            MapTitle owner = this.__4__this;
            owner.t_description.text += this._description_5__2[this._i_5__3].ToString();
            owner.letterSfx.Play(0f, 1f);
            this.__2__current = new WaitForSeconds(0.05f);
            this.__1__state = 1;
            return true;
        }
    }
}

namespace Assets.Scripts.Audio.Music
{
    public partial class MusicUtility
    {
        public static MusicTrack GetMusicTrackToPlay(RunConfig runConfig)
        {
            if (MapController.isFinalBossStage && runConfig.mapData.bossTrack != null)
            {
                return runConfig.mapData.bossTrack;
            }
            if (runConfig.musicTrackIndex != -1)
            {
                return MusicUtility.GetTracks()[runConfig.musicTrackIndex];
            }

            ECharacter selectedCharacter = CharacterMenu.selectedCharacter;
            int numRuns = SaveManager.__field_Instance.progression.GetCharacterProgression(selectedCharacter).numRuns;
            MusicTrack themeSong = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong;

            if (themeSong != null && (0.15f > UnityEngine.Random.Range(0f, 1f) || numRuns <= 0))
            {
                MusicUtility.themeTrackPlayedLastRound = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong;
                return MusicUtility.themeTrackPlayedLastRound;
            }

            MusicUtility.themeTrackPlayedLastRound = null;
            if (0.15f > UnityEngine.Random.Range(0f, 1f))
            {
                List<MusicTrack> tracksOther = MusicUtility.GetTracksOther();
                if (tracksOther.Count > 0)
                {
                    return tracksOther[UnityEngine.Random.Range(0, tracksOther.Count)];
                }
            }

            Dictionary<EMap, int> mapTrackRotation = MusicUtility.mapTrackRotation;
            if (!mapTrackRotation.ContainsKey(runConfig.mapData.eMap))
            {
                mapTrackRotation.Add(runConfig.mapData.eMap, UnityEngine.Random.Range(0, runConfig.mapData.musicTracks.Length));
            }

            int index = mapTrackRotation[runConfig.mapData.eMap];
            int tries = 0;
            while (MapController.index > runConfig.mapData.musicTracks[index].maxStageCompatibility)
            {
                index = (index + 1) % runConfig.mapData.musicTracks.Length;
                tries++;
                if (tries > 100) break;
            }
            mapTrackRotation[runConfig.mapData.eMap] = (index + 1) % runConfig.mapData.musicTracks.Length;
            return runConfig.mapData.musicTracks[index];
        }
    }
}

public partial class PauseHandler
{
    public void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
    {
        if (SaveManager.__field_Instance.config.cfControlSettings.pause_on_controller_disconnect == 0) return;
        if (args.controllerType != ControllerType.Joystick) return;
        this.pauseUi.Pause();
    }
}

public partial class PlayerSfxs
{
    public void Evade(bool phantom)
    {
        this.sourceEvade.sounds = new AudioClip[] { phantom ? this.evadePhantom : this.evade };
        this.sourceEvade.Play(0f, 1f);
    }
}

public partial class TestDeleteMe
{
    public void Start()
    {
        Renderer[] renderers = this.GetComponentsInChildren<Renderer>();
        this.activeMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            this.activeMaterials[i] = renderers[i].sharedMaterial;
        }
    }
}

public partial class TestDeleteLater
{
    public void MakeRagdoll()
    {
        this.ragdoll.gameObject.SetActive(true);
        this.ragdoll.transform.SetParent(null);
        this.ragdoll.transform.position = MyPlayer.Instance.playerRenderer.transform.position;
        MyPlayer.Instance.playerRenderer.gameObject.SetActive(false);
        Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
        foreach (Collider collider in this.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
        MyPlayer.Instance.playerMovement.rb.isKinematic = true;
        Rigidbody[] rigidbodies = this.ragdoll.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rigidbody in rigidbodies)
        {
            rigidbody.velocity = velocity;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.maxAngularVelocity = 99999f;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rigidbody.AddTorque(UnityEngine.Random.insideUnitSphere * 10f, ForceMode.Impulse);
        }
        MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.CorruptSword, false);
        MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.HeroSword, false);
    }
}

namespace ProGrids
{
    public static partial class pg_Enum
    {
        public static Vector3 InverseAxisMask(Vector3 v, Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                case Axis.NegX:
                    return new Vector3(0f, v.y, v.z);
                case Axis.Y:
                case Axis.NegY:
                    return new Vector3(v.x, 0f, v.z);
                case Axis.Z:
                case Axis.NegZ:
                    return new Vector3(v.x, v.y, 0f);
                default:
                    return v;
            }
        }

        public static Vector3 AxisMask(Vector3 v, Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                case Axis.NegX:
                    return new Vector3(v.x, 0f, 0f);
                case Axis.Y:
                case Axis.NegY:
                    return new Vector3(0f, v.y, 0f);
                case Axis.Z:
                case Axis.NegZ:
                    return new Vector3(0f, 0f, v.z);
                default:
                    return v;
            }
        }
    }

    public static partial class pg_Util
    {
        public static Color ColorWithString(string value)
        {
            pg_Util.__c__DisplayClass0_0 displayClass = new pg_Util.__c__DisplayClass0_0();
            displayClass.valid = "01234567890.,";
            string text = new string(value.Where(new Func<char, bool>(displayClass._ColorWithString_b__0)).ToArray());
            string[] array = text.Split(',', StringSplitOptions.None);
            if (array.Length < 4)
            {
                return Color.white;
            }
            return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
        }

        public static Type GetType(string type, string assembly = default)
        {
            pg_Util.__c__DisplayClass7_0 displayClass = new pg_Util.__c__DisplayClass7_0();
            displayClass.assembly = assembly;
            Type result = Type.GetType(type);
            if (result != null)
            {
                return result;
            }
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            IEnumerable<Assembly> source = assembly == null ? (IEnumerable<Assembly>)assemblies : assemblies.Where(new Func<Assembly, bool>(displayClass._GetType_b__0));
            foreach (Assembly asm in source)
            {
                Type type2 = asm.GetType(type);
                if (type2 != null)
                {
                    return type2;
                }
            }
            return null;
        }

        public static float Snap(float val, float round)
        {
            return Mathf.Round(val / round) * round;
        }

        public static bool SnapIsEnabled(Transform t)
        {
            pg_Util.SnapEnabledOverride snapEnabledOverride;
            if (pg_Util.m_SnapOverrideCache.TryGetValue(t, out snapEnabledOverride))
            {
                return snapEnabledOverride.IsEnabled();
            }
            Component[] components = t.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                pg_Util.__c__DisplayClass26_0 displayClass = new pg_Util.__c__DisplayClass26_0();
                displayClass.c = components[i];
                if (displayClass.c == null) continue;
                Type type = displayClass.c.GetType();
                bool noSnap;
                if (!pg_Util.m_NoSnapAttributeTypeCache.TryGetValue(type, out noSnap))
                {
                    object[] attributes = type.GetCustomAttributes(true);
                    noSnap = attributes.Any(new Func<object, bool>(pg_Util.__c.__9._SnapIsEnabled_b__26_0));
                    pg_Util.m_NoSnapAttributeTypeCache.Add(type, noSnap);
                }
                if (noSnap)
                {
                    pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.SnapIsEnabledOverride(false));
                    return true;
                }
                MethodInfo methodInfo;
                if (!pg_Util.m_ConditionalSnapAttributeCache.TryGetValue(type, out methodInfo))
                {
                    if (type.GetCustomAttributes(true).Any(new Func<object, bool>(pg_Util.__c.__9._SnapIsEnabled_b__26_2)))
                    {
                        methodInfo = type.GetMethod("IsSnapEnabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
                        pg_Util.m_ConditionalSnapAttributeCache.Add(type, methodInfo);
                    }
                    else
                    {
                        pg_Util.m_ConditionalSnapAttributeCache.Add(type, null);
                    }
                }
                if (methodInfo != null)
                {
                    pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.ConditionalSnapOverride(new Func<bool>(displayClass._SnapIsEnabled_b__3)));
                    return (bool)methodInfo.Invoke(displayClass.c, null);
                }
            }
            pg_Util.m_SnapOverrideCache.Add(t, new pg_Util.SnapIsEnabledOverride(true));
            return true;
        }
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{
    public partial class PickupStackableList
    {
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
    }
}

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
    public partial class MeshColliderCombiner
    {
        public static void SimplifyMesh(Mesh mesh)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Vector3[] normals = mesh.normals;
            List<Vector3> newVertices = new List<Vector3>();
            List<int> newTriangles = new List<int>();
            Dictionary<Vector3, List<int>> groups = new Dictionary<Vector3, List<int>>();
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 v0 = vertices[triangles[i]];
                Vector3 v1 = vertices[triangles[i + 1]];
                Vector3 v2 = vertices[triangles[i + 2]];
                Vector3 cross = Vector3.Cross(v1 - v0, v2 - v0);
                float magnitude = cross.magnitude;
                Vector3 normal = magnitude > 1e-05f ? cross / magnitude : Vector3.zero;
                if (!groups.ContainsKey(normal))
                {
                    groups[normal] = new List<int>();
                }
                groups[normal].Add(i);
            }
            foreach (KeyValuePair<Vector3, List<int>> group in groups)
            {
                foreach (int tri in group.Value)
                {
                    newVertices.Add(vertices[triangles[tri]]);
                    newVertices.Add(vertices[triangles[tri + 1]]);
                    newVertices.Add(vertices[triangles[tri + 2]]);
                    int count = newVertices.Count;
                    newTriangles.Add(count - 3);
                    newTriangles.Add(count - 2);
                    newTriangles.Add(count - 1);
                }
            }
            mesh.Clear();
            mesh.vertices = newVertices.ToArray();
            mesh.triangles = newTriangles.ToArray();
            mesh.RecalculateNormals();
        }
    }
}

namespace Assets.Scripts.Menu.Shop.Leaderboards
{
    public static partial class LeaderboardUtility
    {
        public sealed partial class __c
        {
            public int _GetEntriesKills_b__1_2(LeaderboardEntry a, LeaderboardEntry b)
            {
                return b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore);
            }

            public int _GetFriendsEntries_b__2_0(LeaderboardEntry a, LeaderboardEntry b)
            {
                return b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore);
            }
        }
    }
}

public static partial class SteamLeaderboardsManagerNew
{
    public sealed partial class __c__DisplayClass27_0
    {
        public void _DownloadLeaderboardEntries_b__0(LeaderboardScoresDownloaded_t param, bool failure)
        {
            if (!failure && param.m_hSteamLeaderboard.m_SteamLeaderboard != 0)
            {
                string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
                if (SteamLeaderboardsManagerNew.lbNameToLeaderboard.ContainsKey(leaderboardName))
                {
                    SteamLeaderboardsManagerNew.lbNameToLeaderboard[leaderboardName].OnDownloadResults(leaderboardName, param);
                }
            }
            this.callResult?.Dispose();
        }
    }
}

public partial class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
    public static UnitySourceGeneratedAssemblyMonoScriptTypes_v1.MonoScriptData Get()
    {
        UnitySourceGeneratedAssemblyMonoScriptTypes_v1.MonoScriptData data = default;
        byte[] filePathsData = new byte[63585];
        RuntimeHelpers.InitializeArray(filePathsData, typeof(_PrivateImplementationDetails_).GetField("FF04DBED52FD323287A61D5C9EC9433D1AB01360A3BAF075FA8987FBA584E83F", BindingFlags.Static | BindingFlags.Public).FieldHandle);
        data.FilePathsData = filePathsData;
        byte[] typesData = new byte[41898];
        RuntimeHelpers.InitializeArray(typesData, typeof(_PrivateImplementationDetails_).GetField("AC7AB85FB1597EC7DCD31FB27233F2D110BFD83860808B89430E0377AB30CA94", BindingFlags.Static | BindingFlags.Public).FieldHandle);
        data.TypesData = typesData;
        data.TotalFiles = 897;
        data.TotalTypes = 991;
        data.IsEditorOnly = false;
        return data;
    }
}
