using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CheeseGame.Art
{
    /// <summary>
    /// Builds the full asset sheet (layout like the reference image) in one of the 5 styles.
    /// - Add the component to an empty GameObject → press Play (keys 1–5 switch the style)
    /// - or in edit mode: component menu (⋮) → "Generate"
    /// </summary>
    [ExecuteAlways]
    public class CheeseAssetSheet : MonoBehaviour
    {
        public CheeseStyleType style = CheeseStyleType.StorybookGouache;
        public bool generateOnStart = true;
        [Tooltip("Keys 1–5 switch the style in Play mode")]
        public bool hotkeys = true;
        public bool setupCamera = true;
        public Camera targetCamera;
        [Tooltip("Optional. Empty = Unity's built-in font")]
        public Font labelFont;
        public float labelSize = 0.12f;

        [Header("Shaders (found automatically)")]
        public Shader toonShader;
        public Shader outlineShader;
        public Shader glassShader;

        const float SheetW = 40.5f, SheetH = 27f;

        Transform currentRoot;
        CheeseMaterials currentMats;
        public CheeseStyle CurrentStyle { get; private set; }
        public Transform CurrentRoot => currentRoot;

        // ------------------------------------------------------------------
        void Reset() => FindShaders();
        void OnValidate() => FindShaders();

        void OnEnable() => CheeseStyleGlobals.Apply(StylePresets.Create(style));

        void Start()
        {
            if (Application.isPlaying && generateOnStart) Generate();
        }

        void Update()
        {
            if (!Application.isPlaying || !hotkeys) return;
            int idx = ReadStyleKey();
            if (idx >= 0 && idx != (int)style)
            {
                style = (CheeseStyleType)idx;
                Generate();
            }
        }

        void OnGUI()
        {
            if (!Application.isPlaying || !hotkeys || CurrentStyle == null) return;
            GUI.Label(new Rect(12, 8, 700, 24), "Style: " + CurrentStyle.displayName + "   ·   keys 1–5 to switch");
        }

        static int ReadStyleKey()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null) return -1;
            if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) return 0;
            if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) return 1;
            if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) return 2;
            if (kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame) return 3;
            if (kb.digit5Key.wasPressedThisFrame || kb.numpad5Key.wasPressedThisFrame) return 4;
            return -1;
#else
            for (int i = 0; i < 5; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i)) return i;
            return -1;
#endif
        }

        void FindShaders()
        {
            if (toonShader == null) toonShader = Shader.Find("CheeseStyle/StylizedToon");
            if (outlineShader == null) outlineShader = Shader.Find("CheeseStyle/Outline");
            if (glassShader == null) glassShader = Shader.Find("CheeseStyle/Glass");
        }

        // ------------------------------------------------------------------
        [ContextMenu("Generate")]
        public void Generate()
        {
            FindShaders();
            if (toonShader == null || outlineShader == null || glassShader == null)
            {
                Debug.LogError("[CheeseAssetSheet] Shaders not found. Are the 3 .shader files in the project?");
                return;
            }
            Clear();

            CurrentStyle = StylePresets.Create(style);
            CheeseStyleGlobals.Apply(CurrentStyle);
            currentMats = new CheeseMaterials(CurrentStyle, toonShader, outlineShader, glassShader);
            var kit = new ShapeKit(CurrentStyle, currentMats);

            currentRoot = new GameObject("CheeseAssetSheet_" + style).transform;
            currentRoot.SetParent(transform, false);
            BuildSheet(kit, currentRoot);

            if (setupCamera) SetupCamera(CurrentStyle);
        }

        [ContextMenu("Clear")]
        public void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i);
                if (c.name.StartsWith("CheeseAssetSheet_")) SafeDestroy(c.gameObject);
            }
            if (currentMats != null)
                foreach (var m in new List<Material>(currentMats.All))
                    if (!IsAsset(m)) SafeDestroy(m);
            currentMats = null;
            currentRoot = null;
        }

        static bool IsAsset(Object o)
        {
#if UNITY_EDITOR
            return o != null && EditorUtility.IsPersistent(o);
#else
            return false;
#endif
        }

        static void SafeDestroy(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }

        // ------------------------------------------------------------------
        static Quaternion View(float yaw, float tilt) => Quaternion.Euler(tilt, 0f, 0f) * Quaternion.Euler(0f, yaw, 0f);

        void BuildSheet(ShapeKit k, Transform root)
        {
            var S = k.style;
            var decor = k.Group("Sheet_Decor", root, Vector3.zero);
            Stars(k, decor, S);

            // --- Row 1: characters, robots, planet ---
            var chars = k.Group("Characters", root, Vector3.zero);
            Quaternion charRot = View(-14f, -4f);
            for (int i = 0; i < 4; i++)
                CharacterBuilder.Astronaut(k, chars, new Vector3(-18f + i * 3.6f, 5.3f, 0f), i, 2.7f, charRot);
            for (int i = 0; i < 3; i++)
                CharacterBuilder.Robot(k, chars, new Vector3(-1.6f + i * 3.6f, 5.3f, 0f), i, 2.7f, charRot);
            Divider(k, decor, new Vector3(-4.2f, 9.4f, 1f), 7.5f);
            var planet = k.Group("Planet", root, Vector3.zero);
            CheeseBuilder.Planet(k, planet, new Vector3(14.6f, 9.4f, 2f), 2.5f);

            // --- Row 2: cheese textures & variations ---
            Label(decor, "Cheese Textures:", new Vector3(-19.6f, 4.6f, -2f), S);
            var tex = k.Group("CheeseTextures", root, Vector3.zero);
            Quaternion cubeRot = View(35f, -24f);
            for (int i = 0; i < 7; i++)
                CheeseBuilder.TextureCube(k, tex, new Vector3(-17.4f + i * 3.25f, 1.7f, 0f), i, 2.1f, cubeRot);

            Divider(k, decor, new Vector3(4.6f, 1.9f, 1f), 5.4f);
            Label(decor, "Cheese Variations:", new Vector3(5.6f, 4.6f, -2f), S);
            var vars = k.Group("CheeseVariations", root, Vector3.zero);
            Quaternion varRot = View(25f, -24f);
            for (int i = 0; i < 5; i++)
                CheeseBuilder.Variation(k, vars, new Vector3(7.3f + i * 2.95f, 1.5f, 0f), i, 1.15f, varRot);

            // --- Row 3: environment, vehicles, tools ---
            Label(decor, "Environment Assets:", new Vector3(-19.6f, -1.4f, -2f), S);
            var env = k.Group("EnvironmentAssets", root, Vector3.zero);
            EnvironmentBuilder.Build(k, env, new Vector3(-8.6f, -9.4f, 0f), 1.45f, View(0f, -22f));

            Divider(k, decor, new Vector3(4.6f, -7.6f, 1f), 11.5f);
            Label(decor, "Vehicles:", new Vector3(5.6f, -1.6f, -2f), S);
            var veh = k.Group("Vehicles", root, Vector3.zero);
            Quaternion vehRot = View(28f, -16f);
            VehicleBuilder.Rover(k, veh, new Vector3(7.8f, -6.4f, 0f), 1.0f, vehRot);
            VehicleBuilder.HoverPod(k, veh, new Vector3(12.6f, -6.2f, 0f), 1.0f, vehRot);
            VehicleBuilder.Shuttle(k, veh, new Vector3(17.6f, -6.4f, 0f), 0.95f, vehRot);

            Label(decor, "Tools (early to late game):", new Vector3(5.6f, -8.4f, -2f), S);
            var tools = k.Group("Tools", root, Vector3.zero);
            Quaternion toolRot = Quaternion.Euler(0f, 0f, -38f) * Quaternion.Euler(0f, 25f, 0f);
            for (int i = 0; i < 5; i++)
                ToolBuilder.Build(k, tools, i, new Vector3(7.4f + i * 2.85f, -11.3f, 0f), 1.2f, toolRot);
        }

        void Stars(ShapeKit k, Transform parent, CheeseStyle S)
        {
            var rng = new System.Random(77);
            Color c = S.palette.sparkle;
            for (int i = 0; i < S.sparkleCount; i++)
            {
                var p = new Vector3(ShapeKit.Rand(rng, -20f, 20f), ShapeKit.Rand(rng, -13.3f, 13.3f), 12f);
                float s = ShapeKit.Rand(rng, 0.5f, 1.2f);
                var g = k.Group("Star", parent, p);
                if (S.retroDetails)
                {
                    for (int a = 0; a < 4; a++)
                        k.Box("Ray", g, Vector3.zero, new Vector3(0.05f, 0.42f, 0.05f) * s, c, new Vector3(0f, 0f, a * 45f), 0.8f, 0f, false);
                }
                else if (S.bands < 0.5f)
                {
                    k.Ball("Bokeh", g, Vector3.zero, Vector3.one * 0.22f * s, c, default, 0.35f, 0f, false);
                }
                else if (i % 3 == 0)
                {
                    k.Ball("RayH", g, Vector3.zero, new Vector3(0.38f, 0.06f, 0.06f) * s, c, default, 0.9f, 0f, false);
                    k.Ball("RayV", g, Vector3.zero, new Vector3(0.06f, 0.38f, 0.06f) * s, c, default, 0.9f, 0f, false);
                }
                else
                {
                    k.Ball("Dot", g, Vector3.zero, Vector3.one * 0.08f * s, c, default, 0.9f, 0f, false);
                }
            }
        }

        static void Divider(ShapeKit k, Transform parent, Vector3 center, float length)
        {
            k.Box("Divider", parent, center, new Vector3(0.05f, length, 0.05f), k.P.divider, default, 0.2f, 0f, false);
        }

        Font GetFont()
        {
            if (labelFont != null) return labelFont;
#if UNITY_2022_2_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }

        void Label(Transform parent, string text, Vector3 pos, CheeseStyle s)
        {
            var go = new GameObject("Label_" + text.TrimEnd(':'));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var tm = go.AddComponent<TextMesh>();
            var font = GetFont();
            tm.font = font;
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = labelSize;
            tm.anchor = TextAnchor.UpperLeft;
            tm.color = s.palette.label;
            if (font != null) go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }

        void SetupCamera(CheeseStyle s)
        {
            var cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
            }
            targetCamera = cam;
            cam.orthographic = true;
            float aspect = Mathf.Max(0.1f, cam.aspect);
            cam.orthographicSize = Mathf.Max(SheetH * 0.5f, SheetW * 0.5f / aspect) + 0.4f;
            cam.transform.SetPositionAndRotation(transform.position + new Vector3(0f, 0f, -50f), Quaternion.identity);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 200f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = s.palette.background;
        }
    }
}
