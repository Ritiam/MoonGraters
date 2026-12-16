using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>
    /// Astronauts (4 variants) and robots (3 variants).
    /// Proportions come from the style: headToBody, eyeScale, limbThickness, wear.
    /// Facing direction = -Z (toward the camera).
    /// </summary>
    public static class CharacterBuilder
    {
        const float H = 2f; // body height in local units (before scale)

        // =====================================================================
        public static Transform Astronaut(ShapeKit k, Transform parent, Vector3 pos, int variant, float scale, Quaternion rot)
        {
            var P = k.P;
            var S = k.style;
            var rng = new System.Random(1000 + variant);
            var root = k.Group("Astronaut_" + (variant + 1), parent, pos, rot, scale);
            var sphere = CheeseMeshes.Primitive(PrimitiveType.Sphere);
            var cube = CheeseMeshes.Primitive(PrimitiveType.Cube);

            float ratio = Mathf.Max(2.5f, S.headToBody);
            float head = H / ratio;
            float headD = head * 0.92f;
            float headY = H - head * 0.5f;
            float neckY = H - head * 1.02f;
            float legTop = H * Mathf.Lerp(0.40f, 0.47f, Mathf.InverseLerp(4f, 6f, ratio));
            float limb = S.limbThickness;

            Color suit = P.suitWhite;
            Color acc = ShapeKit.Pick(P.suitAccents, variant);
            Color skin = ShapeKit.Pick(P.skin, variant);
            Color hair = ShapeKit.Pick(P.hair, variant);
            Color dark = P.metalDark;
            Color accDark = Color.Lerp(acc, dark, 0.35f);

            // --- Legs & boots ---
            const float legBottom = 0.12f;
            float legLen = legTop + 0.06f - legBottom;
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * 0.14f;
                k.Caps("Leg", root, new Vector3(x, legBottom + legLen * 0.5f, 0f), 0.22f * limb, legLen, suit);
                k.Ball("KneePad", root, new Vector3(x, legTop * 0.45f, -0.1f * limb), new Vector3(0.13f, 0.11f, 0.07f) * limb, acc);
                k.Ball("Boot", root, new Vector3(x, 0.1f, -0.03f), new Vector3(0.26f, 0.18f, 0.34f) * limb, acc);
                k.Box("Sole", root, new Vector3(x, 0.025f, -0.03f), new Vector3(0.27f, 0.05f, 0.35f) * limb, dark);
            }

            // --- Torso ---
            float torsoH = neckY - legTop + 0.16f;
            float torsoY = (legTop + neckY) * 0.5f;
            k.Ball("Hips", root, new Vector3(0f, legTop, 0f), new Vector3(0.48f, 0.28f, 0.36f), suit);
            k.CapsS("Torso", root, new Vector3(0f, torsoY, 0f), new Vector3(0.56f, torsoH, 0.38f), suit);
            k.CylS("Belt", root, new Vector3(0f, legTop + 0.05f, 0f), new Vector3(0.58f, 0.08f, 0.42f), accDark);

            float chestY = legTop + (neckY - legTop) * 0.62f;
            k.Box("ChestPanel", root, new Vector3(0f, chestY, -0.18f), new Vector3(0.2f, 0.12f, 0.05f), acc);
            k.Ball("ChestLightA", root, new Vector3(-0.05f, chestY, -0.21f), Vector3.one * 0.035f, P.glow, default, 1f, 0f, false);
            k.Ball("ChestLightB", root, new Vector3(0.05f, chestY, -0.21f), Vector3.one * 0.035f, P.glowWarm, default, 1f, 0f, false);
            k.Ring("Collar", root, new Vector3(0f, neckY, 0f), headD * 0.5f + 0.03f, 0.05f, suit);

            // --- Backpack ---
            k.Box("Backpack", root, new Vector3(0f, neckY - 0.28f, 0.25f), new Vector3(0.44f, 0.46f, 0.18f), acc);
            for (int s = -1; s <= 1; s += 2)
                k.Cyl("Tank", root, new Vector3(s * 0.12f, neckY - 0.28f, 0.36f), 0.12f, 0.4f, suit);
            k.Ball("PackLight", root, new Vector3(0.16f, neckY - 0.1f, 0.35f), Vector3.one * 0.05f, P.glow, default, 1.2f, 0f, false);

            // --- Arms (variant 4 gives a thumbs-up) ---
            float shoulderY = neckY - 0.08f;
            const float armLen = 0.62f;
            for (int s = -1; s <= 1; s += 2)
            {
                bool raised = variant % 4 == 3 && s < 0;
                float angle = raised ? 150f : 8f + variant;
                var arm = k.Group(s < 0 ? "Arm_R" : "Arm_L", root, new Vector3(s * 0.31f, shoulderY, 0f),
                    Quaternion.Euler(0f, 0f, s * angle), 1f);
                k.Ball("Shoulder", arm, Vector3.zero, Vector3.one * 0.21f * limb, suit);
                k.Caps("Arm", arm, new Vector3(0f, -armLen * 0.5f, 0f), 0.17f * limb, armLen, suit);
                k.Cyl("Cuff", arm, new Vector3(0f, -armLen + 0.08f, 0f), 0.19f * limb, 0.07f, acc);
                k.Ball("Glove", arm, new Vector3(0f, -armLen - 0.02f, 0f), Vector3.one * 0.16f * limb, acc);
                if (raised) k.Caps("Thumb", arm, new Vector3(0f, -armLen - 0.12f, -0.02f), 0.05f, 0.13f, acc);
            }

            // --- Head ---
            k.Cyl("Neck", root, new Vector3(0f, neckY + 0.03f, 0f), headD * 0.36f, 0.1f, skin);
            var headT = k.Group("Head", root, new Vector3(0f, headY, 0f));
            float R = headD * 0.5f;
            k.Ball("Face", headT, Vector3.zero, new Vector3(headD, headD * 1.02f, headD * 0.95f), skin);
            for (int s = -1; s <= 1; s += 2)
                k.Ball("Ear", headT, new Vector3(s * R * 0.96f, -0.03f * headD, 0.02f * headD), Vector3.one * headD * 0.16f, skin, default, 0f, 0f, false);

            // Face: small, calm features (less cute than the original)
            float eyeD = headD * 0.11f * S.eyeScale;
            float eyeY = -headD * 0.03f;
            float eyeX = headD * 0.17f;
            for (int s = -1; s <= 1; s += 2)
            {
                Feature(k, headT, sphere, "Eye", s * eyeX, eyeY, R, new Vector3(eyeD * 0.85f, eyeD * 1.05f, eyeD * 0.5f), P.eyes, 0f);
                Feature(k, headT, cube, "Brow", s * eyeX, eyeY + eyeD * 1.1f + headD * 0.03f, R,
                    new Vector3(eyeD * 1.4f, eyeD * 0.28f, eyeD * 0.3f), hair, s * -8f);
            }
            Feature(k, headT, sphere, "Nose", 0f, eyeY - eyeD * 0.9f, R, Vector3.one * headD * 0.07f, Color.Lerp(skin, P.mouth, 0.15f), 0f, 0.4f);
            Feature(k, headT, cube, "Mouth", 0f, eyeY - headD * 0.2f, R,
                new Vector3(headD * (variant % 4 == 3 ? 0.17f : 0.13f), headD * 0.028f, headD * 0.03f), P.mouth, 0f);

            // Hair
            k.Ball("HairCap", headT, new Vector3(0f, headD * 0.1f, headD * 0.07f), new Vector3(headD * 1.06f, headD * 0.9f, headD * 1.0f), hair);
            for (int s = -1; s <= 1; s += 2)
                k.Ball("Bangs", headT, new Vector3(s * headD * 0.14f, headD * 0.3f, -headD * 0.3f),
                    new Vector3(headD * 0.34f, headD * 0.22f, headD * 0.24f), hair, new Vector3(0f, 0f, s * -20f));
            switch (variant % 4)
            {
                case 0: // short curls
                    for (int i = 0; i < 7; i++)
                        k.Ball("Curl", headT, UpperBackDir(rng, 0.42f) * headD, Vector3.one * headD * ShapeKit.Rand(rng, 0.24f, 0.3f), hair);
                    break;
                case 1: // bun
                    k.Ball("Bun", headT, new Vector3(0f, headD * 0.52f, headD * 0.12f), Vector3.one * headD * 0.36f, hair);
                    k.Ring("HairTie", headT, new Vector3(0f, headD * 0.38f, headD * 0.1f), headD * 0.12f, headD * 0.03f, acc,
                        new Vector3(-15f, 0f, 0f), 0f, false);
                    break;
                case 2: // dense curls
                    for (int i = 0; i < 12; i++)
                        k.Ball("Curl", headT, UpperBackDir(rng, 0.46f) * headD, Vector3.one * headD * ShapeKit.Rand(rng, 0.26f, 0.33f), hair);
                    break;
                default: // two puffs
                    for (int s = -1; s <= 1; s += 2)
                        k.Ball("Puff", headT, new Vector3(s * headD * 0.5f, headD * 0.2f, headD * 0.12f), Vector3.one * headD * 0.32f, hair);
                    break;
            }

            // Bubble helmet
            k.Glass("Helmet", headT, sphere, new Vector3(0f, headD * 0.06f, 0f), Vector3.one * headD * 1.6f, P.glassTint, 0.12f);

            // --- Wear: patches, pouches ---
            int patches = Mathf.RoundToInt(S.wear * 4f);
            Vector3[] patchSpots =
            {
                new Vector3(0.13f, legTop + 0.28f, -0.19f), new Vector3(-0.15f, legTop + 0.12f, -0.18f),
                new Vector3(0.14f, legTop * 0.72f, -0.11f * limb), new Vector3(-0.14f, legTop * 0.3f, -0.11f * limb)
            };
            for (int i = 0; i < patches && i < patchSpots.Length; i++)
            {
                Color pc = i % 2 == 0 ? Color.Lerp(suit, acc, 0.5f) : Color.Lerp(suit, dark, 0.18f);
                k.Box("Patch", root, patchSpots[i], new Vector3(0.09f, 0.07f, 0.02f), pc,
                    new Vector3(0f, 0f, ShapeKit.Rand(rng, -20f, 20f)), 0f, 0f, false);
            }
            if (S.wear >= 0.6f)
                for (int s = -1; s <= 1; s += 2)
                    k.Box("Pouch", root, new Vector3(s * 0.2f, legTop, -0.23f), new Vector3(0.1f, 0.11f, 0.07f), accDark);

            return root;
        }

        // =====================================================================
        public static Transform Robot(ShapeKit k, Transform parent, Vector3 pos, int variant, float scale, Quaternion rot)
        {
            var P = k.P;
            var S = k.style;
            var root = k.Group("Robot_" + (variant + 1), parent, pos, rot, scale);

            Color shell, joint, accent, eye;
            switch (variant % 3)
            {
                case 0: shell = P.robotDark; joint = P.metalDark; accent = P.robotWhite; eye = P.glow; break;
                case 1: shell = P.robotWhite; joint = P.metalDark; accent = k.Accent(0); eye = P.glow; break;
                default: shell = P.robotGold; joint = P.metalDark; accent = P.robotWhite; eye = P.glowWarm; break;
            }

            float ratio = Mathf.Max(2.5f, S.headToBody);
            float headD = H / ratio * 1.05f;
            float headY = H - headD * 0.5f;
            float neckY = H - headD;
            float legTop = H * Mathf.Lerp(0.40f, 0.47f, Mathf.InverseLerp(4f, 6f, ratio));
            float limb = S.limbThickness;

            // --- Legs ---
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * 0.15f;
                k.Box("Foot", root, new Vector3(x, 0.06f, -0.04f), new Vector3(0.24f, 0.12f, 0.34f) * limb, shell);
                k.Caps("Shin", root, new Vector3(x, legTop * 0.3f + 0.06f, 0f), 0.2f * limb, legTop * 0.5f, shell);
                k.Ball("Knee", root, new Vector3(x, legTop * 0.55f, 0f), Vector3.one * 0.16f * limb, joint, default, 0f, 0.3f);
                k.Ball("KneeLight", root, new Vector3(x, legTop * 0.55f, -0.08f * limb), Vector3.one * 0.05f, eye, default, 1.2f, 0f, false);
                k.Cyl("Thigh", root, new Vector3(x, legTop * 0.78f, 0f), 0.14f * limb, legTop * 0.4f, joint);
            }

            // --- Torso ---
            k.Ball("Pelvis", root, new Vector3(0f, legTop, 0f), new Vector3(0.44f, 0.24f, 0.32f), joint);
            float torsoH = neckY - legTop + 0.1f;
            float torsoY = (legTop + neckY) * 0.5f + 0.03f;
            k.CapsS("Torso", root, new Vector3(0f, torsoY, 0f), new Vector3(0.56f, torsoH, 0.4f), shell, default, 0f, 0.2f);
            float chestY = legTop + (neckY - legTop) * 0.6f;
            k.Box("ChestPlate", root, new Vector3(0f, chestY, -0.19f), new Vector3(0.3f, 0.2f, 0.05f), accent);
            k.Ball("Core", root, new Vector3(0f, chestY, -0.22f), new Vector3(0.1f, 0.1f, 0.04f), eye, default, 1.4f, 0f, false);
            k.Ring("NeckRing", root, new Vector3(0f, neckY, 0f), 0.14f, 0.04f, joint);
            if (variant % 3 == 2)
                for (int i = 0; i < 2; i++)
                    k.Box("BellyStripe", root, new Vector3(0f, legTop + 0.13f + i * 0.07f, -0.2f), new Vector3(0.34f, 0.03f, 0.03f), eye, default, 0.8f, 0f, false);

            // --- Arms ---
            float shoulderY = neckY - 0.1f;
            for (int s = -1; s <= 1; s += 2)
            {
                var arm = k.Group(s < 0 ? "Arm_R" : "Arm_L", root, new Vector3(s * 0.33f, shoulderY, 0f),
                    Quaternion.Euler(0f, 0f, s * (10f + variant * 3f)), 1f);
                k.Ball("Shoulder", arm, Vector3.zero, Vector3.one * 0.22f * limb, shell, default, 0f, 0.2f);
                k.Cyl("UpperArm", arm, new Vector3(0f, -0.17f, 0f), 0.11f * limb, 0.26f, joint);
                k.Ball("Elbow", arm, new Vector3(0f, -0.32f, 0f), Vector3.one * 0.13f * limb, joint);
                k.Caps("Forearm", arm, new Vector3(0f, -0.47f, 0f), 0.16f * limb, 0.3f, shell);
                k.Ball("Hand", arm, new Vector3(0f, -0.65f, 0f), Vector3.one * 0.14f * limb, joint);
            }

            // --- Head with visor ---
            var headT = k.Group("Head", root, new Vector3(0f, headY, 0f));
            k.Ball("HeadShell", headT, Vector3.zero, new Vector3(headD, headD * 0.95f, headD * 0.98f), shell, default, 0f, 0.35f);
            k.Ball("Visor", headT, new Vector3(0f, -headD * 0.02f, -headD * 0.16f), new Vector3(headD * 0.8f, headD * 0.6f, headD * 0.72f),
                Color.Lerp(P.robotDark, Color.black, 0.5f), default, 0f, 0.8f);
            float eyeZ = -headD * 0.5f;
            for (int s = -1; s <= 1; s += 2)
            {
                if (S.ledFaces)
                    k.Box("Eye", headT, new Vector3(s * headD * 0.15f, 0f, eyeZ), new Vector3(headD * 0.13f, headD * 0.05f, headD * 0.04f), eye, default, 1.5f, 0f, false);
                else
                    k.Ball("Eye", headT, new Vector3(s * headD * 0.15f, 0f, eyeZ),
                        new Vector3(headD * 0.11f, headD * 0.13f * (variant % 3 == 1 ? 0.8f : 1f), headD * 0.04f), eye, default, 1.5f, 0f, false);
            }

            float earD = variant % 3 == 2 ? 0.42f : 0.28f;
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl("EarDisc", headT, new Vector3(s * headD * 0.5f, 0f, 0f), headD * earD, headD * 0.1f,
                    variant % 3 == 2 ? joint : accent, new Vector3(0f, 0f, 90f));
                k.Ball("EarLight", headT, new Vector3(s * headD * 0.56f, 0f, 0f), Vector3.one * headD * 0.08f, eye, default, 1.2f, 0f, false);
            }

            if (variant % 3 == 1) // cat ears
            {
                var cone = CheeseMeshes.Cone();
                for (int s = -1; s <= 1; s += 2)
                {
                    var r = Quaternion.Euler(0f, 0f, -s * 22f);
                    k.Make("CatEar", cone, headT, new Vector3(s * headD * 0.26f, headD * 0.36f, headD * 0.02f),
                        new Vector3(headD * 0.24f, headD * 0.28f, headD * 0.14f), shell, r, 0f, 0f, true);
                    k.Make("CatEarInner", cone, headT, new Vector3(s * headD * 0.27f, headD * 0.38f, -headD * 0.045f),
                        new Vector3(headD * 0.13f, headD * 0.18f, headD * 0.05f), accent, r, 0f, 0f, false);
                }
            }

            if (variant % 3 == 0 || S.retroDetails) // antenna
            {
                k.Strut("Antenna", headT, new Vector3(headD * 0.18f, headD * 0.42f, 0f), new Vector3(headD * 0.26f, headD * 0.85f, 0f),
                    headD * 0.04f, joint, 0f, false);
                k.Ball("AntennaTip", headT, new Vector3(headD * 0.26f, headD * 0.88f, 0f), Vector3.one * headD * 0.1f, eye, default, 1.4f, 0f, false);
            }

            return root;
        }

        // =====================================================================
        /// <summary>Places a facial feature on the surface of the head ellipsoid.</summary>
        static void Feature(ShapeKit k, Transform head, Mesh mesh, string name, float x, float y, float R, Vector3 size,
            Color c, float roll, float sink = 0.15f)
        {
            float a = R, b = R * 1.02f, cz = R * 0.95f;
            float zz = 1f - (x * x) / (a * a) - (y * y) / (b * b);
            float z = -Mathf.Sqrt(Mathf.Max(0.0001f, zz)) * cz;
            Vector3 n = new Vector3(x / (a * a), y / (b * b), z / (cz * cz)).normalized;
            Vector3 p = new Vector3(x, y, z) - n * size.z * sink;
            Quaternion rot = Quaternion.LookRotation(n, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            k.Make(name, mesh, head, p, size, c, rot, 0f, 0f, false);
        }

        /// <summary>Random direction on the upper / back half of the head (keeps the face clear).</summary>
        static Vector3 UpperBackDir(System.Random rng, float radius)
        {
            for (int i = 0; i < 20; i++)
            {
                var v = new Vector3(ShapeKit.Rand(rng, -1f, 1f), ShapeKit.Rand(rng, 0.15f, 1f), ShapeKit.Rand(rng, -0.35f, 1f));
                if (v.sqrMagnitude > 0.01f) return v.normalized * radius;
            }
            return Vector3.up * radius;
        }
    }
}
