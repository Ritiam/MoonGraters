using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>
    /// Building blocks for every asset: parts from meshes, materials from the style.
    /// Primitive conventions (cylinder/capsule height 2) are converted here, so builders
    /// always pass real sizes.
    /// </summary>
    public class ShapeKit
    {
        public readonly CheeseStyle style;
        public readonly CheeseMaterials mats;
        public CheesePalette P => style.palette;

        public ShapeKit(CheeseStyle style, CheeseMaterials mats)
        {
            this.style = style;
            this.mats = mats;
        }

        // ---------- Helpers ----------
        public static float Rand(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);
        public static Color Pick(Color[] arr, int i) => arr[((i % arr.Length) + arr.Length) % arr.Length];
        public Color Accent(int i) => Pick(P.suitAccents, i);

        // ---------- Groups ----------
        public Transform Group(string name, Transform parent, Vector3 localPos)
        {
            return Group(name, parent, localPos, Quaternion.identity, 1f);
        }

        public Transform Group(string name, Transform parent, Vector3 localPos, Quaternion rot, float scale)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = localPos;
            t.localRotation = rot;
            t.localScale = Vector3.one * scale;
            return t;
        }

        // ---------- Core ----------
        public GameObject Make(string name, Mesh mesh, Transform parent, Vector3 pos, Vector3 scale, Color color,
            Quaternion rot, float emission, float gloss, bool outline)
        {
            var go = new GameObject(name);
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localRotation = rot;
            t.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            var toon = mats.Toon(color, emission, gloss);
            mr.sharedMaterials = outline && style.outline ? new[] { toon, mats.Outline } : new[] { toon };
            return go;
        }

        public GameObject Glass(string name, Transform parent, Mesh mesh, Vector3 pos, Vector3 scale, Color tint,
            float alpha = 0.16f, Vector3 euler = default)
        {
            var go = new GameObject(name);
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(euler);
            t.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.sharedMaterial = mats.Glass(tint, alpha);
            return go;
        }

        // ---------- Shortcuts ----------
        public GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Cube), parent, pos, size, color, Quaternion.Euler(euler), emission, gloss, outline);

        /// <summary>Sphere/ellipsoid, size = diameter per axis.</summary>
        public GameObject Ball(string name, Transform parent, Vector3 pos, Vector3 size, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Sphere), parent, pos, size, color, Quaternion.Euler(euler), emission, gloss, outline);

        public GameObject Cyl(string name, Transform parent, Vector3 pos, float diameter, float height, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Cylinder), parent, pos, new Vector3(diameter, height * 0.5f, diameter),
                color, Quaternion.Euler(euler), emission, gloss, outline);

        /// <summary>Cylinder with full extents per axis (x, height, z).</summary>
        public GameObject CylS(string name, Transform parent, Vector3 pos, Vector3 size, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Cylinder), parent, pos, new Vector3(size.x, size.y * 0.5f, size.z),
                color, Quaternion.Euler(euler), emission, gloss, outline);

        public GameObject Caps(string name, Transform parent, Vector3 pos, float diameter, float height, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Capsule), parent, pos, new Vector3(diameter, height * 0.5f, diameter),
                color, Quaternion.Euler(euler), emission, gloss, outline);

        /// <summary>Capsule with full extents per axis (x, height, z).</summary>
        public GameObject CapsS(string name, Transform parent, Vector3 pos, Vector3 size, Color color,
            Vector3 euler = default, float emission = 0f, float gloss = 0f, bool outline = true)
            => Make(name, CheeseMeshes.Primitive(PrimitiveType.Capsule), parent, pos, new Vector3(size.x, size.y * 0.5f, size.z),
                color, Quaternion.Euler(euler), emission, gloss, outline);

        /// <summary>Ring (torus) with radius and tube thickness (tube radius), axis = Y.</summary>
        public GameObject Ring(string name, Transform parent, Vector3 pos, float radius, float tube, Color color,
            Vector3 euler = default, float emission = 0f, bool outline = true)
        {
            float minor = Mathf.Max(0.01f, Mathf.Round(tube / (2f * radius) * 100f) / 100f);
            return Make(name, CheeseMeshes.Torus(0.5f, minor), parent, pos, Vector3.one * radius * 2f, color,
                Quaternion.Euler(euler), emission, 0f, outline);
        }

        /// <summary>Strut / rod between two points.</summary>
        public GameObject Strut(string name, Transform parent, Vector3 a, Vector3 b, float diameter, Color color,
            float emission = 0f, bool outline = true)
        {
            Vector3 d = b - a;
            float len = Mathf.Max(d.magnitude, 1e-4f);
            var rot = Quaternion.FromToRotation(Vector3.up, d / len);
            return Make(name, CheeseMeshes.Primitive(PrimitiveType.Cylinder), parent, (a + b) * 0.5f,
                new Vector3(diameter, len * 0.5f, diameter), color, rot, emission, 0f, outline);
        }

        static readonly Vector3[] FaceNormals =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back
        };

        /// <summary>
        /// Flat spots on the faces of an axis-aligned box (holes, mould, marbling).
        /// faceMask bits: 0 +X, 1 -X, 2 +Y, 3 -Y, 4 +Z, 5 -Z.
        /// </summary>
        public void SurfaceSpots(Transform parent, Vector3 center, Vector3 size, Color color, int perFace,
            float minD, float maxD, System.Random rng, float stretch = 1f, float depth = 0.12f, int faceMask = 63)
        {
            var mesh = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            for (int f = 0; f < 6; f++)
            {
                if ((faceMask & (1 << f)) == 0) continue;
                Vector3 n = FaceNormals[f];
                Vector3 u = Mathf.Abs(n.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 v = Vector3.Cross(n, u);
                float halfN = Mathf.Abs(Vector3.Dot(size, n)) * 0.5f;
                float halfU = Mathf.Abs(Vector3.Dot(size, u)) * 0.5f;
                float halfV = Mathf.Abs(Vector3.Dot(size, v)) * 0.5f;
                for (int i = 0; i < perFace; i++)
                {
                    float d = Rand(rng, minD, maxD);
                    float r = d * 0.5f * Mathf.Max(1f, stretch);
                    float pu = Rand(rng, -1f, 1f) * Mathf.Max(0f, halfU - r);
                    float pv = Rand(rng, -1f, 1f) * Mathf.Max(0f, halfV - r);
                    Vector3 pos = center + n * (halfN + 0.004f) + u * pu + v * pv;
                    Quaternion rot = Quaternion.LookRotation(n, u) * Quaternion.Euler(0f, 0f, Rand(rng, 0f, 360f));
                    Make("Spot", mesh, parent, pos, new Vector3(d * stretch, d, d * depth), color, rot, 0f, 0f, false);
                }
            }
        }
    }
}
