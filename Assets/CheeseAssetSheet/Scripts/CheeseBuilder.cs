using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>Cheese textures (7 cubes), cheese variations (5 shapes) and the cheese planet.</summary>
    public static class CheeseBuilder
    {
        static readonly string[] TextureNames = { "Swiss", "SwissBigHoles", "Cream", "Blue", "Marbled", "Layered", "Melting" };
        static readonly string[] VariationNames = { "Wedge", "Triangle", "Wheel", "Slices", "Grated" };

        // =====================================================================
        public static Transform TextureCube(ShapeKit k, Transform parent, Vector3 pos, int type, float scale, Quaternion rot)
        {
            var P = k.P;
            var rng = new System.Random(2000 + type);
            int t = ((type % 7) + 7) % 7;
            var root = k.Group("CheeseCube_" + TextureNames[t], parent, pos, rot, scale);
            Vector3 one = Vector3.one;

            switch (t)
            {
                case 0: // Swiss, small holes
                    k.Box("Cube", root, Vector3.zero, one, P.cheeseYellow);
                    k.SurfaceSpots(root, Vector3.zero, one, P.cheeseHole, 4, 0.14f, 0.26f, rng);
                    break;
                case 1: // big holes
                    k.Box("Cube", root, Vector3.zero, one, Color.Lerp(P.cheeseYellow, P.cheeseOrange, 0.2f));
                    k.SurfaceSpots(root, Vector3.zero, one, P.cheeseHole, 2, 0.3f, 0.42f, rng);
                    break;
                case 2: // cream / Brie
                    k.Box("Cube", root, Vector3.zero, one, P.cheeseCream);
                    k.SurfaceSpots(root, Vector3.zero, one, Color.Lerp(P.cheeseCream, P.cheeseHole, 0.45f), 6, 0.05f, 0.1f, rng);
                    break;
                case 3: // blue cheese
                    k.Box("Cube", root, Vector3.zero, one, Color.Lerp(P.cheeseCream, Color.white, 0.35f));
                    k.SurfaceSpots(root, Vector3.zero, one, P.blueMold, 6, 0.08f, 0.2f, rng, 1.7f);
                    k.SurfaceSpots(root, Vector3.zero, one, Color.Lerp(P.blueMold, P.metalDark, 0.4f), 4, 0.04f, 0.08f, rng);
                    break;
                case 4: // marbled
                    k.Box("Cube", root, Vector3.zero, one, P.cheeseYellow);
                    k.SurfaceSpots(root, Vector3.zero, one, P.cheeseOrange, 3, 0.1f, 0.18f, rng, 3.2f);
                    k.SurfaceSpots(root, Vector3.zero, one, Color.Lerp(P.cheeseYellow, P.cheeseCream, 0.5f), 3, 0.06f, 0.12f, rng, 2.5f);
                    break;
                case 5: // layered
                {
                    Color a = P.cheeseOrange, b = Color.Lerp(P.cheeseYellow, P.cheeseOrange, 0.45f);
                    for (int i = 0; i < 3; i++)
                        k.Box("Layer", root, new Vector3(0f, -0.333f + i * 0.333f, 0f), new Vector3(1f, 0.333f, 1f), i % 2 == 0 ? a : b);
                    for (int i = 0; i < 2; i++)
                        k.Box("RindLine", root, new Vector3(0f, -0.1665f + i * 0.333f, 0f), new Vector3(1.01f, 0.035f, 1.01f), P.rind, default, 0f, 0f, false);
                    break;
                }
                default: // melting
                {
                    Color m = P.cheeseYellow;
                    k.Box("Cube", root, new Vector3(0f, -0.06f, 0f), new Vector3(1f, 0.88f, 1f), m, default, 0f, 0.35f);
                    k.Ball("MeltTop", root, new Vector3(0f, 0.38f, 0f), new Vector3(1.08f, 0.26f, 1.08f), m, default, 0f, 0.45f);
                    for (int i = 0; i < 7; i++)
                    {
                        int face = i % 4;
                        Vector3 n = face == 0 ? Vector3.back : face == 1 ? Vector3.right : face == 2 ? Vector3.forward : Vector3.left;
                        Vector3 tangent = Vector3.Cross(Vector3.up, n);
                        float along = ShapeKit.Rand(rng, -0.38f, 0.38f);
                        float len = ShapeKit.Rand(rng, 0.25f, 0.6f);
                        float d = ShapeKit.Rand(rng, 0.11f, 0.17f);
                        Vector3 p = n * 0.5f + tangent * along + Vector3.up * (0.36f - len * 0.5f);
                        k.Caps("Drip", root, p, d, len, m, default, 0f, 0.45f);
                    }
                    k.Ball("Puddle", root, new Vector3(0.1f, -0.5f, -0.1f), new Vector3(1.45f, 0.08f, 1.4f), m, default, 0f, 0.45f);
                    break;
                }
            }
            return root;
        }

        // =====================================================================
        public static Transform Variation(ShapeKit k, Transform parent, Vector3 pos, int type, float scale, Quaternion rot)
        {
            var P = k.P;
            var rng = new System.Random(3000 + type);
            int t = ((type % 5) + 5) % 5;
            var root = k.Group("Cheese_" + VariationNames[t], parent, pos, rot, scale);
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);

            switch (t)
            {
                case 0: // wedge (slice of a wheel)
                {
                    var g = k.Group("Wedge", root, new Vector3(-0.6f, 0f, -0.3f));
                    Sector(k, g, 0f, 55f, 1.1f, 0.8f, rng, 3);
                    break;
                }
                case 1: // classic triangle
                {
                    Vector2 A = new Vector2(-0.5f, -0.5f), B = new Vector2(0.5f, -0.5f), C = new Vector2(0.1f, 0.5f);
                    Vector3 sc = new Vector3(1.6f, 1.2f, 1.0f);
                    k.Make("Triangle", CheeseMeshes.Prism(A, B, C), root, Vector3.zero, sc, P.cheeseYellow, Quaternion.identity, 0f, 0f, true);
                    Vector2 centroid = (A + B + C) / 3f;
                    for (int side = -1; side <= 1; side += 2)
                        for (int i = 0; i < 3; i++)
                        {
                            float u = (float)rng.NextDouble(), v = (float)rng.NextDouble();
                            if (u + v > 1f) { u = 1f - u; v = 1f - v; }
                            Vector2 p2 = Vector2.Lerp(centroid, A + (B - A) * u + (C - A) * v, 0.7f);
                            float d = ShapeKit.Rand(rng, 0.14f, 0.24f);
                            var p = new Vector3(p2.x * sc.x, p2.y * sc.y, side * (0.5f * sc.z + 0.004f));
                            k.Make("Hole", sphere, root, p, new Vector3(d, d, d * 0.12f), P.cheeseHole,
                                Quaternion.LookRotation(new Vector3(0f, 0f, side)), 0f, 0f, false);
                        }
                    break;
                }
                case 2: // wheel with a slice cut out
                    Sector(k, root, 0f, 300f, 1.0f, 0.8f, rng, 4);
                    break;
                case 3: // slices
                {
                    float[] yaw = { 0f, 9f, -7f };
                    Vector3 size = new Vector3(1.3f, 0.13f, 1.3f);
                    for (int i = 0; i < 3; i++)
                    {
                        var s = k.Group("Slice", root, new Vector3(0f, -0.16f + i * 0.16f, 0f), Quaternion.Euler(0f, yaw[i], 0f), 1f);
                        k.Box("Slab", s, Vector3.zero, size, i % 2 == 0 ? P.cheeseYellow : Color.Lerp(P.cheeseYellow, P.cheeseOrange, 0.25f));
                        k.SurfaceSpots(s, Vector3.zero, size, P.cheeseHole, 4, 0.1f, 0.2f, rng, 1f, 0.12f, 1 << 2);
                    }
                    break;
                }
                default: // grated
                    for (int i = 0; i < 90; i++)
                    {
                        float y = Mathf.Pow((float)rng.NextDouble(), 1.6f) * 0.75f;
                        float maxR = 0.75f * (1f - y / 0.8f);
                        float rr = Mathf.Sqrt((float)rng.NextDouble()) * maxR;
                        float ang = ShapeKit.Rand(rng, 0f, Mathf.PI * 2f);
                        var p = new Vector3(Mathf.Cos(ang) * rr, y - 0.35f, Mathf.Sin(ang) * rr);
                        Color c = Color.Lerp(P.cheeseYellow, P.cheeseOrange, ShapeKit.Rand(rng, 0f, 0.35f));
                        k.Box("Shred", root, p, new Vector3(0.05f, 0.05f, ShapeKit.Rand(rng, 0.18f, 0.32f)), c,
                            new Vector3(ShapeKit.Rand(rng, -40f, 40f), ShapeKit.Rand(rng, 0f, 360f), ShapeKit.Rand(rng, -40f, 40f)), 0f, 0f, false);
                    }
                    break;
            }
            return root;
        }

        /// <summary>Cylinder sector with rind and holes on the top and the cut faces.</summary>
        static void Sector(ShapeKit k, Transform parent, float a0, float a1, float r, float h, System.Random rng, int holesPerFace)
        {
            var P = k.P;
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            k.Make("Cheese", CheeseMeshes.CylinderSector(a0, a1, 40), parent, Vector3.zero, new Vector3(r * 2f, h, r * 2f),
                P.cheeseYellow, Quaternion.identity, 0f, 0f, true);
            k.Make("Rind", CheeseMeshes.CylinderSector(a0, a1, 40, true), parent, Vector3.zero,
                new Vector3(r * 2f + 0.025f, h * 1.002f, r * 2f + 0.025f), P.rind, Quaternion.identity, 0f, 0f, false);

            // Holes on top
            for (int i = 0; i < holesPerFace; i++)
            {
                float ang = Mathf.Lerp(a0 + 8f, a1 - 8f, (float)rng.NextDouble()) * Mathf.Deg2Rad;
                float rr = ShapeKit.Rand(rng, 0.3f, 0.82f) * r;
                float d = ShapeKit.Rand(rng, 0.12f, 0.22f);
                var p = new Vector3(Mathf.Cos(ang) * rr, h * 0.5f + 0.004f, Mathf.Sin(ang) * rr);
                k.Make("Hole", sphere, parent, p, new Vector3(d, d, d * 0.12f), P.cheeseHole, Quaternion.LookRotation(Vector3.up), 0f, 0f, false);
            }

            if (a1 - a0 >= 359.9f) return;

            CutHoles(k, parent, a0, true, r, h, rng, holesPerFace);
            CutHoles(k, parent, a1, false, r, h, rng, holesPerFace);
        }

        static void CutHoles(ShapeKit k, Transform parent, float deg, bool isStart, float r, float h, System.Random rng, int holesPerFace)
        {
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            float t = deg * Mathf.Deg2Rad;
            var dir = new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t));
            Vector3 nrm = isStart ? new Vector3(Mathf.Sin(t), 0f, -Mathf.Cos(t)) : new Vector3(-Mathf.Sin(t), 0f, Mathf.Cos(t));
            for (int i = 0; i < holesPerFace; i++)
            {
                float rr = ShapeKit.Rand(rng, 0.2f, 0.85f) * r;
                float y = ShapeKit.Rand(rng, -0.28f, 0.28f) * h;
                float d = ShapeKit.Rand(rng, 0.1f, 0.2f);
                Vector3 p = dir * rr + Vector3.up * y + nrm * 0.004f;
                k.Make("Hole", sphere, parent, p, new Vector3(d, d, d * 0.12f), k.P.cheeseHole, Quaternion.LookRotation(nrm), 0f, 0f, false);
            }
        }

        // =====================================================================
        public static Transform Planet(ShapeKit k, Transform parent, Vector3 pos, float scale)
        {
            var P = k.P;
            var rng = new System.Random(4242);
            var root = k.Group("CheesePlanet", parent, pos, Quaternion.Euler(0f, -20f, 0f), scale);

            k.Ball("Planet", root, Vector3.zero, Vector3.one * 2f, P.cheeseYellow, default, 0.05f, 0.1f);
            Craters(k, root, 1f, 16, 0.18f, 0.5f, rng);

            var ring = k.Ring("Ring", root, Vector3.zero, 1.6f, 0.07f, Color.Lerp(P.cheeseYellow, P.cheeseCream, 0.45f),
                new Vector3(-22f, 0f, 16f), 0.15f);
            var ls = ring.transform.localScale;
            ring.transform.localScale = new Vector3(ls.x, ls.y * 0.35f, ls.z);

            Vector3[] moons = { new Vector3(1.9f, 1.4f, -0.3f), new Vector3(-1.75f, -1.45f, 0.2f), new Vector3(1.5f, -1.7f, -0.5f), new Vector3(-1.9f, 1.2f, 0.4f) };
            float[] sizes = { 0.45f, 0.38f, 0.3f, 0.26f };
            for (int i = 0; i < moons.Length; i++)
            {
                var m = k.Group("Moon", root, moons[i]);
                k.Ball("MoonBody", m, Vector3.zero, Vector3.one * sizes[i], P.cheeseYellow);
                Craters(k, m, sizes[i] * 0.5f, 3, sizes[i] * 0.15f, sizes[i] * 0.3f, rng);
            }
            return root;
        }

        /// <summary>Craters / holes on a sphere around the local origin, mostly on the side facing the camera.</summary>
        static void Craters(ShapeKit k, Transform parent, float radius, int count, float minD, float maxD, System.Random rng)
        {
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = Vector3.zero;
                for (int tries = 0; tries < 20 && dir.sqrMagnitude < 0.01f; tries++)
                    dir = new Vector3(ShapeKit.Rand(rng, -1f, 1f), ShapeKit.Rand(rng, -1f, 1f), ShapeKit.Rand(rng, -1f, 1f));
                if (dir.sqrMagnitude < 0.01f) dir = Vector3.back;
                dir.Normalize();
                if (dir.z > 0.3f) dir.z = -dir.z;
                dir.Normalize();
                float d = ShapeKit.Rand(rng, minD, maxD);
                k.Make("Crater", sphere, parent, dir * radius * 0.995f, new Vector3(d, d, d * 0.15f), k.P.cheeseHole,
                    Quaternion.LookRotation(dir), 0f, 0f, false);
            }
        }
    }
}
