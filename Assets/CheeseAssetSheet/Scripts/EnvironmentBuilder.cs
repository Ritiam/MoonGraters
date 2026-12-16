using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>
    /// Environment scene: cheese cliffs, crystals, domed habitat, satellite dish, antenna tower,
    /// glowing plant, supply crate. Each asset is its own group (easy to export separately).
    /// </summary>
    public static class EnvironmentBuilder
    {
        public static Transform Build(ShapeKit k, Transform parent, Vector3 pos, float scale, Quaternion rot)
        {
            var P = k.P;
            var rng = new System.Random(5150);
            var root = k.Group("Environment", parent, pos, rot, scale);

            k.CylS("Ground", root, new Vector3(0f, -0.2f, 0f), new Vector3(15f, 0.4f, 7.2f), P.ground);

            var cliffs = k.Group("CheeseCliffs", root, Vector3.zero);
            HoleyBlock(k, cliffs, new Vector3(-5.2f, 1.4f, 1.5f), new Vector3(2.6f, 2.8f, 1.8f), 8f, rng);
            HoleyBlock(k, cliffs, new Vector3(-3.3f, 1.0f, 2.0f), new Vector3(2.2f, 2.0f, 1.6f), -12f, rng);
            HoleyBlock(k, cliffs, new Vector3(-6.4f, 0.7f, 0.0f), new Vector3(1.6f, 1.4f, 1.4f), 20f, rng);
            HoleyBlock(k, cliffs, new Vector3(-1.7f, 0.6f, 2.4f), new Vector3(1.8f, 1.2f, 1.4f), 5f, rng);

            CrystalCluster(k, root, new Vector3(-2.4f, 0f, -1.3f), 5, rng);
            CrystalCluster(k, root, new Vector3(5.9f, 0f, -1.4f), 4, rng);
            CrystalCluster(k, root, new Vector3(-5.6f, 0f, -1.8f), 3, rng);
            CrystalCluster(k, root, new Vector3(5.3f, 0f, 1.9f), 4, rng);

            Habitat(k, root, new Vector3(0.6f, 0f, 1.0f));
            Dish(k, root, new Vector3(2.7f, 0f, 2.0f));
            Tower(k, root, new Vector3(3.8f, 0f, 2.5f));
            Crate(k, root, new Vector3(2.3f, 0f, -1.4f), -15f);
            GlowPlant(k, root, new Vector3(4.7f, 0f, 0.0f), rng);

            // Small cheese chunks and stones
            var scatter = k.Group("Scatter", root, Vector3.zero);
            for (int i = 0; i < 26; i++)
            {
                float u = ShapeKit.Rand(rng, 0f, 1f), a = ShapeKit.Rand(rng, 0f, Mathf.PI * 2f);
                var p = new Vector3(Mathf.Cos(a) * 7f * Mathf.Sqrt(u), 0f, Mathf.Sin(a) * 3.3f * Mathf.Sqrt(u));
                if (Blocked(p)) continue;
                float s = ShapeKit.Rand(rng, 0.15f, 0.35f);
                if (i % 3 == 0)
                    k.Ball("Rock", scatter, p + Vector3.up * s * 0.2f, new Vector3(s * 1.3f, s * 0.6f, s), P.rock);
                else
                    k.Box("Chunk", scatter, p + Vector3.up * s * 0.4f, Vector3.one * s,
                        Color.Lerp(P.cheeseYellow, P.cheeseOrange, ShapeKit.Rand(rng, 0f, 0.3f)),
                        new Vector3(ShapeKit.Rand(rng, -15f, 15f), ShapeKit.Rand(rng, 0f, 90f), ShapeKit.Rand(rng, -15f, 15f)));
            }
            return root;
        }

        static bool Blocked(Vector3 p)
        {
            if ((new Vector2(p.x - 0.6f, p.z - 1.0f)).magnitude < 2.3f) return true; // habitat
            if (p.x < -1f && p.z > 0.4f) return true;                              // cliffs
            if (p.x > 2.2f && p.x < 4.4f && p.z > 1.3f) return true;               // dish / tower
            return false;
        }

        // ---------------------------------------------------------------------
        static void HoleyBlock(ShapeKit k, Transform parent, Vector3 pos, Vector3 size, float yaw, System.Random rng)
        {
            var g = k.Group("CliffBlock", parent, pos, Quaternion.Euler(0f, yaw, 0f), 1f);
            k.Box("Block", g, Vector3.zero, size, k.P.cheeseYellow);
            int mask = (1 << 0) | (1 << 1) | (1 << 2) | (1 << 5); // +X, -X, top, front (-Z)
            k.SurfaceSpots(g, Vector3.zero, size, k.P.cheeseHole, 3, 0.25f, 0.55f, rng, 1f, 0.12f, mask);
            k.Ball("TopBump", g, new Vector3(size.x * 0.15f, size.y * 0.5f, 0f), new Vector3(size.x * 0.6f, size.y * 0.18f, size.z * 0.8f),
                Color.Lerp(k.P.cheeseYellow, k.P.cheeseCream, 0.15f));
        }

        static void CrystalCluster(ShapeKit k, Transform parent, Vector3 pos, int count, System.Random rng)
        {
            var g = k.Group("Crystals", parent, pos);
            var mesh = CheeseMeshes.Crystal();
            for (int i = 0; i < count; i++)
            {
                float big = i == 0 ? 1.4f : ShapeKit.Rand(rng, 0.6f, 1.1f);
                Vector3 off = i == 0 ? Vector3.zero : new Vector3(ShapeKit.Rand(rng, -0.45f, 0.45f), 0f, ShapeKit.Rand(rng, -0.35f, 0.35f));
                Vector3 tilt = i == 0
                    ? new Vector3(0f, ShapeKit.Rand(rng, 0f, 60f), 0f)
                    : new Vector3(ShapeKit.Rand(rng, -25f, 25f), ShapeKit.Rand(rng, 0f, 60f), ShapeKit.Rand(rng, -30f, 30f));
                Color c = Color.Lerp(k.P.crystal, Color.white, ShapeKit.Rand(rng, 0f, 0.2f));
                k.Make("Crystal", mesh, g, off - Vector3.up * 0.05f, new Vector3(0.38f, 1f, 0.38f) * big, c,
                    Quaternion.Euler(tilt), 0.25f, 0.4f, true);
            }
        }

        static Vector3 PointOnDome(Vector3 center, float radius, float yawDeg, float elevDeg, out Vector3 dir)
        {
            float y = yawDeg * Mathf.Deg2Rad, e = elevDeg * Mathf.Deg2Rad;
            dir = new Vector3(Mathf.Sin(y) * Mathf.Cos(e), Mathf.Sin(e), -Mathf.Cos(y) * Mathf.Cos(e));
            return center + dir * radius;
        }

        static void Habitat(ShapeKit k, Transform parent, Vector3 pos)
        {
            var P = k.P;
            var g = k.Group("Habitat", parent, pos);
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            Color shell = P.habitat, trim = k.Accent(0), dark = P.robotDark;
            var c = new Vector3(0f, 0.34f, 0f);
            const float r = 1.6f;

            k.Cyl("Base", g, new Vector3(0f, 0.18f, 0f), 3.5f, 0.36f, Color.Lerp(shell, P.metalDark, 0.18f));
            k.Make("Dome", CheeseMeshes.Hemisphere(), g, c, Vector3.one * r * 2f, shell, Quaternion.identity, 0f, 0.15f, true);
            k.Ring("Band", g, new Vector3(0f, 0.4f, 0f), 1.62f, 0.07f, trim);

            // Entrance tunnel
            k.Box("Entrance", g, new Vector3(0f, 0.72f, -1.45f), new Vector3(1.0f, 1.05f, 0.7f), shell);
            k.Cyl("EntranceArch", g, new Vector3(0f, 1.25f, -1.45f), 1.0f, 0.7f, shell, new Vector3(90f, 0f, 0f));
            k.Box("Door", g, new Vector3(0f, 0.66f, -1.8f), new Vector3(0.62f, 0.8f, 0.04f), dark, default, 0f, 0f, false);
            k.Cyl("DoorArch", g, new Vector3(0f, 1.06f, -1.8f), 0.62f, 0.04f, dark, new Vector3(90f, 0f, 0f), 0f, 0f, false);
            k.Ball("DoorLight", g, new Vector3(0f, 1.5f, -1.82f), new Vector3(0.12f, 0.12f, 0.05f), P.glowWarm, default, 1.2f, 0f, false);

            // Windows with warm light (cozy!)
            float[] yaws = { -52f, 48f };
            foreach (float yw in yaws)
            {
                Vector3 p = PointOnDome(c, r, yw, 32f, out Vector3 dir);
                var q = Quaternion.LookRotation(dir);
                k.Make("WindowFrame", sphere, g, p - dir * 0.01f, new Vector3(0.88f, 0.62f, 0.12f), P.metalDark, q, 0f, 0f, true);
                k.Make("Window", sphere, g, p + dir * 0.02f, new Vector3(0.72f, 0.48f, 0.1f), P.glowWarm, q, 0.6f, 0f, false);
            }

            // Accent lights on the side
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = PointOnDome(c, r, 62f + i * 14f, 10f, out Vector3 dir);
                k.Make("AccentDot", sphere, g, p, new Vector3(0.12f, 0.12f, 0.06f), trim, Quaternion.LookRotation(dir), 0.3f, 0f, false);
            }

            // Glass cupola on top
            k.Cyl("TopRing", g, new Vector3(0f, 1.92f, 0f), 0.95f, 0.1f, P.metal);
            k.Ball("TopPlant", g, new Vector3(0f, 2.05f, 0f), Vector3.one * 0.3f, P.plantGlow, default, 0.6f, 0f, false);
            k.Glass("TopGlass", g, CheeseMeshes.Hemisphere(), new Vector3(0f, 1.96f, 0f), Vector3.one * 0.85f, P.glassTint, 0.25f);

            // Side module
            k.Box("Hatch", g, new Vector3(1.55f, 0.45f, -0.4f), new Vector3(0.5f, 0.5f, 0.6f), Color.Lerp(shell, P.metalDark, 0.1f), new Vector3(0f, -20f, 0f));
        }

        static void Dish(ShapeKit k, Transform parent, Vector3 pos)
        {
            var P = k.P;
            var g = k.Group("SatelliteDish", parent, pos);
            k.Box("PoleBase", g, new Vector3(0f, 0.08f, 0f), new Vector3(0.45f, 0.16f, 0.45f), P.metalDark);
            k.Cyl("Pole", g, new Vector3(0f, 0.75f, 0f), 0.14f, 1.5f, P.metal);
            var head = k.Group("DishHead", g, new Vector3(0f, 1.55f, 0f), Quaternion.Euler(-35f, 25f, 0f), 1f);
            k.Make("Dish", CheeseMeshes.Hemisphere(), head, Vector3.zero, new Vector3(1.5f, 0.42f, 1.5f), P.habitat,
                Quaternion.Euler(180f, 0f, 0f), 0f, 0f, true);
            k.Cyl("DishInner", head, new Vector3(0f, 0.01f, 0f), 1.32f, 0.02f, Color.Lerp(P.habitat, P.metalDark, 0.22f), default, 0f, 0f, false);
            k.Cyl("Feed", head, new Vector3(0f, 0.32f, 0f), 0.05f, 0.62f, P.metalDark, default, 0f, 0f, false);
            k.Ball("FeedTip", head, new Vector3(0f, 0.65f, 0f), Vector3.one * 0.12f, P.glow, default, 1.2f, 0f, false);
        }

        static void Tower(ShapeKit k, Transform parent, Vector3 pos)
        {
            var P = k.P;
            var g = k.Group("AntennaTower", parent, pos);
            const float hgt = 3.2f;
            Vector3[] b =
            {
                new Vector3(0.38f, 0f, 0.38f), new Vector3(-0.38f, 0f, 0.38f),
                new Vector3(-0.38f, 0f, -0.38f), new Vector3(0.38f, 0f, -0.38f)
            };

            for (int i = 0; i < 4; i++) k.Strut("Leg", g, b[i], TowerTop(b[i], hgt), 0.07f, P.metal);
            float[] levels = { 0.25f, 0.5f, 0.75f };
            foreach (float lv in levels)
                for (int i = 0; i < 4; i++)
                    k.Strut("Brace", g, TowerAt(b[i], lv, hgt), TowerAt(b[(i + 1) % 4], lv, hgt), 0.045f, P.metal, 0f, false);
            for (int i = 0; i < 4; i++)
                k.Strut("Diagonal", g, TowerAt(b[i], 0f, hgt), TowerAt(b[(i + 1) % 4], 0.25f, hgt), 0.035f, P.metalDark, 0f, false);
            k.Cyl("Mast", g, new Vector3(0f, hgt + 0.45f, 0f), 0.04f, 0.7f, P.metal, default, 0f, 0f, false);
            k.Ball("Beacon", g, new Vector3(0f, hgt + 0.1f, 0f), Vector3.one * 0.22f, k.Accent(0), default, 1.3f, 0f, false);
        }

        static Vector3 TowerTop(Vector3 v, float hgt) => new Vector3(v.x * 0.22f, hgt, v.z * 0.22f);
        static Vector3 TowerAt(Vector3 v, float t, float hgt) => Vector3.Lerp(v, TowerTop(v, hgt), t);

        static void GlowPlant(ShapeKit k, Transform parent, Vector3 pos, System.Random rng)
        {
            var P = k.P;
            var g = k.Group("GlowPlant", parent, pos);
            k.Ball("Mound", g, new Vector3(0f, 0.02f, 0f), new Vector3(0.6f, 0.18f, 0.6f), Color.Lerp(P.ground, P.cheeseOrange, 0.3f));
            Vector3[] bulbs = { new Vector3(-0.35f, 1.25f, 0f), new Vector3(0.3f, 1.45f, 0.1f), new Vector3(0.05f, 0.95f, -0.25f) };
            float[] sizes = { 0.5f, 0.58f, 0.42f };
            for (int i = 0; i < bulbs.Length; i++)
            {
                k.Strut("Stem", g, Vector3.zero, bulbs[i] - Vector3.up * sizes[i] * 0.4f, 0.07f, P.plantGreen);
                k.Ball("Bulb", g, bulbs[i], Vector3.one * sizes[i], P.plantGlow, default, 0.9f, 0.3f);
            }
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f + ShapeKit.Rand(rng, -20f, 20f);
                var dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                k.Ball("Leaf", g, dir * 0.28f + Vector3.up * 0.08f, new Vector3(0.42f, 0.08f, 0.2f), P.plantGreen,
                    new Vector3(0f, -a, 15f));
            }
        }

        public static Transform Crate(ShapeKit k, Transform parent, Vector3 pos, float yaw)
        {
            var P = k.P;
            var g = k.Group("SupplyCrate", parent, pos, Quaternion.Euler(0f, yaw, 0f), 1f);
            k.Box("Body", g, new Vector3(0f, 0.4f, 0f), new Vector3(1.1f, 0.8f, 0.8f), P.crate);
            k.Box("TrimBottom", g, new Vector3(0f, 0.04f, 0f), new Vector3(1.14f, 0.08f, 0.84f), P.metal);
            k.Box("TrimTop", g, new Vector3(0f, 0.76f, 0f), new Vector3(1.14f, 0.08f, 0.84f), P.metal);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Box("Corner", g, new Vector3(sx * 0.55f, 0.4f, sz * 0.4f), new Vector3(0.08f, 0.8f, 0.08f), P.metal);
            k.Box("Label", g, new Vector3(0f, 0.42f, -0.405f), new Vector3(0.45f, 0.22f, 0.02f), P.cheeseYellow, default, 0f, 0f, false);
            k.Box("Light", g, new Vector3(0f, 0.68f, -0.41f), new Vector3(0.3f, 0.04f, 0.02f), P.glow, default, 1.2f, 0f, false);
            return g;
        }
    }
}
