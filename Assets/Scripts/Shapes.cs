using System.Collections.Generic;
using UnityEngine;

namespace UnicornJungle
{
    /// <summary>
    /// Builds simple stand-in models from Unity primitives, so the game runs before you add real art.
    /// Materials copy the project's default material, so this works in both the Built-in pipeline and URP.
    /// </summary>
    public static class Shapes
    {
        static Material baseMat;
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        static Mesh coneMesh;

        static Material BaseMaterial()
        {
            if (baseMat == null)
            {
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                baseMat = tmp.GetComponent<Renderer>().sharedMaterial;
                Object.Destroy(tmp);
            }
            return baseMat;
        }

        public static Material Mat(Color c, float smooth = 0.15f, float glow = 0f)
        {
            string key = ColorUtility.ToHtmlStringRGBA(c) + smooth.ToString("0.00") + glow.ToString("0.00");
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(BaseMaterial());
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (glow > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m.SetColor("_EmissionColor", c * glow);
            }
            cache[key] = m;
            return m;
        }

        public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color c,
            float smooth = 0.15f, float glow = 0f, bool shadows = true)
        {
            var go = GameObject.CreatePrimitive(type);
            var col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = Mat(c, smooth, glow);
            r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        public static GameObject Ball(Transform p, Vector3 pos, float d, Color c, float glow = 0f)
        {
            return Prim(PrimitiveType.Sphere, p, pos, Vector3.one * d, c, 0.2f, glow);
        }

        public static GameObject Box(Transform p, Vector3 pos, Vector3 size, Color c)
        {
            return Prim(PrimitiveType.Cube, p, pos, size, c);
        }

        /// <summary>Cylinder whose height is given in meters (Unity's cylinder is 2 units tall).</summary>
        public static GameObject Cyl(Transform p, Vector3 pos, float diameter, float height, Color c)
        {
            return Prim(PrimitiveType.Cylinder, p, pos, new Vector3(diameter, height * 0.5f, diameter), c);
        }

        public static GameObject Cone(Transform p, Vector3 pos, float diameter, float height, Color c, float glow = 0f)
        {
            if (coneMesh == null) coneMesh = BuildCone(20);
            var go = new GameObject("Cone");
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(diameter, height, diameter);
            go.AddComponent<MeshFilter>().sharedMesh = coneMesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat(c, 0.3f, glow);
            return go;
        }

        static Mesh BuildCone(int seg)
        {
            // unit cone: base radius 0.5 at y = 0, tip at y = 1
            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                var b0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0, Mathf.Sin(a0) * 0.5f);
                var b1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0, Mathf.Sin(a1) * 0.5f);
                int s = verts.Count;
                verts.Add(b0); verts.Add(Vector3.up); verts.Add(b1);
                tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
                s = verts.Count;
                verts.Add(b0); verts.Add(b1); verts.Add(Vector3.zero);
                tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
            }
            var m = new Mesh();
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        public static GameObject Group(string name, Transform parent, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            return go;
        }

        // ---------------- stand-in models ----------------

        static readonly Color[] Rainbow =
        {
            LevelTheme.Hex("ff5c7a"), LevelTheme.Hex("ff9f43"), LevelTheme.Hex("ffd166"),
            LevelTheme.Hex("5ed68c"), LevelTheme.Hex("4cb8ff"), LevelTheme.Hex("9b7bff"),
        };

        /// <summary>A unicorn facing +X. Returns the root; legs and wings are named for animation.</summary>
        public static GameObject Unicorn(Transform parent, Color body)
        {
            var root = Group("Unicorn", parent, Vector3.zero);
            var t = root.transform;
            var gold = LevelTheme.Hex("ffc94a");
            Prim(PrimitiveType.Sphere, t, new Vector3(0, 0.95f, 0), new Vector3(1.15f, 0.7f, 0.62f), body, 0.3f);
            var neck = Cyl(t, new Vector3(0.5f, 1.3f, 0), 0.34f, 0.6f, body);
            neck.transform.localRotation = Quaternion.Euler(0, 0, -35);
            var head = Group("Head", t, new Vector3(0.78f, 1.62f, 0));
            Prim(PrimitiveType.Sphere, head.transform, Vector3.zero, new Vector3(0.5f, 0.46f, 0.42f), body, 0.3f);
            Prim(PrimitiveType.Sphere, head.transform, new Vector3(0.24f, -0.1f, 0), new Vector3(0.36f, 0.3f, 0.32f), body, 0.3f);
            Ball(head.transform, new Vector3(0.38f, -0.1f, 0.08f), 0.06f, LevelTheme.Hex("ff9fc0"));
            Ball(head.transform, new Vector3(0.38f, -0.1f, -0.08f), 0.06f, LevelTheme.Hex("ff9fc0"));
            foreach (float z in new[] { -0.19f, 0.19f })
            {
                Prim(PrimitiveType.Sphere, head.transform, new Vector3(0.1f, 0.05f, z), new Vector3(0.1f, 0.14f, 0.06f), LevelTheme.Hex("2a2140"), 0.8f);
                Ball(head.transform, new Vector3(0.13f, 0.09f, z * 1.08f), 0.035f, Color.white);
                var ear = Cone(head.transform, new Vector3(-0.08f, 0.2f, z * 0.7f), 0.12f, 0.2f, body);
                ear.transform.localRotation = Quaternion.Euler(z * 60f, 0, 10);
            }
            var horn = Cone(head.transform, new Vector3(0.05f, 0.2f, 0), 0.12f, 0.45f, gold, 0.4f);
            horn.transform.localRotation = Quaternion.Euler(0, 0, -25);
            for (int i = 0; i < 7; i++)
            {
                Prim(PrimitiveType.Sphere, t, new Vector3(0.62f - i * 0.1f, 1.88f - i * 0.12f, 0),
                    new Vector3(0.2f, 0.24f, 0.18f) * (1f - i * 0.04f), Rainbow[i % 6], 0.4f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                var wing = Group(s < 0 ? "WingL" : "WingR", t, new Vector3(0.05f, 1.2f, 0.25f * s));
                for (int k = 0; k < 3; k++)
                {
                    var f = Prim(PrimitiveType.Sphere, wing.transform, new Vector3(-0.1f - k * 0.16f, 0.12f + k * 0.08f, 0.15f * s + k * 0.12f * s),
                        new Vector3(0.45f - k * 0.08f, 0.1f, 0.32f), LevelTheme.Hex("fff6fb"), 0.3f);
                    f.transform.localRotation = Quaternion.Euler(0, 20 * s, 0);
                }
            }
            string[] legNames = { "LegFL", "LegFR", "LegBL", "LegBR" };
            Vector3[] legPos = { new Vector3(0.35f, 0.75f, 0.15f), new Vector3(0.35f, 0.75f, -0.15f), new Vector3(-0.38f, 0.75f, 0.15f), new Vector3(-0.38f, 0.75f, -0.15f) };
            for (int i = 0; i < 4; i++)
            {
                var pivot = Group(legNames[i], t, legPos[i]);
                Cyl(pivot.transform, new Vector3(0, -0.3f, 0), 0.15f, 0.6f, body);
                Cyl(pivot.transform, new Vector3(0, -0.63f, 0), 0.17f, 0.1f, gold);
            }
            for (int i = 0; i < 7; i++)
            {
                Prim(PrimitiveType.Sphere, t, new Vector3(-0.6f - i * 0.1f, 1.05f - i * i * 0.012f, 0),
                    Vector3.one * (0.22f - i * 0.015f), Rainbow[i % 6], 0.4f);
            }
            return root;
        }

        /// <summary>A mossy branch from x = 0 to x = length, top surface at y = 0.</summary>
        public static GameObject Branch(Transform parent, float length, LevelTheme th, bool wet)
        {
            var root = Group("Branch", parent, Vector3.zero);
            var t = root.transform;
            var log = Cyl(t, new Vector3(length * 0.5f, -0.33f, 0), 0.7f, length, th.trunk);
            log.transform.localRotation = Quaternion.Euler(0, 0, 90);
            var moss = Box(t, new Vector3(length * 0.5f, -0.03f, 0), new Vector3(length * 0.97f, 0.08f, 0.55f), th.moss);
            if (wet) moss.GetComponent<Renderer>().sharedMaterial = Mat(th.moss, 0.85f);
            Ball(t, new Vector3(0, -0.33f, 0), 0.72f, th.trunk * 1.15f);
            Ball(t, new Vector3(length, -0.33f, 0), 0.72f, th.trunk * 1.15f);
            for (float x = 0.5f; x < length - 0.3f; x += 0.9f)
            {
                var ring = Cyl(t, new Vector3(x, -0.33f, 0), 0.74f, 0.05f, th.trunk * 0.75f);
                ring.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            for (float x = 0.3f; x < length - 0.2f; x += 0.45f)
                Prim(PrimitiveType.Sphere, t, new Vector3(x, 0.02f, 0.25f), new Vector3(0.26f, 0.12f, 0.16f), th.leaf2);
            for (float x = length * 0.2f; x < length; x += length * 0.3f)
                Leaves(t, new Vector3(x, -0.65f, 0.3f), th, 0.8f);
            return root;
        }

        public static void Leaves(Transform t, Vector3 p, LevelTheme th, float s)
        {
            for (int k = 0; k < 5; k++)
            {
                var lf = Prim(PrimitiveType.Sphere, t, p + new Vector3((k - 2) * 0.18f * s, -Mathf.Abs(k - 2) * 0.07f * s, 0),
                    new Vector3(0.5f, 0.1f, 0.3f) * s, k % 2 == 0 ? th.leaf1 : th.leaf2);
                lf.transform.localRotation = Quaternion.Euler(0, 0, (k - 2) * 20);
            }
        }

        public static GameObject Tree(Transform parent, Vector3 pos, float size, LevelTheme th)
        {
            var root = Group("Tree", parent, pos);
            var t = root.transform;
            Cyl(t, new Vector3(0, 8 * size, 0), 0.9f * size, 22 * size, th.trunk * 0.85f);
            for (int k = 0; k < 4; k++)
            {
                var r = Cone(t, new Vector3((k - 1.5f) * 0.5f * size, -3 * size, 0), 0.5f * size, 2.2f * size, th.trunk * 0.7f);
                r.transform.localRotation = Quaternion.Euler(0, 0, (k - 1.5f) * 25);
            }
            Ball(t, new Vector3(0, 19 * size, 0), 7f * size, th.leaf1);
            Ball(t, new Vector3(-2.2f * size, 18 * size, 0.8f), 5f * size, th.leaf2);
            Ball(t, new Vector3(2.4f * size, 18.5f * size, -0.6f), 5f * size, th.leaf2);
            return root;
        }

        public static GameObject Vine(Transform parent, Vector3 top, float length, LevelTheme th)
        {
            var root = Group("Vine", parent, top);
            var t = root.transform;
            for (float y = 0; y < length; y += 0.2f)
            {
                Ball(t, new Vector3(Mathf.Sin(y * 3f) * 0.05f, -y, 0), 0.09f, th.leaf1);
                if (((int)(y * 5)) % 3 == 1)
                {
                    var lf = Prim(PrimitiveType.Sphere, t, new Vector3(0.1f, -y, 0), new Vector3(0.22f, 0.07f, 0.16f), th.leaf2);
                    lf.transform.localRotation = Quaternion.Euler(0, 0, 25);
                }
            }
            return root;
        }

        public static GameObject Fern(Transform parent, Vector3 pos, float s, Color c)
        {
            var root = Group("Fern", parent, pos);
            for (int k = 0; k < 7; k++)
            {
                float a = -60 + k * 20;
                var fr = Box(root.transform, Vector3.zero, new Vector3(0.07f * s, 0.9f * s, 0.02f), c);
                fr.transform.localRotation = Quaternion.Euler(0, 0, -a);
                fr.transform.localPosition = fr.transform.localRotation * new Vector3(0, 0.45f * s, 0);
            }
            return root;
        }

        public static GameObject Snake(Transform parent)
        {
            var root = Group("Snake", parent, Vector3.zero);
            for (int k = 0; k < 9; k++)
                Ball(root.transform, new Vector3(-0.45f + k * 0.11f, 0.12f + Mathf.Sin(k * 0.9f) * 0.06f, Mathf.Sin(k * 1.4f) * 0.08f), 0.18f,
                    k % 2 == 0 ? LevelTheme.Hex("ff8a1f") : LevelTheme.Hex("ffd23f"));
            var head = Group("Head", root.transform, new Vector3(-0.55f, 0.3f, 0));
            Prim(PrimitiveType.Sphere, head.transform, Vector3.zero, new Vector3(0.26f, 0.2f, 0.2f), LevelTheme.Hex("ff8a1f"));
            Ball(head.transform, new Vector3(-0.06f, 0.05f, 0.08f), 0.05f, Color.black);
            Ball(head.transform, new Vector3(-0.06f, 0.05f, -0.08f), 0.05f, Color.black);
            return root;
        }

        public static GameObject Thorns(Transform parent)
        {
            var root = Group("Thorns", parent, Vector3.zero);
            Ball(root.transform, new Vector3(0, 0.35f, 0), 0.6f, LevelTheme.Hex("3d6b2a"));
            for (int k = 0; k < 10; k++)
            {
                float a = k * 36f;
                var sp = Cone(root.transform, new Vector3(0, 0.35f, 0), 0.12f, 0.5f, LevelTheme.Hex("e8553e"));
                sp.transform.localRotation = Quaternion.Euler(k % 2 == 0 ? 20 : -20, 0, a);
            }
            return root;
        }

        public static GameObject Beehive(Transform parent)
        {
            var root = Group("Beehive", parent, Vector3.zero);
            Box(root.transform, new Vector3(0, 1.0f, 0), new Vector3(0.03f, 2f, 0.03f), LevelTheme.Hex("5e361d"));
            for (int k = 0; k < 4; k++)
                Prim(PrimitiveType.Sphere, root.transform, new Vector3(0, -k * 0.17f, 0),
                    new Vector3(0.62f - Mathf.Abs(k - 1.5f) * 0.12f, 0.24f, 0.62f - Mathf.Abs(k - 1.5f) * 0.12f),
                    k % 2 == 0 ? LevelTheme.Hex("d9952a") : LevelTheme.Hex("f2b233"));
            for (int k = 0; k < 6; k++)
                Ball(root.transform, new Vector3(Mathf.Sin(k * 1.9f) * 0.55f, Mathf.Cos(k * 1.3f) * 0.35f - 0.2f, 0.3f), 0.07f, LevelTheme.Hex("2b2b33"));
            return root;
        }

        public static GameObject Coconut(Transform parent)
        {
            var root = Group("Coconut", parent, Vector3.zero);
            Ball(root.transform, new Vector3(0, 0.25f, 0), 0.5f, LevelTheme.Hex("6b4a2f"));
            Ball(root.transform, new Vector3(0.18f, 0.32f, 0.12f), 0.12f, LevelTheme.Hex("3a2616"));
            return root;
        }

        public static GameObject Crystal(Transform parent, Color c)
        {
            var root = Group("Crystal", parent, Vector3.zero);
            var g = Prim(PrimitiveType.Cube, root.transform, Vector3.zero, new Vector3(0.28f, 0.28f, 0.28f), c, 0.9f, 0.9f, false);
            g.transform.localRotation = Quaternion.Euler(45, 0, 45);
            return root;
        }

        public static GameObject Fruit(Transform parent)
        {
            var root = Group("Fruit", parent, Vector3.zero);
            Ball(root.transform, Vector3.zero, 0.42f, LevelTheme.Hex("ffb020"), 0.4f);
            Box(root.transform, new Vector3(0, 0.25f, 0), new Vector3(0.04f, 0.12f, 0.04f), LevelTheme.Hex("5e361d"));
            var leaf = Prim(PrimitiveType.Sphere, root.transform, new Vector3(0.08f, 0.28f, 0), new Vector3(0.16f, 0.05f, 0.1f), LevelTheme.Hex("2fa84a"));
            leaf.transform.localRotation = Quaternion.Euler(0, 0, -30);
            return root;
        }

        public static GameObject PowerUp(Transform parent, int kind)
        {
            // 0 shield, 1 magnet, 2 rainbow
            Color[] cols = { LevelTheme.Hex("5ad1ff"), LevelTheme.Hex("ff4f6e"), LevelTheme.Hex("ffd166") };
            var root = Group("PowerUp", parent, Vector3.zero);
            Ball(root.transform, Vector3.zero, 0.6f, cols[kind], 0.6f);
            Ball(root.transform, new Vector3(0.12f, 0.12f, -0.2f), 0.15f, Color.white, 1f);
            return root;
        }
    }
}
