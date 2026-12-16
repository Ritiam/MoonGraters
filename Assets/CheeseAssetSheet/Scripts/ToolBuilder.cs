using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>Tool progression: wooden spoon → knife → grater → laser drill → plasma cutter. Long axis = +Y.</summary>
    public static class ToolBuilder
    {
        static readonly string[] Names = { "Tool_1_WoodenSpoon", "Tool_2_Knife", "Tool_3_Grater", "Tool_4_LaserDrill", "Tool_5_PlasmaCutter" };

        public static Transform Build(ShapeKit k, Transform parent, int index, Vector3 pos, float scale, Quaternion rot)
        {
            int i = ((index % 5) + 5) % 5;
            var root = k.Group(Names[i], parent, pos, rot, scale);
            switch (i)
            {
                case 0: Spoon(k, root); break;
                case 1: Knife(k, root); break;
                case 2: Grater(k, root); break;
                case 3: LaserDrill(k, root); break;
                default: PlasmaCutter(k, root); break;
            }
            return root;
        }

        static void Spoon(ShapeKit k, Transform t)
        {
            var P = k.P;
            Color woodDark = Color.Lerp(P.wood, P.eyes, 0.3f);
            k.Caps("Handle", t, new Vector3(0f, -0.3f, 0f), 0.12f, 1.4f, P.wood);
            k.Ball("Bowl", t, new Vector3(0f, 0.62f, 0f), new Vector3(0.44f, 0.62f, 0.14f), P.wood);
            k.Ball("BowlInner", t, new Vector3(0f, 0.62f, -0.055f), new Vector3(0.33f, 0.5f, 0.06f), woodDark, default, 0f, 0f, false);
            if (k.style.wear > 0.3f)
                k.Ring("Twine", t, new Vector3(0f, -0.75f, 0f), 0.07f, 0.02f, P.cheeseCream, default, 0f, false);
        }

        static void Knife(ShapeKit k, Transform t)
        {
            var P = k.P;
            var blade = CheeseMeshes.Prism(new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f));
            k.Make("Blade", blade, t, new Vector3(0f, 0.42f, 0f), new Vector3(0.3f, 1.05f, 0.05f), P.metal, Quaternion.identity, 0f, 0.6f, true);
            k.Box("Bolster", t, new Vector3(0f, -0.14f, 0f), new Vector3(0.34f, 0.07f, 0.1f), P.metalDark);
            k.CapsS("Handle", t, new Vector3(0f, -0.55f, 0f), new Vector3(0.17f, 0.75f, 0.12f), P.robotDark);
            for (int i = 0; i < 2; i++)
                k.Ball("Rivet", t, new Vector3(0f, -0.45f - i * 0.2f, -0.06f), Vector3.one * 0.04f, P.metal, default, 0f, 0.5f, false);
        }

        static void Grater(ShapeKit k, Transform t)
        {
            var P = k.P;
            k.Box("Body", t, new Vector3(0f, 0.05f, 0f), new Vector3(0.55f, 1.05f, 0.34f), P.metal, default, 0f, 0.4f);
            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 4; c++)
                    k.Ball("Hole", t, new Vector3(-0.18f + c * 0.12f, -0.32f + r * 0.14f, -0.172f), new Vector3(0.06f, 0.035f, 0.015f),
                        P.metalDark, default, 0f, 0f, false);
            k.Box("Cap", t, new Vector3(0f, 0.61f, 0f), new Vector3(0.6f, 0.07f, 0.38f), P.robotDark);
            k.Box("Foot", t, new Vector3(0f, -0.5f, 0f), new Vector3(0.6f, 0.05f, 0.38f), P.robotDark);
            k.Ring("Handle", t, new Vector3(0f, 0.82f, 0f), 0.17f, 0.04f, P.robotDark, new Vector3(90f, 0f, 0f));
        }

        static void LaserDrill(ShapeKit k, Transform t)
        {
            var P = k.P;
            k.Cyl("Body", t, new Vector3(0f, 0.3f, 0f), 0.4f, 0.85f, P.habitat, default, 0f, 0.3f);
            k.Cyl("Stripe", t, new Vector3(0f, 0.45f, 0f), 0.42f, 0.07f, k.Accent(0));
            k.Box("Grip", t, new Vector3(0f, -0.3f, 0.05f), new Vector3(0.2f, 0.55f, 0.24f), P.robotDark, new Vector3(-12f, 0f, 0f));
            k.Box("Trigger", t, new Vector3(0f, -0.08f, -0.13f), new Vector3(0.06f, 0.12f, 0.06f), k.Accent(0));
            k.Cyl("Barrel", t, new Vector3(0f, 0.88f, 0f), 0.2f, 0.36f, P.metalDark);
            k.Ring("GlowRing", t, new Vector3(0f, 0.78f, 0f), 0.15f, 0.035f, P.glow, default, 1.5f, false);
            k.Make("Tip", CheeseMeshes.Cone(), t, new Vector3(0f, 1.05f, 0f), new Vector3(0.14f, 0.28f, 0.14f), P.glow, Quaternion.identity, 1.6f, 0f, false);
            k.Ball("Vent", t, new Vector3(0f, 0.3f, -0.2f), new Vector3(0.14f, 0.2f, 0.04f), P.glow, default, 0.8f, 0f, false);
        }

        static void PlasmaCutter(ShapeKit k, Transform t)
        {
            var P = k.P;
            k.Caps("Handle", t, new Vector3(0f, -0.45f, 0f), 0.16f, 0.85f, P.metalDark);
            for (int i = 0; i < 3; i++)
                k.Ring("Grip", t, new Vector3(0f, -0.7f + i * 0.14f, 0f), 0.085f, 0.02f, k.Accent(1), default, 0f, false);
            k.Cyl("Emitter", t, new Vector3(0f, 0.08f, 0f), 0.3f, 0.26f, P.habitat, default, 0f, 0.3f);
            for (int s = -1; s <= 1; s += 2)
                k.Box("EmitterFin", t, new Vector3(s * 0.19f, 0.06f, 0f), new Vector3(0.08f, 0.22f, 0.12f), k.Accent(0));
            k.Ring("EmitterGlow", t, new Vector3(0f, 0.22f, 0f), 0.14f, 0.03f, P.glow, default, 1.6f, false);
            k.Make("Blade", CheeseMeshes.Cone(), t, new Vector3(0f, 0.2f, 0f), new Vector3(0.17f, 1.1f, 0.17f), P.glow, Quaternion.identity, 1.5f, 0f, false);
        }
    }
}
