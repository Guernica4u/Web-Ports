using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;

// The graveyard's crypt (a chain of room pieces) and the portal the player arrives through.
public partial class RsgController
{
    public void BoundsAdd(RsgPiece piece) => this.bounds.Add(piece.GetBounds());

    public bool BoundsOverlap(RsgPiece piece)
    {
        Bounds b = piece.GetBounds();
        foreach (Bounds other in this.bounds) if (other.Intersects(b)) return true;
        return false;
    }

    public void CombineMeshes(List<RsgPiece> allPieces)
    {
        List<MeshCollider> colliders = allPieces.Select(p => p.newCollider).ToList();
        this.combinedColliderMesh = MeshColliderCombiner.Combine("MapMesh", colliders, AutoWeld);
        foreach (MeshCollider c in colliders) c.enabled = false;
    }

    public void OnDrawGizmos()
    {
        if (!Application.isPlaying || this.bounds == null) return;
        foreach (Bounds b in this.bounds) Gizmos.DrawWireCube(b.center, b.size);
    }

    RsgPiece CreatePiece(int number, int last)
    {
        if (number == 0)
        {
            RsgPiece start = Instantiate(this.roomStart).GetComponent<RsgPiece>();
            this.__field_rsgStart = start.GetComponent<RsgStart>();
            return start;
        }
        if (number < last) return Instantiate(this.prefabs[random.Next(0, this.prefabs.Length)]).GetComponent<RsgPiece>();
        RsgPiece end = Instantiate(this.roomEnd).GetComponent<RsgPiece>();
        this.__field_rsgEnd = end.GetComponentInChildren<InteractableCryptLeave>();
        this.__field_rsgEnd.dungeonType = this.dungeonType;
        this.__field_rsgEnd.gameObject.SetActive(true);
        return end;
    }

    void PlacePiece(RsgPiece piece, RsgPiece previous)
    {
        if (piece.mirror && random.NextDouble() >= 0.5)
        {
            piece.mirrored = true;
            piece.children.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        if (piece.reverse && random.NextDouble() >= 0.5)
        {
            (piece.start, piece.end) = (piece.end, piece.start);
            piece.end.Rotate(Vector3.up, 180f);
            piece.start.Rotate(Vector3.up, 180f);
            piece.start.name = "start";
            piece.end.name = "end";
        }
        piece.SetCollider();
        Vector3 at = previous != null ? previous.end.position : this.startPosition;
        piece.transform.rotation = previous != null ? previous.end.rotation : Quaternion.identity;
        piece.transform.position = at;
        if (previous != null)
        {
            double angle = Vector3.SignedAngle(previous.end.forward, piece.start.forward, Vector3.up);
            piece.transform.Rotate(Vector3.up, -(int)Math.Round(angle, MidpointRounding.AwayFromZero));
        }
        piece.transform.position = piece.transform.position - piece.start.position + at;
    }

    IEnumerator GenerateMapImpl()
    {
        foreach (GameObject p in this.prefabs) p.SetActive(true);
        this.roomStart.SetActive(true);
        this.roomEnd.SetActive(true);
        this.mapLength = random.Next(this.minPieces, this.maxPieces);
        this.bounds = new List<Bounds>();
        this.allPieces = new List<RsgPiece>();
        this.totalTraversalTime = 0f;
        const int lookAhead = 2, maxCollisions = 5;
        int total = this.mapLength + 2, count = 0, collisions = 0;
        float lowest = float.MaxValue;
        RsgPiece previous = null;
        while (count < total)
        {
            // place two pieces ahead, keep the first one if neither runs into the finished part
            List<RsgPiece> ahead = new List<RsgPiece>();
            RsgPiece before = previous;
            for (int j = 0; j < lookAhead; j++)
            {
                if (this.generationDelay > 0f) yield return new WaitForSeconds(this.generationDelay);
                RsgPiece piece = this.CreatePiece(count, total - 1);
                if (count == 0 || count >= total - 1) j = lookAhead;
                ahead.Add(piece);
                piece.name = count.ToString();
                this.PlacePiece(piece, previous);
                if (!this.BoundsOverlap(piece)) { previous = piece; continue; }
                for (int k = ahead.Count - 1; k >= 0; k--)
                {
                    if (this.generationDelay > 0f) yield return new WaitForSeconds(this.generationDelay);
                    Destroy(ahead[k].gameObject);
                }
                ahead.Clear();
                if (++collisions >= maxCollisions)
                {
                    foreach (RsgPiece p in this.allPieces) Destroy(p.gameObject);
                    this.StartCoroutine(this.GenerateMap());
                    yield break;
                }
                previous = before;
                break;
            }
            if (ahead.Count == 0) continue;
            RsgPiece kept = ahead[0];
            lowest = Mathf.Min(lowest, kept.GetLowestCordY());
            this.allPieces.Add(kept);
            this.bounds.Add(kept.GetBounds());
            for (int i = 1; i < ahead.Count; i++) Destroy(ahead[i].gameObject);
            previous = kept;
            count++;
        }
        foreach (GameObject p in this.prefabs) p.SetActive(false);
        this.roomStart.SetActive(false);
        this.roomEnd.SetActive(false);
        this.totalTraversalTime = this.allPieces.Sum(p => p.traverseTime) * (this.dungeonType == EDungeonType.Normal ? this.extraTime : this.extraTimeBoss);
        if (this.combineColliderMesh) this.CombineMeshes(this.allPieces);
        if (this.navmeshSurface != null) this.navmeshSurface.BuildNavMesh();
        A_GenerationFinished?.Invoke(lowest);
    }

    public sealed partial class _GenerateMap_d__41
    {
        private IEnumerator body;
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.GenerateMapImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
    }
}

public partial class RsgPiece
{
    public void OnValidate()
    {
        foreach (Transform t in this.GetComponentsInChildren<Transform>())
        {
            if (t.gameObject.name == "Start") this.start = t;
            else if (t.gameObject.name == "End") this.end = t;
        }
    }

    public Bounds GetBounds()
    {
        if (this.boundsCollider == null)
        {
            this.boundsCollider = this.gameObject.AddComponent<BoxCollider>();
            if (this.mirrored)
            {
                Vector3 c = this.boundsCollider.center;
                this.boundsCollider.center = new Vector3(-c.x, c.y, c.z);
            }
            this.bounds = this.boundsCollider.bounds;
            this.bounds.Expand(-0.05f);
            this.boundsCollider.enabled = false;
        }
        return this.bounds;
    }

    public void SetCollider() => this.newCollider.sharedMesh = this.mirrored ? this.MirrorMesh(this.meshFilter.sharedMesh) : this.meshFilter.sharedMesh;

    public Mesh MirrorMesh(Mesh mesh)
    {
        Mesh m = new Mesh();
        Vector3[] v = mesh.vertices;
        for (int i = 0; i < v.Length; i++) v[i].x = -v[i].x;
        m.vertices = v;
        int[] t = mesh.triangles;
        for (int i = 0; i < t.Length; i += 3) (t[i], t[i + 2]) = (t[i + 2], t[i]);
        m.triangles = t;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
}

public partial class SpawnPlayerPortal
{
    public void StartPortal()
    {
        if (MapController.index != 0 || SaveManager.__field_Instance.config.cfGameSettings.skip_portal_animation != 1)
        {
            this.StartCoroutine(this.DoPortalImpl());
            return;
        }
        Vector3 forward = this.transform.forward;
        MyPlayer.Instance.Spawn(this.transform.position, forward, false);
        MyPlayer.Instance.playerInput.SetSpawnDirection(VectorExtensions.XZVector(-forward), 0f);
        Transform camera = PlayerCamera.Instance.transform;
        camera.position = this.transform.position - forward * 5f + Vector3.up * 5f;
        camera.LookAt(this.transform);
        GameManager.Instance.StartPlaying();
        UiManager.Instance.mapTile.StartAnimation();
        PlayerCamera.Instance.cameraState = PlayerCamera.ECameraState.Player3rd;
        this.blockObjectSpawns.transform.parent = null;
        this.blockObjectSpawns.AddComponent<DestroyObject>().time = 1f;
        A_PortalClosed?.Invoke();
        Destroy(this.gameObject);
    }

    IEnumerator DoPortalImpl()
    {
        A_PortalOpen?.Invoke();
        MyPlayer player = MyPlayer.Instance;
        Vector3 forward = this.transform.forward;
        player.Spawn(this.transform.position - forward * 3f, forward, false);
        this.playerStartPosition = player.transform.position;
        this.desiredPosition = this.playerStartPosition + forward * 6f;
        PlayerCamera.Instance.StartPortalCamera(this.portalRender);
        player.gameObject.SetActive(false);
        GameManager.Instance.cutscene = true;
        UiManager.Instance.cinematicBars.InstaShow();
        this.portalScale = this.portalRender.localScale;
        this.open = true;
        this.audioLoop.Play();
        yield return new WaitForSeconds(0.5f);
        yield return new WaitForSeconds(1f);
        yield return new WaitForSeconds(this.openTime);
        player = MyPlayer.Instance;
        player.gameObject.SetActive(true);
        this.movePlayer = true;
        player.playerRenderer.ForceMoving(true);
        player.PauseInventory(true);
        this.audioPassing.PlayDelayed(this.moveTime * 0.2f);
        this.Invoke("PassShake", this.moveTime * 0.2f + 0.1f);
        this.passingFx.gameObject.SetActive(true);
        this.passingFx.Play();
        yield return new WaitForSeconds(this.moveTime);
        this.movePlayer = false;
        MyPlayer.Instance.playerRenderer.ForceMoving(false);
        PlayerCamera.Instance.isPortalCameraFocusingPlayer = true;
        this.open = false;
        this.audioClose.Play();
        yield return new WaitForSeconds(this.openTime * 2f);
        this.audioLoop.Stop();
        A_PortalClosed?.Invoke();
        PlayerCamera.Instance.cameraState = PlayerCamera.ECameraState.Player3rd;
        GameManager.Instance.StartPlaying();
        MyPlayer.Instance.PauseInventory(false);
        UiManager.Instance.mapTile.StartAnimation();
        GameManager.Instance.cutscene = false;
        UiManager.Instance.cinematicBars.Hide();
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }

    public sealed partial class _DoPortal_d__12
    {
        private IEnumerator body;
        bool IEnumerator.MoveNext()
        {
            this.body ??= this.__4__this.DoPortalImpl();
            if (!this.body.MoveNext()) return false;
            this.__2__current = this.body.Current;
            return true;
        }
    }
}
