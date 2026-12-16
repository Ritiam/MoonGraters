using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Reads the cheese and rock Terrains and saves their heights into a MapData asset.
public class MapBaker : MonoBehaviour
{
    [SerializeField] private Terrain cheeseTerrain;
    [SerializeField] private Terrain rockTerrain;
    [SerializeField] private MapData output;

    private void Bake()
    {
        if (cheeseTerrain == null || rockTerrain == null || output == null)
        {
            Debug.LogError("MapBaker: Assign both Terrains and the MapData first.");
            return;
        }

        // Work out the grid from the cheese Terrain and the MapData's cell size.
        Vector3 origin = cheeseTerrain.transform.position;
        Vector3 size = cheeseTerrain.terrainData.size;
        float cell = output.cellSize;
        int width = Mathf.FloorToInt(size.x / cell) + 1;
        int depth = Mathf.FloorToInt(size.z / cell) + 1;

        ushort[] surface = new ushort[width * depth];
        ushort[] rock = new ushort[width * depth];

        // Ask both Terrains for their height at every grid point
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 point = new Vector3(origin.x + x * cell, 0f, origin.z + z * cell);

                // SampleHeight is measured from each Terrain's own position, so add its Y
                float cheeseHeight = cheeseTerrain.SampleHeight(point) + cheeseTerrain.transform.position.y - origin.y;
                float rockHeight = rockTerrain.SampleHeight(point) + rockTerrain.transform.position.y - origin.y;

                // Cheese below the rock counts as already cleared
                cheeseHeight = Mathf.Max(cheeseHeight, rockHeight);

                int i = z * width + x;
                surface[i] = ToCentimetres(cheeseHeight);
                rock[i] = ToCentimetres(rockHeight);
            }
        }

        // Save into the MapData asset
        Undo.RecordObject(output, "Bake Map");
        output.origin = origin;
        output.width = width;
        output.depth = depth;
        output.surface = surface;
        output.rock = rock;
        EditorUtility.SetDirty(output);
        AssetDatabase.SaveAssets();

        Debug.Log($"MapBaker: Baked {width} x {depth} points into '{output.name}'.");
    }

    private static ushort ToCentimetres(float metres)
    {
        return (ushort)Mathf.Clamp(Mathf.RoundToInt(metres * 100f), 0, ushort.MaxValue);
    }
    
    
#if UNITY_EDITOR
    [CustomEditor(typeof(MapBaker))]
    public class MapBakerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();

            if (GUILayout.Button("Bake Map", GUILayout.Height(30)))
            {
                ((MapBaker)target).Bake();
            }
        }
    }
#endif

}

