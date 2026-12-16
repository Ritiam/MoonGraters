using System;
using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>The 5 style directions (match the ChatGPT prompts).</summary>
    public enum CheeseStyleType
    {
        StorybookGouache = 0,   // 1 · gouache picture book
        LivedInCel = 1,         // 2 · cel shading with wear
        SoftClay3D = 2,         // 3 · soft 3D in a clay look
        TwilightAnime = 3,      // 4 · painted twilight, anime style
        RetroGraphic = 4        // 5 · retro-futurist graphic
    }

    [Serializable]
    public class CheesePalette
    {
        [Header("Cheese")]
        public Color cheeseYellow, cheeseOrange, cheeseCream, cheeseHole, rind, blueMold;
        [Header("Characters")]
        public Color suitWhite;
        public Color[] suitAccents;
        public Color[] skin;
        public Color[] hair;
        public Color eyes, mouth;
        [Header("Robots / tech")]
        public Color robotDark, robotWhite, robotGold, metal, metalDark, glow, glowWarm;
        [Header("Environment")]
        public Color crystal, plantGreen, plantGlow, ground, rock, habitat, crate, wood, glassTint;
        [Header("Sheet")]
        public Color background, label, sparkle, divider;
    }

    [Serializable]
    public class CheeseStyle
    {
        public string displayName;

        [Header("Proportions (less cute = higher headToBody, smaller eyes)")]
        public float headToBody = 4f;      // body height in head heights (original ~2 = chibi)
        public float eyeScale = 1f;
        public float limbThickness = 1f;
        [Range(0, 1)] public float wear = 0.3f;  // patches, pouches, signs of use

        [Header("Shading")]
        public float bands = 2f;           // 0 = smooth (clay), 1 = two tones, 2-3 = painterly steps
        public float bandSoftness = 0.1f;
        public float shadingStrength = 1f; // < 1 = flatter (retro)
        public float shadowDarken = 0.7f;
        public Color shadowTint = Color.white;
        public float saturation = 1f;
        public Color rimColor = Color.white;
        public float rimStrength = 0.3f, rimPower = 3f;
        public float specStrength = 0.2f, specSize = 32f;
        public float grainStrength, grainScale = 1.5f, blotchStrength, blotchScale = 3f;
        public float emissionBoost = 1f;

        [Header("Outline")]
        public bool outline = true;
        public float outlineWidth = 0.03f;
        public Color outlineColor = Color.black;
        public Vector2 outlineScreenOffset;

        [Header("Light")]
        public Color lightColor = Color.white;
        public float lightIntensity = 1f;
        public Color ambientColor = Color.white;
        public Vector3 lightEuler = new Vector3(50f, -35f, 0f);

        [Header("Shape details")]
        public bool retroDetails;
        public bool ledFaces;
        public int sparkleCount = 40;

        public CheesePalette palette;
    }

    public static class StylePresets
    {
        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString("#" + hex, out var c) ? c : Color.magenta;
        }

        /// <summary>Base palette taken from the original sheet.</summary>
        static CheesePalette BasePalette()
        {
            return new CheesePalette
            {
                cheeseYellow = Hex("F6C343"), cheeseOrange = Hex("E9962E"), cheeseCream = Hex("F3E3B3"),
                cheeseHole = Hex("D8932C"), rind = Hex("C9772A"), blueMold = Hex("6F8FA8"),
                suitWhite = Hex("ECE8E2"),
                suitAccents = new[] { Hex("E8873A"), Hex("8E6CC9"), Hex("3E8C93"), Hex("E9B53A") },
                skin = new[] { Hex("F1C8A5"), Hex("E3AE88"), Hex("7A4A33"), Hex("F4CDB0") },
                hair = new[] { Hex("7A4426"), Hex("4E2E1C"), Hex("1E1512"), Hex("E88AA8") },
                eyes = Hex("2A1E2E"), mouth = Hex("8A4A48"),
                robotDark = Hex("2B2E45"), robotWhite = Hex("E9E7EE"), robotGold = Hex("E2B04A"),
                metal = Hex("B9BDC8"), metalDark = Hex("4B4F63"), glow = Hex("59D8F0"), glowWarm = Hex("FFC86B"),
                crystal = Hex("9B7BE0"), plantGreen = Hex("6BAA5C"), plantGlow = Hex("79C9FF"),
                ground = Hex("E8B06A"), rock = Hex("8C7AA0"), habitat = Hex("EFE6D6"), crate = Hex("3B4277"),
                wood = Hex("B07A4A"), glassTint = Hex("A9C8FF"),
                background = Hex("2A2350"), label = Hex("F3E6C8"), sparkle = Hex("FFE08A"), divider = Hex("8C7FB8")
            };
        }

        public static CheeseStyle Create(CheeseStyleType type)
        {
            CheesePalette p = BasePalette();
            switch (type)
            {
                case CheeseStyleType.StorybookGouache:
                    p.background = Hex("231D45"); p.cheeseYellow = Hex("E8B850"); p.cheeseOrange = Hex("D9923A");
                    p.crystal = Hex("9C88C9"); p.glow = Hex("5CC8C0"); p.label = Hex("F0E2C4");
                    return new CheeseStyle
                    {
                        displayName = "1 · Storybook Gouache",
                        headToBody = 4f, eyeScale = 1f, limbThickness = 1.05f, wear = 0.35f,
                        bands = 3f, bandSoftness = 0.35f, shadingStrength = 0.85f, shadowDarken = 0.72f,
                        shadowTint = new Color(0.85f, 0.8f, 1.05f), saturation = 0.85f,
                        rimColor = Hex("FFD9A0"), rimStrength = 0.25f, rimPower = 3f,
                        specStrength = 0.1f, specSize = 20f,
                        grainStrength = 0.1f, grainScale = 1.5f, blotchStrength = 0.12f, blotchScale = 2.5f,
                        outline = true, outlineWidth = 0.025f, outlineColor = Hex("3A2550"),
                        lightColor = Hex("FFF1DC"), ambientColor = Hex("C9C0E8"), lightEuler = new Vector3(50f, -35f, 0f),
                        sparkleCount = 25, palette = p
                    };

                case CheeseStyleType.LivedInCel:
                    p.background = Hex("3A2A45"); p.cheeseYellow = Hex("E2B13C"); p.cheeseCream = Hex("F0D27A");
                    p.suitAccents = new[] { Hex("E07F3C"), Hex("5D7393"), Hex("3E8C93"), Hex("E2B13C") };
                    p.glow = Hex("4FD3E6"); p.crate = Hex("4A5A7A");
                    return new CheeseStyle
                    {
                        displayName = "2 · Lived-in Cel-Shading",
                        headToBody = 5f, eyeScale = 0.85f, limbThickness = 1.1f, wear = 0.8f,
                        bands = 1f, bandSoftness = 0.04f, shadingStrength = 1f, shadowDarken = 0.68f,
                        shadowTint = new Color(0.8f, 0.8f, 1f), saturation = 0.9f,
                        rimColor = Hex("4FD3E6"), rimStrength = 0.35f, rimPower = 4f,
                        specStrength = 0.5f, specSize = 60f,
                        outline = true, outlineWidth = 0.045f, outlineColor = Hex("1E1828"),
                        lightColor = Hex("FFF4E6"), ambientColor = Hex("B8B4D6"), lightEuler = new Vector3(45f, -40f, 0f),
                        ledFaces = true, sparkleCount = 30, palette = p
                    };

                case CheeseStyleType.SoftClay3D:
                    p.background = Hex("2B2445"); p.cheeseYellow = Hex("F4BE4A"); p.cheeseOrange = Hex("EE9440");
                    p.crystal = Hex("A88AE6"); p.glow = Hex("7FDDF0");
                    return new CheeseStyle
                    {
                        displayName = "3 · Soft 3D Clay",
                        headToBody = 4f, eyeScale = 0.9f, limbThickness = 1.15f, wear = 0.25f,
                        bands = 0f, bandSoftness = 0.2f, shadingStrength = 1f, shadowDarken = 0.62f,
                        shadowTint = new Color(0.9f, 0.85f, 1f), saturation = 1f,
                        rimColor = Hex("FFE7C2"), rimStrength = 0.2f, rimPower = 2.5f,
                        specStrength = 0.25f, specSize = 12f,
                        grainStrength = 0.03f, grainScale = 1f, blotchStrength = 0.04f, blotchScale = 6f,
                        outline = false,
                        lightColor = Hex("FFF0E0"), ambientColor = Hex("A99CD6"), lightEuler = new Vector3(40f, -30f, 0f),
                        sparkleCount = 20, palette = p
                    };

                case CheeseStyleType.TwilightAnime:
                    p.background = Hex("3B2C5A"); p.cheeseYellow = Hex("F2BE55"); p.cheeseOrange = Hex("F09A5E");
                    p.cheeseCream = Hex("F5D6A8");
                    p.suitAccents = new[] { Hex("F5B48A"), Hex("8E6CC9"), Hex("3FA7A3"), Hex("F2BE55") };
                    p.glow = Hex("3FD1C8"); p.ground = Hex("E9A879"); p.label = Hex("FFE2C2");
                    return new CheeseStyle
                    {
                        displayName = "4 · Twilight Painterly Anime",
                        headToBody = 6f, eyeScale = 0.75f, limbThickness = 0.95f, wear = 0.45f,
                        bands = 2f, bandSoftness = 0.12f, shadingStrength = 1f, shadowDarken = 0.72f,
                        shadowTint = new Color(0.75f, 0.7f, 1.1f), saturation = 1f,
                        rimColor = Hex("FFB070"), rimStrength = 0.6f, rimPower = 3f,
                        specStrength = 0.3f, specSize = 40f,
                        grainStrength = 0.02f, blotchStrength = 0.06f, blotchScale = 3f,
                        outline = true, outlineWidth = 0.02f, outlineColor = Hex("2E1E3E"),
                        lightColor = Hex("FFC48A"), lightIntensity = 1.15f, ambientColor = Hex("9A86D0"),
                        lightEuler = new Vector3(18f, -75f, 0f),
                        sparkleCount = 15, palette = p
                    };

                default: // RetroGraphic: strict 6-colour palette (skin tones are the exception)
                    Color plum = Hex("5A2E4F"), indigo = Hex("2E2A5C"), mustard = Hex("E3A93B"),
                          cream = Hex("F2E6CC"), coral = Hex("E8735A"), teal = Hex("3A9A92");
                    p.cheeseYellow = mustard; p.cheeseOrange = coral; p.cheeseCream = cream; p.cheeseHole = coral;
                    p.rind = coral; p.blueMold = teal; p.suitWhite = cream;
                    p.suitAccents = new[] { coral, teal, mustard, plum };
                    p.skin = new[] { Hex("F2CDB0"), Hex("E0AE8A"), Hex("7E4E3A"), Hex("F4D3B8") };
                    p.hair = new[] { plum, indigo, indigo, coral };
                    p.eyes = indigo; p.mouth = plum;
                    p.robotDark = indigo; p.robotWhite = cream; p.robotGold = mustard; p.metal = cream; p.metalDark = indigo;
                    p.glow = teal; p.glowWarm = mustard; p.crystal = teal; p.plantGreen = teal; p.plantGlow = teal;
                    p.ground = mustard; p.rock = plum; p.habitat = cream; p.crate = indigo; p.wood = coral; p.glassTint = cream;
                    p.background = plum; p.label = cream; p.sparkle = mustard; p.divider = cream;
                    return new CheeseStyle
                    {
                        displayName = "5 · Retro-Futurist Graphic",
                        headToBody = 5f, eyeScale = 0.8f, limbThickness = 1f, wear = 0.1f,
                        bands = 1f, bandSoftness = 0.01f, shadingStrength = 0.45f, shadowDarken = 0.75f,
                        shadowTint = new Color(1f, 0.9f, 1f), saturation = 1f,
                        rimStrength = 0f, specStrength = 0f,
                        grainStrength = 0.18f, grainScale = 2f, blotchStrength = 0.05f, blotchScale = 4f,
                        emissionBoost = 0.6f,
                        outline = true, outlineWidth = 0.03f, outlineColor = indigo, outlineScreenOffset = new Vector2(0.004f, -0.003f),
                        lightColor = Color.white, ambientColor = Color.white, lightEuler = new Vector3(50f, -35f, 0f),
                        retroDetails = true, sparkleCount = 40, palette = p
                    };
            }
        }
    }
}
