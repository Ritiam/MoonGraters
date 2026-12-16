using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CheeseGame.Art
{
    /// <summary>
    /// Procedural meshes with a cache. Every mesh gets smoothed normals in UV3 so the outlines
    /// don't split open at hard edges.
    /// Unit sizes: Primitive like Unity (cube 1, sphere 1, cylinder/capsule 1 x 2 x 1),
    /// everything else has diameter 1 / height 1.
    /// </summary>
    public static class CheeseMeshes
    {
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        static string F(float f) => f.ToString("0.###", CultureInfo.InvariantCulture);
        static string V(Vector2 v) => F(v.x) + "x" + F(v.y);

        static Mesh Cached(string key, Func<Mesh> build)
        {
            if (Cache.TryGetValue(key, out var m) && m != null) return m;
            m = build();
            m.name = key;
            BakeSmoothNormalsToUV3(m);
            m.RecalculateBounds();
            Cache[key] = m;
            return m;
        }

        public static Mesh Primitive(PrimitiveType type)
        {
            return Cached("Prim_" + type, () =>
            {
                var go = GameObject.CreatePrimitive(type);
                var copy = Object.Instantiate(go.GetComponent<MeshFilter>().sharedMesh);
                Object.DestroyImmediate(go);
                return copy;
            });
        }

        /// <summary>Torus in the XZ plane (axis = Y). Major radius 0.5 → scale 2r.</summary>
        public static Mesh Torus(float major, float minor, int segU = 36, int segV = 12)
        {
            return Cached("Torus_" + F(major) + "_" + F(minor), () =>
            {
                var mb = new MB();
                for (int i = 0; i <= segU; i++)
                {
                    float u = i / (float)segU * Mathf.PI * 2f;
                    var dir = new Vector3(Mathf.Cos(u), 0f, Mathf.Sin(u));
                    for (int j = 0; j <= segV; j++)
                    {
                        float w = j / (float)segV * Mathf.PI * 2f;
                        Vector3 n = dir * Mathf.Cos(w) + Vector3.up * Mathf.Sin(w);
                        mb.Add(dir * major + n * minor, n);
                    }
                }
                int row = segV + 1;
                for (int i = 0; i < segU; i++)
                    for (int j = 0; j < segV; j++)
                    {
                        int a = i * row + j, b = (i + 1) * row + j, c = (i + 1) * row + j + 1, d = i * row + j + 1;
                        mb.STri(a, b, c);
                        mb.STri(a, c, d);
                    }
                return mb.Build();
            });
        }

        /// <summary>Closed hemisphere: radius 0.5, base at y=0, top at y=0.5.</summary>
        public static Mesh Hemisphere(int seg = 28, int rings = 10)
        {
            return Cached("Hemisphere_" + seg + "_" + rings, () =>
            {
                var mb = new MB();
                const float r = 0.5f;
                for (int i = 0; i <= rings; i++)
                {
                    float phi = i / (float)rings * Mathf.PI * 0.5f;
                    float y = Mathf.Sin(phi), rad = Mathf.Cos(phi);
                    for (int j = 0; j <= seg; j++)
                    {
                        float th = j / (float)seg * Mathf.PI * 2f;
                        var n = new Vector3(Mathf.Cos(th) * rad, y, Mathf.Sin(th) * rad);
                        mb.Add(n * r, n);
                    }
                }
                int row = seg + 1;
                for (int i = 0; i < rings; i++)
                    for (int j = 0; j < seg; j++)
                    {
                        int a = i * row + j, b = a + 1, c = a + row + 1, d = a + row;
                        mb.STri(a, b, c);
                        mb.STri(a, c, d);
                    }
                for (int j = 0; j < seg; j++)
                {
                    float t0 = j / (float)seg * Mathf.PI * 2f, t1 = (j + 1) / (float)seg * Mathf.PI * 2f;
                    mb.Tri(Vector3.zero, new Vector3(Mathf.Cos(t0) * r, 0f, Mathf.Sin(t0) * r),
                        new Vector3(Mathf.Cos(t1) * r, 0f, Mathf.Sin(t1) * r), Vector3.down);
                }
                return mb.Build();
            });
        }

        /// <summary>Cone: base radius 0.5 at y=0, apex at y=1.</summary>
        public static Mesh Cone(int seg = 18)
        {
            return Cached("Cone_" + seg, () =>
            {
                var mb = new MB();
                const float r = 0.5f, h = 1f;
                for (int j = 0; j < seg; j++)
                {
                    float t0 = j / (float)seg * Mathf.PI * 2f, t1 = (j + 1) / (float)seg * Mathf.PI * 2f;
                    var p0 = new Vector3(Mathf.Cos(t0) * r, 0f, Mathf.Sin(t0) * r);
                    var p1 = new Vector3(Mathf.Cos(t1) * r, 0f, Mathf.Sin(t1) * r);
                    int a = mb.Add(p0, ConeNormal(t0, r, h));
                    int b = mb.Add(p1, ConeNormal(t1, r, h));
                    int c = mb.Add(new Vector3(0f, h, 0f), ConeNormal((t0 + t1) * 0.5f, r, h));
                    mb.STri(a, b, c);
                    mb.Tri(Vector3.zero, p0, p1, Vector3.down);
                }
                return mb.Build();
            });
        }

        /// <summary>Faceted crystal: hexagonal prism with a pointed top. Base radius 0.5 at y=0, height 1.</summary>
        public static Mesh Crystal(int sides = 6)
        {
            return Cached("Crystal_" + sides, () =>
            {
                var mb = new MB();
                const float r0 = 0.5f, r1 = 0.42f, body = 0.68f, top = 1f;
                var apex = new Vector3(0f, top, 0f);
                for (int s = 0; s < sides; s++)
                {
                    float t0 = s / (float)sides * Mathf.PI * 2f, t1 = (s + 1) / (float)sides * Mathf.PI * 2f;
                    var d0 = new Vector3(Mathf.Cos(t0), 0f, Mathf.Sin(t0));
                    var d1 = new Vector3(Mathf.Cos(t1), 0f, Mathf.Sin(t1));
                    Vector3 mid = ((d0 + d1) * 0.5f).normalized;
                    Vector3 p0 = d0 * r0, p1 = d1 * r0;
                    Vector3 q0 = d0 * r1 + Vector3.up * body, q1 = d1 * r1 + Vector3.up * body;
                    mb.Quad(p0, p1, q1, q0, mid);
                    mb.Tri(q0, q1, apex, mid + Vector3.up * 0.8f);
                    mb.Tri(Vector3.zero, p0, p1, Vector3.down);
                }
                return mb.Build();
            });
        }

        /// <summary>Triangular prism: cross-section a,b,c in XY (range -0.5..0.5), extruded along Z from -0.5 to 0.5.</summary>
        public static Mesh Prism(Vector2 a, Vector2 b, Vector2 c)
        {
            return Cached("Prism_" + V(a) + "_" + V(b) + "_" + V(c), () =>
            {
                var mb = new MB();
                mb.Tri(P3(a, -0.5f), P3(b, -0.5f), P3(c, -0.5f), Vector3.back);
                mb.Tri(P3(a, 0.5f), P3(b, 0.5f), P3(c, 0.5f), Vector3.forward);
                Vector2 centroid = (a + b + c) / 3f;
                PrismSide(mb, a, b, centroid);
                PrismSide(mb, b, c, centroid);
                PrismSide(mb, c, a, centroid);
                return mb.Build();
            });
        }

        /// <summary>
        /// Cylinder sector (cheese wheel / wedge). Radius 0.5, height 1 (y -0.5..0.5).
        /// Angles in degrees, direction(θ) = (cos θ, 0, sin θ). sideOnly = curved outer surface only (rind).
        /// </summary>
        public static Mesh CylinderSector(float startDeg, float endDeg, int seg = 32, bool sideOnly = false)
        {
            return Cached("Sector_" + F(startDeg) + "_" + F(endDeg) + "_" + seg + (sideOnly ? "_side" : ""), () =>
            {
                var mb = new MB();
                const float r = 0.5f, y0 = -0.5f, y1 = 0.5f;
                Vector3 up = Vector3.up;
                bool full = endDeg - startDeg >= 359.9f;
                for (int i = 0; i < seg; i++)
                {
                    float t0 = Mathf.Lerp(startDeg, endDeg, i / (float)seg) * Mathf.Deg2Rad;
                    float t1 = Mathf.Lerp(startDeg, endDeg, (i + 1) / (float)seg) * Mathf.Deg2Rad;
                    var d0 = new Vector3(Mathf.Cos(t0), 0f, Mathf.Sin(t0));
                    var d1 = new Vector3(Mathf.Cos(t1), 0f, Mathf.Sin(t1));
                    int a = mb.Add(d0 * r + up * y0, d0);
                    int b = mb.Add(d1 * r + up * y0, d1);
                    int c = mb.Add(d1 * r + up * y1, d1);
                    int d = mb.Add(d0 * r + up * y1, d0);
                    mb.STri(a, b, c);
                    mb.STri(a, c, d);
                    if (sideOnly) continue;
                    mb.Tri(up * y1, d0 * r + up * y1, d1 * r + up * y1, Vector3.up);
                    mb.Tri(up * y0, d0 * r + up * y0, d1 * r + up * y0, Vector3.down);
                }
                if (!full && !sideOnly)
                {
                    float s = startDeg * Mathf.Deg2Rad, e = endDeg * Mathf.Deg2Rad;
                    var ds = new Vector3(Mathf.Cos(s), 0f, Mathf.Sin(s));
                    var de = new Vector3(Mathf.Cos(e), 0f, Mathf.Sin(e));
                    var ns = new Vector3(Mathf.Sin(s), 0f, -Mathf.Cos(s));   // outward at the start cut
                    var ne = new Vector3(-Mathf.Sin(e), 0f, Mathf.Cos(e));   // outward at the end cut
                    mb.Quad(up * y0, ds * r + up * y0, ds * r + up * y1, up * y1, ns);
                    mb.Quad(up * y0, de * r + up * y0, de * r + up * y1, up * y1, ne);
                }
                return mb.Build();
            });
        }

        /// <summary>Averages the normals of all vertices at the same position and writes them into UV3.</summary>
        public static void BakeSmoothNormalsToUV3(Mesh m)
        {
            var verts = m.vertices;
            var normals = m.normals;
            if (normals == null || normals.Length != verts.Length)
            {
                m.RecalculateNormals();
                normals = m.normals;
            }
            var sum = new Dictionary<Vector3Int, Vector3>();
            for (int i = 0; i < verts.Length; i++)
            {
                var k = PosKey(verts[i]);
                sum.TryGetValue(k, out var s);
                sum[k] = s + normals[i];
            }
            var smooth = new List<Vector3>(verts.Length);
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 n = sum[PosKey(verts[i])];
                smooth.Add(n.sqrMagnitude > 1e-8f ? n.normalized : normals[i]);
            }
            m.SetUVs(3, smooth);
        }

        static Vector3 ConeNormal(float t, float r, float h) => new Vector3(Mathf.Cos(t) * h, r, Mathf.Sin(t) * h).normalized;

        static Vector3 P3(Vector2 p, float z) => new Vector3(p.x, p.y, z);

        static void PrismSide(MB mb, Vector2 p, Vector2 q, Vector2 centroid)
        {
            Vector2 e = q - p;
            var nrm = new Vector2(e.y, -e.x);
            if (Vector2.Dot(nrm, (p + q) * 0.5f - centroid) < 0f) nrm = -nrm;
            mb.Quad(P3(p, -0.5f), P3(q, -0.5f), P3(q, 0.5f), P3(p, 0.5f), new Vector3(nrm.x, nrm.y, 0f));
        }

        static Vector3Int PosKey(Vector3 v) => new Vector3Int(
            Mathf.RoundToInt(v.x * 10000f), Mathf.RoundToInt(v.y * 10000f), Mathf.RoundToInt(v.z * 10000f));

        /// <summary>Small mesh builder. Triangles orient themselves to the given outward direction.</summary>
        class MB
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<int> t = new List<int>();

            public int Add(Vector3 p, Vector3 normal)
            {
                v.Add(p);
                n.Add(normal);
                return v.Count - 1;
            }

            /// <summary>Triangle from existing (smooth) vertices; orientation from the vertex normals.</summary>
            public void STri(int a, int b, int c)
            {
                Vector3 face = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
                if (Vector3.Dot(face, n[a] + n[b] + n[c]) < 0f) { t.Add(a); t.Add(c); t.Add(b); }
                else { t.Add(a); t.Add(b); t.Add(c); }
            }

            /// <summary>Flat triangle with its own vertices, facing outward.</summary>
            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
            {
                Vector3 face = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(face, outward) < 0f)
                {
                    var tmp = b; b = c; c = tmp;
                    face = -face;
                }
                Vector3 nn = face.sqrMagnitude > 1e-12f ? face.normalized : outward.normalized;
                int i = Add(a, nn);
                Add(b, nn);
                Add(c, nn);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
            }

            /// <summary>Flat quad (a,b,c,d in cyclic order).</summary>
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
            {
                Tri(a, b, c, outward);
                Tri(a, c, d, outward);
            }

            public Mesh Build()
            {
                var m = new Mesh();
                if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
