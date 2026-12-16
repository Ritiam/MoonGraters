using UnityEngine;

// The baked map: cheese and rock heights on a grid.
[CreateAssetMenu(menuName = "Cheese Moon/Map Data", fileName = "Map Data")]
public class MapData : ScriptableObject
{
    public Vector3 origin;         
    public float cellSize = 0.25f;  
    public int width;             
    public int depth;             

    // Heights in centimetres above the origin, one per point, row by row.
    [HideInInspector] public ushort[] surface;  // top of the cheese
    [HideInInspector] public ushort[] rock;     // ground limit

    public int Index(int x, int z) => z * width + x;

    public bool IsValid()
    {
        return surface != null && rock != null && surface.Length == width * depth && rock.Length == width * depth;
    }
        
}