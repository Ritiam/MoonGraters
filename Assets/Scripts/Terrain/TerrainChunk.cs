using UnityEngine;

// Builds one square piece of the terrain as a mesh, using heights from MapData.
// Step 3 version: add it to an empty object by hand to test.
// In step 4, TerrainManager will create these for you.
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class TerrainChunk : MonoBehaviour
{
    private TerrainManager manager;
    private int startX;
    private int startZ;
    private Mesh mesh;

    private int pointsX;
    private int pointsZ;
    private Vector3[] vertices;
    private Vector3[] normals;
    private Color[] colors;
    private MeshCollider meshCollider;
    

    // Called by TerrainManager right after it creates this chunk.
    public void Init(TerrainManager owner, int firstX, int firstZ, int cells, Material material)
    {
        manager = owner;
        startX = firstX;
        startZ = firstZ;

        float cell = manager.CellSize;

        // Don't go past the edge of the map
        int cellsX = Mathf.Min(cells, manager.Width - 1 - startX);
        int cellsZ = Mathf.Min(cells, manager.Depth - 1 - startZ);
        pointsX = cellsX + 1;
        pointsZ = cellsZ + 1;

        // Place the chunk where its first point is in the world
        transform.position = manager.Origin + new Vector3(startX * cell, 0f, startZ * cell);

        // Vertices, normals and color: one per grid point
        colors = new Color[pointsX * pointsZ];
        vertices = new Vector3[pointsX * pointsZ];
        normals = new Vector3[pointsX * pointsZ];
        FillVertexData();

        // Triangles: two per cell, clockwise when seen from above.
        int[] triangles = new int[cellsX * cellsZ * 6];
        int t = 0;
        for (int z = 0; z < cellsZ; z++)
        {
            for (int x = 0; x < cellsX; x++)
            {
                int bottomLeft = z * pointsX + x;
                int bottomRight = bottomLeft + 1;
                int topLeft = bottomLeft + pointsX;
                int topRight = topLeft + 1;

                triangles[t++] = bottomLeft;
                triangles[t++] = topLeft;
                triangles[t++] = bottomRight;

                triangles[t++] = bottomRight;
                triangles[t++] = topLeft;
                triangles[t++] = topRight;
            }
        }

        // Build the mesh.
        mesh = new Mesh { name = gameObject.name };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshRenderer>().sharedMaterial = material;
        meshCollider = GetComponent<MeshCollider>();
        meshCollider.sharedMesh = mesh;
    }
    
    
    // Reads the current heights, normals and colours from the manager into the arrays
    private void FillVertexData()
    {
        float cell = manager.CellSize;
        for (int z = 0; z < pointsZ; z++)
        {
            for (int x = 0; x < pointsX; x++)
            {
                int gx = startX + x;
                int gz = startZ + z;
                int v = z * pointsX + x;

                vertices[v] = new Vector3(x * cell, manager.HeightAt(gx, gz), z * cell);
                normals[v] = manager.NormalAt(gx, gz);
                colors[v] = manager.ColorAt(gx, gz);
            }
        }
    }
    
    
    // Called by TerrainManager after a dig changed heights in this chunk
    public void Rebuild()
    {
        FillVertexData();

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.colors = colors;
        mesh.RecalculateBounds();

       
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = mesh;
    }
    
}