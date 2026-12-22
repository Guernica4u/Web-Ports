using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;

// Hand-ported from the recovered bodies; lost values were read from the machine code.
namespace Assets.Scripts.Camera
{
    public partial class MinimapCamera
    {
        // staticRotation is (90, 0, 0): the native code wrote z = 0 and then the 8-byte value
        // 0x42B40000 at 0x3c, i.e. x = 90f (look straight down) and y = 0f.
        public MinimapCamera() : base()
        {
            this.staticOrientation = true;
            this.staticRotation = new Vector3(90f, 0f, 0f);
            this.bossColor = MyColorUtility.GetHexToColor("#ff0000");
            this.portalColor = MyColorUtility.GetHexToColor("#00a2ff");
            this.arrowDict = new Dictionary<Transform, MinimapArrow>();
            this.enemyIconDictionary = new Dictionary<Enemy, GameObject>();
        }
    }
}

public static partial class FalloffGenerator
{
    public static float[,] GenerateFalloffMap(int size)
    {
        float[,] map = new float[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                float x = (float)i / (float)size * 2f - 1f;
                float y = (float)j / (float)size * 2f - 1f;
                float value = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                float a = Mathf.Pow(value, 3f);
                float b = Mathf.Pow(2.2f - value * 2.2f, 3f);
                map[i, j] = a / (a + b);
            }
        }
        return map;
    }
}

public partial class RsgController
{
    // Welds vertices closer than threshold, remaps the triangles and rebuilds the mesh.
    // The native body is instruction-for-instruction identical to MeshColliderCombiner.AutoWeld.
    public static void AutoWeld(Mesh mesh, float threshold)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Vector3[] vertices = mesh.vertices;
        int oldCount = vertices.Length;
        Vector3[] welded = new Vector3[oldCount];
        int[] remap = new int[oldCount];
        int newCount = 0;
        for (int i = 0; i < vertices.Length; i++)
        {
            int found = -1;
            for (int j = 0; j < newCount; j++)
            {
                if ((welded[j] - vertices[i]).sqrMagnitude < threshold)
                {
                    found = j;
                    break;
                }
            }
            if (found >= 0)
            {
                remap[i] = found;
                continue;
            }
            welded[newCount] = vertices[i];
            remap[i] = newCount;
            newCount++;
        }
        int[] triangles = mesh.triangles;
        for (int t = 0; t < triangles.Length; t++) triangles[t] = remap[triangles[t]];
        Vector3[] finalVertices = new Vector3[newCount];
        for (int k = 0; k < newCount && k < welded.Length; k++) finalVertices[k] = welded[k];
        mesh.Clear();
        mesh.vertices = finalVertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.Optimize();
        stopwatch.Stop();
        UnityEngine.Debug.Log("oldverts: " + oldCount.ToString() + ", new size: " + newCount.ToString());
        UnityEngine.Debug.Log("Optimizing mesh time: " + stopwatch.ElapsedMilliseconds.ToString());
    }
}

public partial class ChestOpening
{
    // desiredPosition is (0, 2.5, 0): the native code stored the 8-byte value 0x40200000 at
    // 0x124 (y = 2.5f, z = 0f) and then x = 0f.
    public ChestOpening() : base()
    {
        this.desiredPosition = new Vector3(0f, 2.5f, 0f);
        this.desiredFov = 40f;
        this.defaultFov = 40f;
        this.timeBetweenTiers = 0.32f;
    }
}

public partial class NewRecordUI
{
    public sealed partial class _ShowNewItem_d__20
    {
        bool IEnumerator.MoveNext()
        {
            if (this.__1__state != 0) return false;
            this.__1__state = -1;

            NewRecordUI ui = this.__4__this;
            ui.content.SetActive(true);
            ui.sfx.Play();
            ui.ps.Play();

            Dictionary<string, string> recordArgs = new Dictionary<string, string>();
            int kills = RunStats.GetStat(EMyStat.kills);
            recordArgs.Add("", string.Format("{0:N0}", kills));
            string recordText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_NEW", recordArgs);
            ui.t_score.text = string.Concat("<size=115%><sprite name=skull></size> ", recordText);
            ui.extraText.text = "";

            DeathScreen deathScreen = UiManager.Instance.deathScreen;
            int rank = deathScreen.__field_newRecordRank;
            string lbName = UiManager.Instance.deathScreen.__field_newRecordLbName;
            SteamLeaderboardNew leaderboard = SteamLeaderboardsManagerNew.GetLeaderboard(lbName);
            int totalEntries = leaderboard == null ? rank + 1 : leaderboard.GetTotalEntries(lbName);

            Dictionary<string, string> rankArgs = new Dictionary<string, string>();
            rankArgs.Add("rank", string.Format("{0:N0}", rank));
            string rankText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_RANKING", rankArgs);
            Dictionary<string, string> percentileArgs = new Dictionary<string, string>();
            float percentile = (float)rank / (float)totalEntries * 100f;
            percentileArgs.Add("percentile", string.Format("{0:F1}", percentile));
            string percentileText = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_PERCENTILE", percentileArgs);
            ui.extraText.text = rankText + "<size=75%>\n" + percentileText;

            // the native 8-byte store at 0x74 sets yRotation = 720f and animatorTime = 0f
            ui.yRotation = 720f;
            ui.animatorTime = 0f;
            return false;
        }
    }
}

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
    public partial class ChallengeModifierLava
    {
        public override void Tick()
        {
            if (this.lavaObject == null) return;

            if (this.startTime > Time.time)
            {
                this.lavaObject.transform.position = this.lowPosition;
                return;
            }

            // the native call at 0x1802FFEE0 is a float wrap of (max(stageTimer - 5, 0), cycleDuration)
            float elapsed = Mathf.Repeat(Mathf.Max(MyTime.stageTimer - 5f, 0f), this.cycleDuration);

            float height;
            if (this.riseTime > elapsed)
            {
                float t = Mathf.Clamp01(elapsed / this.riseTime);
                float ease = t * -2f * t * t + t * 3f * t;
                height = Mathf.Lerp(0f, 1f, ease);
            }
            else if (this.stayTop + this.riseTime > elapsed)
            {
                height = 1f;
            }
            else if (this.stayTop + this.riseTime + this.lowerTime > elapsed)
            {
                float t = Mathf.Clamp01((elapsed - (this.stayTop + this.riseTime)) / this.lowerTime);
                float ease = t * -2f * t * t + t * 3f * t;
                height = Mathf.Lerp(1f, 0f, ease);
            }
            else
            {
                height = 0f;
            }

            float k = Mathf.Clamp01(height);
            this.lavaObject.transform.position = new Vector3(
                (this.topPosition.x - this.lowPosition.x) * k + this.lowPosition.x,
                (this.topPosition.y - this.lowPosition.y) * k + this.lowPosition.y,
                (this.topPosition.z - this.lowPosition.z) * k + this.lowPosition.z);
        }
    }
}
