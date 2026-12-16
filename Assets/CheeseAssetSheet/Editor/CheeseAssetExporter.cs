using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CheeseGame.Art.EditorTools
{
    /// <summary>
    /// Saves the generated objects as prefabs (meshes and materials as assets),
    /// so the team can drop them straight into the game.
    /// Menu: Tools → Cheese Asset Sheet
    /// </summary>
    public static class CheeseAssetExporter
    {
        const string RootDir = "Assets/CheeseAssets";

        [MenuItem("Tools/Cheese Asset Sheet/Save current style as prefabs")]
        public static void ExportCurrent()
        {
            var sheet = FindSheet();
            if (sheet == null) return;
            if (sheet.CurrentRoot == null) sheet.Generate();
            Export(sheet);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CheeseAssetSheet] Saved: " + RootDir + "/" + sheet.style);
        }

        [MenuItem("Tools/Cheese Asset Sheet/Save all 5 styles as prefabs")]
        public static void ExportAll()
        {
            var sheet = FindSheet();
            if (sheet == null) return;
            var original = sheet.style;
            foreach (CheeseStyleType t in System.Enum.GetValues(typeof(CheeseStyleType)))
            {
                sheet.style = t;
                sheet.Generate();
                Export(sheet);
            }
            sheet.style = original;
            sheet.Generate();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CheeseAssetSheet] All 5 styles saved under " + RootDir);
        }

        static CheeseAssetSheet FindSheet()
        {
#if UNITY_2023_1_OR_NEWER
            var s = Object.FindFirstObjectByType<CheeseAssetSheet>();
#else
            var s = Object.FindObjectOfType<CheeseAssetSheet>();
#endif
            if (s == null)
                EditorUtility.DisplayDialog("Cheese Asset Sheet", "No CheeseAssetSheet component found in the scene.", "OK");
            return s;
        }

        static void Export(CheeseAssetSheet sheet)
        {
            var root = sheet.CurrentRoot;
            if (root == null) return;

            string styleDir = RootDir + "/" + sheet.style;
            string meshDir = RootDir + "/_Meshes";
            EnsureFolder(meshDir);
            EnsureFolder(styleDir + "/Materials");
            EnsureFolder(styleDir + "/Prefabs");

            // 1) Meshes (shared by all styles) and materials (per style) as assets
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var m = mf.sharedMesh;
                if (m != null && !EditorUtility.IsPersistent(m))
                    AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath(meshDir + "/" + Clean(m.name) + ".asset"));
            }
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                foreach (var mat in r.sharedMaterials)
                    if (mat != null && !EditorUtility.IsPersistent(mat))
                        AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath(styleDir + "/Materials/" + Clean(mat.name) + ".mat"));

            // 2) One prefab per object; the environment additionally per asset
            foreach (Transform section in root)
            {
                if (section.name.StartsWith("Sheet_")) continue;
                string dir = styleDir + "/Prefabs/" + section.name;
                EnsureFolder(dir);
                var used = new HashSet<string>();
                foreach (Transform item in section)
                {
                    Save(item.gameObject, dir, used);
                    if (item.name == "Environment")
                        foreach (Transform part in item)
                            Save(part.gameObject, dir, used);
                }
            }
            PrefabUtility.SaveAsPrefabAsset(root.gameObject, styleDir + "/Prefabs/FullSheet_" + sheet.style + ".prefab");
        }

        static void Save(GameObject go, string dir, HashSet<string> used)
        {
            string name = Clean(go.name);
            string unique = name;
            for (int i = 2; used.Contains(unique); i++) unique = name + "_" + i;
            used.Add(unique);
            PrefabUtility.SaveAsPrefabAsset(go, dir + "/" + unique + ".prefab");
        }

        static string Clean(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace(' ', '_').Replace(',', '_');
        }

        static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
