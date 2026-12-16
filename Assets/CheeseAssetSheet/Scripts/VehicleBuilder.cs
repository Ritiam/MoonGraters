using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>Rover (6 wheels), hover pod with glass dome, small shuttle. Front = +X, ground = y 0.</summary>
    public static class VehicleBuilder
    {
        public static Transform Rover(ShapeKit k, Transform parent, Vector3 pos, float scale, Quaternion rot)
        {
            var P = k.P;
            var S = k.style;
            var root = k.Group("Rover", parent, pos, rot, scale);
            var cube = CheeseMeshes.Primitive(PrimitiveType.Cube);
            Color body = P.habitat, trim = k.Accent(0);

            k.Box("Chassis", root, new Vector3(0f, 0.72f, 0f), new Vector3(2.3f, 0.32f, 1.15f), P.metalDark);
            k.Box("Body", root, new Vector3(-0.15f, 1.12f, 0f), new Vector3(1.9f, 0.55f, 1.08f), body);
            k.Box("Stripe", root, new Vector3(-0.15f, 1.02f, 0f), new Vector3(1.92f, 0.09f, 1.1f), trim, default, 0f, 0f, false);
            k.Box("Cabin", root, new Vector3(0.2f, 1.6f, 0f), new Vector3(0.9f, 0.42f, 0.96f), body);
            k.Glass("FrontWindow", root, cube, new Vector3(0.66f, 1.6f, 0f), new Vector3(0.04f, 0.3f, 0.84f), P.glassTint, 0.55f);
            k.Glass("SideWindow", root, cube, new Vector3(0.2f, 1.6f, -0.485f), new Vector3(0.6f, 0.26f, 0.03f), P.glassTint, 0.55f);
            k.Box("Bumper", root, new Vector3(1.18f, 0.72f, 0f), new Vector3(0.12f, 0.22f, 1.0f), trim);

            float[] wx = { -0.8f, 0f, 0.8f };
            foreach (float x in wx)
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Cyl("Tire", root, new Vector3(x, 0.32f, s * 0.62f), 0.64f, 0.28f, P.robotDark, new Vector3(90f, 0f, 0f));
                    k.Cyl("Hub", root, new Vector3(x, 0.32f, s * 0.65f), 0.3f, 0.26f, P.metal, new Vector3(90f, 0f, 0f));
                }

            for (int s = -1; s <= 1; s += 2)
                k.Ball("Headlight", root, new Vector3(0.82f, 1.15f, s * 0.36f), new Vector3(0.06f, 0.14f, 0.14f), P.glowWarm, default, 1.4f, 0f, false);
            k.Box("LightBar", root, new Vector3(0.2f, 1.85f, 0f), new Vector3(0.5f, 0.07f, 0.5f), P.metalDark);
            for (int s = -1; s <= 1; s += 2)
                k.Ball("RoofLight", root, new Vector3(0.38f, 1.9f, s * 0.15f), Vector3.one * 0.09f, P.glowWarm, default, 1.2f, 0f, false);
            k.Strut("Antenna", root, new Vector3(-0.85f, 1.38f, 0.38f), new Vector3(-1.0f, 2.25f, 0.38f), 0.035f, P.metal, 0f, false);
            k.Ball("AntennaTip", root, new Vector3(-1.0f, 2.27f, 0.38f), Vector3.one * 0.1f, P.glow, default, 1.3f, 0f, false);

            if (S.retroDetails)
                k.Box("ChromeTrim", root, new Vector3(-0.15f, 1.3f, 0f), new Vector3(1.94f, 0.04f, 1.12f), P.metal, default, 0f, 0.6f, false);
            if (S.wear >= 0.6f)
            {
                k.Box("Sticker", root, new Vector3(-0.6f, 1.18f, -0.545f), new Vector3(0.22f, 0.16f, 0.02f), P.cheeseYellow, new Vector3(0f, 0f, 8f), 0f, 0f, false);
                k.Box("Toolbox", root, new Vector3(-0.75f, 1.48f, 0f), new Vector3(0.45f, 0.18f, 0.6f), k.Accent(1));
            }
            return root;
        }

        public static Transform HoverPod(ShapeKit k, Transform parent, Vector3 pos, float scale, Quaternion rot)
        {
            var P = k.P;
            var S = k.style;
            var root = k.Group("HoverPod", parent, pos, rot, scale);
            Color acc = k.Accent(0);

            k.Ball("Hull", root, new Vector3(0f, 0.95f, 0f), new Vector3(2.4f, 0.5f, 1.7f), P.habitat, default, 0f, 0.2f);
            k.Ball("Underside", root, new Vector3(0f, 0.78f, 0f), new Vector3(1.9f, 0.36f, 1.3f), P.metalDark);
            var stripe = k.Ring("Stripe", root, new Vector3(0f, 0.95f, 0f), 1f, 0.025f, acc, default, 0f, false);
            stripe.transform.localScale = new Vector3(2.44f, 2f, 1.74f);
            var glowRing = k.Ring("HoverRing", root, new Vector3(0f, 0.6f, 0f), 0.75f, 0.06f, P.glow, default, 1.6f, false);
            glowRing.transform.localScale = new Vector3(1.9f, 1f, 1.4f);
            k.CylS("HoverBeam", root, new Vector3(0f, 0.42f, 0f), new Vector3(1.2f, 0.02f, 0.9f), P.glow, default, 0.9f, 0f, false);
            k.Box("Seat", root, new Vector3(-0.1f, 1.25f, 0f), new Vector3(0.35f, 0.32f, 0.42f), P.robotDark);
            k.Glass("Canopy", root, CheeseMeshes.Hemisphere(), new Vector3(0.05f, 1.12f, 0f), new Vector3(1.15f, 0.95f, 1.0f), P.glassTint, 0.18f);
            for (int s = -1; s <= 1; s += 2)
                k.Ball("FrontLight", root, new Vector3(1.12f, 0.98f, s * 0.3f), new Vector3(0.08f, 0.08f, 0.14f), P.glow, default, 1.4f, 0f, false);

            if (S.retroDetails)
            {
                var fin = CheeseMeshes.Prism(new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f));
                for (int s = -1; s <= 1; s += 2)
                    k.Make("Fin", fin, root, new Vector3(-1.0f, 1.25f, s * 0.45f), new Vector3(0.5f, 0.5f, 0.06f), acc, Quaternion.identity, 0f, 0f, true);
            }
            else
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Cyl("Thruster", root, new Vector3(-1.12f, 0.95f, s * 0.35f), 0.22f, 0.25f, P.metalDark, new Vector3(0f, 0f, 90f));
                    k.Ball("ThrusterGlow", root, new Vector3(-1.26f, 0.95f, s * 0.35f), new Vector3(0.06f, 0.16f, 0.16f), P.glow, default, 1.5f, 0f, false);
                }
            }
            return root;
        }

        public static Transform Shuttle(ShapeKit k, Transform parent, Vector3 pos, float scale, Quaternion rot)
        {
            var P = k.P;
            var S = k.style;
            var root = k.Group("Shuttle", parent, pos, rot, scale);
            Color body = P.habitat, acc = k.Accent(0);
            var tri = CheeseMeshes.Prism(new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f));
            var cone = CheeseMeshes.Cone();

            k.Caps("Body", root, new Vector3(0f, 1.0f, 0f), 0.9f, 3.0f, body, new Vector3(0f, 0f, 90f), 0f, 0.2f);
            k.Glass("Cockpit", root, CheeseMeshes.Primitive(PrimitiveType.Sphere), new Vector3(0.8f, 1.33f, 0f), new Vector3(1.0f, 0.5f, 0.7f), P.glassTint, 0.45f);
            k.CylS("Stripe", root, new Vector3(-0.3f, 1.0f, 0f), new Vector3(0.92f, 0.12f, 0.92f), acc, new Vector3(0f, 0f, 90f), 0f, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                // Wings: triangle in XZ, swept back
                k.Make("Wing", tri, root, new Vector3(-0.4f, 0.85f, s * 0.85f), new Vector3(1.4f, 0.9f, 0.1f), body,
                    Quaternion.Euler(s * 90f, 0f, 0f), 0f, 0f, true);
                k.Box("WingTip", root, new Vector3(-1.05f, 0.85f, s * 1.3f), new Vector3(0.18f, 0.06f, 0.08f), acc, default, 0f, 0f, false);
                k.Cyl("Thruster", root, new Vector3(-1.62f, 1.0f, s * 0.24f), 0.4f, 0.4f, P.metalDark, new Vector3(0f, 0f, 90f));
                k.Make("Flame", cone, root, new Vector3(-1.82f, 1.0f, s * 0.24f), new Vector3(0.32f, 0.75f, 0.32f), P.glow,
                    Quaternion.Euler(0f, 0f, 90f), 1.6f, 0f, false);
            }
            for (int i = 0; i < 2; i++)
                k.Ball("Window", root, new Vector3(0.22f - i * 0.3f, 1.12f, -0.44f), new Vector3(0.14f, 0.14f, 0.05f), P.glowWarm, default, 0.8f, 0f, false);

            // Tail fin
            float finScale = S.retroDetails ? 1.35f : 1f;
            k.Make("TailFin", tri, root, new Vector3(-1.15f, 1.3f + 0.35f * finScale, 0f), new Vector3(0.8f, 0.7f, 0.08f) * finScale, acc,
                Quaternion.identity, 0f, 0f, true);
            if (S.retroDetails)
            {
                k.Make("NoseCone", cone, root, new Vector3(1.45f, 1.0f, 0f), new Vector3(0.45f, 0.5f, 0.45f), P.metal,
                    Quaternion.Euler(0f, 0f, -90f), 0f, 0.6f, true);
                k.Box("ChromeStripe", root, new Vector3(0.2f, 1.0f, 0f), new Vector3(1.6f, 0.05f, 0.93f), P.metal, default, 0f, 0.6f, false);
            }
            return root;
        }
    }
}
