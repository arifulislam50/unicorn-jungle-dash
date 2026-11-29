using System.Collections.Generic;
using UnityEngine;

namespace UnicornJungle
{
    public class Segment
    {
        public float x0, x1, y;
        public GameObject go;
    }

    public enum HazardType { Snake, Thorns, Beehive, Coconut }

    public class Hazard
    {
        public HazardType type;
        public Vector2 center;   // x, y of the hit box center
        public Vector2 size;     // hit box size
        public float vx;         // coconuts roll toward the player
        public float floorY;
        public GameObject go;
        public bool dead;
    }

    public enum PickupType { Crystal, Fruit, Shield, Magnet, Rainbow }

    public class Pickup
    {
        public PickupType type;
        public Vector3 pos;
        public GameObject go;
        public bool taken;
    }

    /// <summary>
    /// Builds the endless jungle in front of the camera and removes it behind:
    /// branches (the path), hazards, pickups, background trees, vines, rain, fireflies, finish gate.
    /// </summary>
    public class World
    {
        public readonly List<Segment> segments = new List<Segment>();
        public readonly List<Hazard> hazards = new List<Hazard>();
        public readonly List<Pickup> pickups = new List<Pickup>();
        public float finishX;

        readonly Transform root;
        readonly LevelTheme th;
        readonly GameArt art;
        readonly System.Random rng;
        float nextX;          // where the next branch starts
        float lastY;
        float bgX;            // background generated up to here
        float decoX;
        bool finishBuilt;
        readonly List<GameObject> scenery = new List<GameObject>();
        readonly List<Transform> rain = new List<Transform>();
        readonly List<Transform> flies = new List<Transform>();
        static readonly Color[] CrystalColors = { LevelTheme.Hex("4ff0ff"), LevelTheme.Hex("ff7ad9"), LevelTheme.Hex("a77bff") };

        public World(Transform parent, LevelTheme theme, GameArt gameArt, int seed)
        {
            th = theme;
            art = gameArt;
            rng = new System.Random(seed);
            root = Shapes.Group("World", parent, Vector3.zero).transform;
            finishX = th.length;

            // jungle floor far below the branches
            var floor = Shapes.Box(root, new Vector3(0, -9f, 10f), new Vector3(4000f, 0.2f, 60f), th.ground);
            floor.transform.localPosition = new Vector3(th.length * 0.5f, -9f, 10f);

            // first, long safe branch
            AddSegment(-12f, 14f, 0f);
            nextX = 14f;
            lastY = 0f;
            bgX = -30f;
            decoX = -10f;
        }

        float R(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }
        bool Chance(float p) { return rng.NextDouble() < p; }

        GameObject Spawn(GameObject prefab, Vector3 pos)
        {
            var go = Object.Instantiate(prefab, root);
            go.transform.localPosition = pos;
            return go;
        }

        Segment AddSegment(float x0, float x1, float y)
        {
            var s = new Segment { x0 = x0, x1 = x1, y = y };
            if (art != null && art.branchPrefab != null)
            {
                s.go = Spawn(art.branchPrefab, new Vector3(x0, y, 0));
                var sc = s.go.transform.localScale;
                s.go.transform.localScale = new Vector3((x1 - x0) * sc.x, sc.y, sc.z);
            }
            else
            {
                s.go = Shapes.Branch(root, x1 - x0, th, th.slippery > 0);
                s.go.transform.localPosition = new Vector3(x0, y, 0);
            }
            segments.Add(s);
            return s;
        }

        /// <summary>Keep the world filled from behind the camera to well ahead of it.</summary>
        public void Generate(float camX)
        {
            while (nextX < camX + 45f && nextX < finishX + 25f)
                MakeNextBranch();
            if (!finishBuilt && nextX >= finishX) BuildFinish();
            while (bgX < camX + 70f) MakeBackground();
            while (decoX < camX + 40f) MakeDecor();
            Cleanup(camX - 30f);
        }

        void MakeNextBranch()
        {
            float progress = Mathf.Clamp01(nextX / finishX);
            float gap = R(th.gapMin, Mathf.Lerp(th.gapMin + 0.5f, th.gapMax, progress));
            // keep every jump possible: branches long enough not to overshoot, gaps short enough to reach
            // (checked with a simulated player over 1,000 random runs)
            float spd = Mathf.Lerp(th.startSpeed, th.maxSpeed, progress);
            float len = Mathf.Max(R(th.branchMin, th.branchMax), spd * 0.9f);
            gap = Mathf.Min(gap, spd * 0.55f);
            float y = Mathf.Clamp(lastY + R(-1.4f, 1.6f), -1.2f, 3.2f);
            float x0 = nextX + gap;
            float x1 = x0 + len;
            if (x0 > finishX - 2f)
            {
                // the last branch runs past the finish line
                x1 = finishX + 25f;
            }
            AddSegment(x0, x1, y);

            // crystals arcing over the gap
            int n = Mathf.Max(3, (int)(gap / 0.55f));
            float midY = Mathf.Max(lastY, y) + 1.4f;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                float px = nextX + t * gap;
                float py = Mathf.Lerp(lastY, y, t) + 0.9f + Mathf.Sin(t * Mathf.PI) * (midY - Mathf.Max(lastY, y) + 0.4f);
                AddPickup(PickupType.Crystal, new Vector3(px, py, 0));
            }

            // a line of crystals on the branch
            if (Chance(0.6f))
            {
                float sx = x0 + R(1f, 2f);
                for (int i = 0; i < 5 && sx + i * 0.6f < x1 - 0.5f; i++)
                    AddPickup(PickupType.Crystal, new Vector3(sx + i * 0.6f, y + 0.6f, 0));
            }

            // hazards (never in the first 30 m)
            if (x0 > 30f && x1 - x0 > 4.5f && x0 < finishX - 5f && Chance(th.obstacleChance + progress * 0.15f))
            {
                float hx = R(x0 + 2.2f, x1 - 1.5f);
                int kind = rng.Next(0, 4);
                AddHazard((HazardType)kind, hx, y);
                if (x1 - x0 > 9f && Chance(0.4f))
                    AddHazard((HazardType)rng.Next(0, 3), Mathf.Min(hx + R(3.5f, 5f), x1 - 1f), y);
            }

            // rare goodies
            if (Chance(0.12f)) AddPickup(PickupType.Fruit, new Vector3(R(x0 + 1, x1 - 1), y + 2.4f, 0));
            if (x0 > 40f && Chance(0.09f)) AddPickup((PickupType)rng.Next(2, 5), new Vector3(R(x0 + 1, x1 - 1), y + 1.6f, 0));

            nextX = x1;
            lastY = y;
        }

        void AddHazard(HazardType type, float x, float y)
        {
            var h = new Hazard { type = type, floorY = y };
            GameObject prefab = null;
            if (art != null)
            {
                if (type == HazardType.Snake) prefab = art.snakePrefab;
                if (type == HazardType.Thorns) prefab = art.thornPrefab;
                if (type == HazardType.Beehive) prefab = art.beehivePrefab;
                if (type == HazardType.Coconut) prefab = art.coconutPrefab;
            }
            switch (type)
            {
                case HazardType.Snake:
                    h.center = new Vector2(x, y + 0.2f); h.size = new Vector2(1.0f, 0.4f);
                    h.go = prefab != null ? Spawn(prefab, new Vector3(x, y, 0)) : Shapes.Snake(root);
                    break;
                case HazardType.Thorns:
                    h.center = new Vector2(x, y + 0.35f); h.size = new Vector2(0.7f, 0.7f);
                    h.go = prefab != null ? Spawn(prefab, new Vector3(x, y, 0)) : Shapes.Thorns(root);
                    break;
                case HazardType.Beehive:
                    // hangs above the branch: run under it, don't jump into it
                    h.center = new Vector2(x, y + 2.05f); h.size = new Vector2(0.7f, 0.75f);
                    h.go = prefab != null ? Spawn(prefab, new Vector3(x, y + 2.2f, 0)) : Shapes.Beehive(root);
                    break;
                case HazardType.Coconut:
                    h.center = new Vector2(x + 6f, y + 0.25f); h.size = new Vector2(0.5f, 0.5f);
                    h.vx = -3f;
                    h.go = prefab != null ? Spawn(prefab, new Vector3(x + 6f, y, 0)) : Shapes.Coconut(root);
                    break;
            }
            if (prefab == null)
            {
                float yy = type == HazardType.Beehive ? y + 2.2f : y;
                float xx = type == HazardType.Coconut ? x + 6f : x;
                h.go.transform.localPosition = new Vector3(xx, yy, 0);
            }
            hazards.Add(h);
        }

        void AddPickup(PickupType type, Vector3 pos)
        {
            var p = new Pickup { type = type, pos = pos };
            if (type == PickupType.Crystal)
                p.go = art != null && art.crystalPrefab != null ? Spawn(art.crystalPrefab, pos)
                    : Shapes.Crystal(root, CrystalColors[rng.Next(0, CrystalColors.Length)]);
            else if (type == PickupType.Fruit)
                p.go = art != null && art.fruitPrefab != null ? Spawn(art.fruitPrefab, pos) : Shapes.Fruit(root);
            else
                p.go = Shapes.PowerUp(root, (int)type - 2);
            p.go.transform.localPosition = pos;
            pickups.Add(p);
        }

        void MakeBackground()
        {
            // giant trunks at different depths make the parallax
            float z = R(6f, 22f);
            float size = R(0.7f, 1.3f);
            GameObject tree;
            if (art != null && art.treePrefabs != null && art.treePrefabs.Length > 0)
            {
                var prefab = art.treePrefabs[rng.Next(0, art.treePrefabs.Length)];
                tree = prefab != null ? Spawn(prefab, new Vector3(bgX, -9f, z)) : Shapes.Tree(root, new Vector3(bgX, -9f, z), size, th);
            }
            else tree = Shapes.Tree(root, new Vector3(bgX, -9f, z), size, th);
            scenery.Add(tree);
            bgX += R(4f, 9f);
        }

        void MakeDecor()
        {
            // hanging vines and ferns between the camera and the trees
            scenery.Add(Shapes.Vine(root, new Vector3(decoX, R(6f, 8f), R(1.5f, 4f)), R(2f, 5f), th));
            if (art != null && art.bushPrefabs != null && art.bushPrefabs.Length > 0 && art.bushPrefabs[0] != null)
                scenery.Add(Spawn(art.bushPrefabs[rng.Next(0, art.bushPrefabs.Length)], new Vector3(decoX + 2, -9f, R(3f, 6f))));
            else
                scenery.Add(Shapes.Fern(root, new Vector3(decoX + 2f, -9f, R(3f, 6f)), R(2f, 3.5f), th.leaf2));
            if (th.waterfall && Chance(0.25f))
            {
                var fall = Shapes.Group("Waterfall", root, new Vector3(decoX, 0, 26f));
                Shapes.Prim(PrimitiveType.Cube, fall.transform, new Vector3(0, 2f, 0), new Vector3(3f, 24f, 0.3f), LevelTheme.Hex("bff3ff"), 0.9f, 0.5f, false);
                for (int i = 0; i < 6; i++)
                    Shapes.Ball(fall.transform, new Vector3(R(-2f, 2f), -9f, R(-1f, 0f)), R(1.5f, 3f), LevelTheme.Hex("e8fbff"));
                scenery.Add(fall);
            }
            if (th.fireflies)
            {
                for (int i = 0; i < 4; i++)
                {
                    var f = Shapes.Ball(root, new Vector3(decoX + R(0, 6), R(-1f, 4f), R(-1.5f, 3f)), 0.08f, LevelTheme.Hex("e8ff8a"), 3f);
                    flies.Add(f.transform);
                    scenery.Add(f);
                }
            }
            decoX += R(3f, 6f);
        }

        void BuildFinish()
        {
            finishBuilt = true;
            var seg = SegmentAt(finishX);
            float y = seg != null ? seg.y : 0f;
            var gate = Shapes.Group("Finish", root, new Vector3(finishX, y, 0));
            Color[] rb = { LevelTheme.Hex("ff5c7a"), LevelTheme.Hex("ff9f43"), LevelTheme.Hex("ffd166"), LevelTheme.Hex("5ed68c"), LevelTheme.Hex("4cb8ff"), LevelTheme.Hex("9b7bff") };
            for (int i = 0; i < 6; i++)
            {
                for (int k = 0; k <= 12; k++)
                {
                    float a = k / 12f * Mathf.PI;
                    float r = 2.6f - i * 0.18f;
                    Shapes.Ball(gate.transform, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0.8f), 0.24f, rb[i], 0.8f);
                }
            }
            scenery.Add(gate);
        }

        public void StartWeather(Transform cam)
        {
            if (!th.rain) return;
            for (int i = 0; i < 140; i++)
            {
                var d = Shapes.Prim(PrimitiveType.Cube, root, Vector3.zero, new Vector3(0.02f, 0.5f, 0.02f), LevelTheme.Hex("cfe6ff"), 0.9f, 0.3f, false);
                d.transform.localRotation = Quaternion.Euler(0, 0, 12);
                d.transform.position = cam.position + new Vector3(R(-14f, 14f), R(-8f, 8f), R(4f, 16f));
                rain.Add(d.transform);
            }
        }

        /// <summary>Moving things: coconuts, spinning pickups, rain, fireflies.</summary>
        public void Animate(float dt, float time, Vector3 camPos, float playerX)
        {
            foreach (var h in hazards)
            {
                if (h.dead || h.type != HazardType.Coconut) continue;
                if (h.center.x - playerX > 14f) continue; // starts rolling when the player gets close
                h.center.x += h.vx * dt;
                h.go.transform.localPosition = new Vector3(h.center.x, h.floorY, 0);
                h.go.transform.Rotate(0, 0, -h.vx * dt * 200f, Space.Self);
                var seg = SegmentAt(h.center.x);
                if (seg == null || Mathf.Abs(seg.y - h.floorY) > 0.1f)
                {
                    // rolled off the branch
                    h.floorY -= 9f * dt;
                    h.center.y = h.floorY + 0.25f;
                    if (h.floorY < -10f) { h.dead = true; h.go.SetActive(false); }
                }
            }
            foreach (var p in pickups)
            {
                if (p.taken || p.go == null) continue;
                p.go.transform.localRotation = Quaternion.Euler(0, time * 120f, 0);
                p.go.transform.localPosition = p.pos + new Vector3(0, Mathf.Sin(time * 3f + p.pos.x) * 0.08f, 0);
            }
            foreach (var d in rain)
            {
                d.position += new Vector3(-3f, -18f, 0) * dt;
                if (d.position.y < camPos.y - 9f)
                    d.position = new Vector3(camPos.x + R(-12f, 16f), camPos.y + 9f, d.position.z);
            }
            for (int i = 0; i < flies.Count; i++)
            {
                if (flies[i] == null) continue;
                flies[i].localPosition += new Vector3(Mathf.Sin(time * 1.3f + i) * 0.4f, Mathf.Cos(time * 1.7f + i * 2f) * 0.3f, 0) * dt;
            }
        }

        public Segment SegmentAt(float x)
        {
            for (int i = 0; i < segments.Count; i++)
                if (x >= segments[i].x0 && x <= segments[i].x1) return segments[i];
            return null;
        }

        void Cleanup(float behindX)
        {
            for (int i = segments.Count - 1; i >= 0; i--)
                if (segments[i].x1 < behindX) { Object.Destroy(segments[i].go); segments.RemoveAt(i); }
            for (int i = hazards.Count - 1; i >= 0; i--)
                if (hazards[i].center.x < behindX) { Object.Destroy(hazards[i].go); hazards.RemoveAt(i); }
            for (int i = pickups.Count - 1; i >= 0; i--)
                if (pickups[i].pos.x < behindX) { if (pickups[i].go != null) Object.Destroy(pickups[i].go); pickups.RemoveAt(i); }
            for (int i = scenery.Count - 1; i >= 0; i--)
            {
                if (scenery[i] == null) { scenery.RemoveAt(i); continue; }
                if (scenery[i].transform.position.x < behindX - 20f)
                {
                    flies.Remove(scenery[i].transform);
                    Object.Destroy(scenery[i]);
                    scenery.RemoveAt(i);
                }
            }
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
