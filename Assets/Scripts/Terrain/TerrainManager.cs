using System.Collections.Generic;
using UnityEngine;

// Builds the whole terrain out of chunks when the game starts.
// Put it on one empty object in the game scene.
public class TerrainManager : MonoBehaviour
{
    [SerializeField] private MapData map;
    [SerializeField] private Transform chunkParent;
   
    [SerializeField] private Material chunkMaterial;
   
    [SerializeField] private int chunkCells = 64;

    [SerializeField] private GameObject[] hideOnPlay;
    
    // Separate arrays as the map data versions are the originals, these will be edited
    private ushort[] surface;
    private ushort[] rock;

    // Every chunk, by its chunk position: chunks[cx, cz].
    private TerrainChunk[,] chunks;
    private readonly HashSet<TerrainChunk> dirtyChunks = new HashSet<TerrainChunk>();
    
    private readonly List<DigPoint> digList = new List<DigPoint>();


    // Read-only info the chunks need.
    public Vector3 Origin => map.origin;
    public float CellSize => map.cellSize;
    public int Width => map.width;
    public int Depth => map.depth;

    private void Awake()
    {
        if (map == null || !map.IsValid())
        {
            Debug.LogError("TerrainManager: MapData is missing or not baked.");
            return;
        }

        foreach (GameObject obj in hideOnPlay)
        {
            if (obj != null) obj.SetActive(false);
        }

        // Copy the baked heights so digging never changes the asset
        surface = (ushort[])map.surface.Clone();
        rock = (ushort[])map.rock.Clone();
        
        BuildChunks();
    }
    
    // Rebuild each changed chunk once, after all of this frame's digs
    private void LateUpdate()
    {
        if (dirtyChunks.Count == 0) return;

        foreach (TerrainChunk chunk in dirtyChunks)
        {
            chunk.Rebuild();
        }
        dirtyChunks.Clear();
    }
    
    // Marks every chunk that touches this area of grid points for a rebuild.
    private void MarkDirty(int minX, int minZ, int maxX, int maxZ)
    {
        // Grow the area by 1 point (normals use neighbours) and 1 more for shared chunk edges
        int cxMin = Mathf.Max(0, minX - 2) / chunkCells;
        int czMin = Mathf.Max(0, minZ - 2) / chunkCells;
        int cxMax = Mathf.Min(chunks.GetLength(0) - 1, (maxX + 1) / chunkCells);
        int czMax = Mathf.Min(chunks.GetLength(1) - 1, (maxZ + 1) / chunkCells);

        for (int cz = czMin; cz <= czMax; cz++)
        {
            for (int cx = cxMin; cx <= cxMax; cx++)
            {
                dirtyChunks.Add(chunks[cx, cz]);
            }
        }
    }
    


// HOST: digs, but never more than maxVolume (m³). Returns the volume removed
// scale tells you how shallow it had to go (1 = full dig); send it to the other players
public float Dig(Vector3 worldPoint, float radius, float depth, float maxVolume, out int targetCm)
{
    int totalCm = GatherDig(worldPoint, radius, depth, out int minX, out int minZ, out int maxX, out int maxZ);

    float cellArea = CellSize * CellSize;
    int maxCm = Mathf.FloorToInt(maxVolume / cellArea * 100f);   // m³ to whole cm
    targetCm = Mathf.Min(totalCm, maxCm);

    int removedCm = ApplyDig(targetCm, totalCm, minX, minZ, maxX, maxZ);
    return removedCm / 100f * cellArea;
}

// OTHER PLAYERS: repeat the host's dig exactly, using the scale the host sent.
public void DigSync(Vector3 worldPoint, float radius, float depth, int targetCm)
{
    int totalCm = GatherDig(worldPoint, radius, depth, out int minX, out int minZ, out int maxX, out int maxZ);
    ApplyDig(targetCm, totalCm, minX, minZ, maxX, maxZ);
}

// Pass 1: find every point inside the circle and how much a full dig would take there
// Fills digPoints/digAmounts and returns the total in cm. Changes nothing 
private int GatherDig(Vector3 worldPoint, float radius, float depth,
    out int minX, out int minZ, out int maxX, out int maxZ)
{
    digList.Clear();

    float cell = CellSize;
    float gx = (worldPoint.x - Origin.x) / cell;
    float gz = (worldPoint.z - Origin.z) / cell;
    float r = radius / cell;

    minX = Mathf.Max(0, Mathf.FloorToInt(gx - r));
    maxX = Mathf.Min(Width - 1, Mathf.CeilToInt(gx + r));
    minZ = Mathf.Max(0, Mathf.FloorToInt(gz - r));
    maxZ = Mathf.Min(Depth - 1, Mathf.CeilToInt(gz + r));

    int totalCm = 0;
    for (int z = minZ; z <= maxZ; z++)
    {
        for (int x = minX; x <= maxX; x++)
        {
            float dx = x - gx;
            float dz = z - gz;
            float distSq = dx * dx + dz * dz;
            if (distSq > r * r) continue;

            float falloff = 1f - distSq / (r * r);
            int wanted = Mathf.RoundToInt(depth * 100f * falloff);

            int i = map.Index(x, z);
            int full = Mathf.Min(wanted, surface[i] - rock[i]);   // never below the rock
            if (full <= 0) continue;

            digList.Add(new DigPoint { index = i, amount = full });
            totalCm += full;
        }
    }
    return totalCm;
}

// Pass 2: lower the gathered points by their amount x scale. Returns cm removed
    private int ApplyDig(int targetCm, int totalCm, int minX, int minZ, int maxX, int maxZ)
    {
        if (targetCm <= 0 || totalCm <= 0) return 0;
        if (targetCm > totalCm) targetCm = totalCm;

        // Fair share for each point, rounded down. Remember what rounding cut off.
        int given = 0;
        for (int n = 0; n < digList.Count; n++)
        {
            DigPoint p = digList[n];
            long scaled = (long)p.amount * targetCm;
            p.amount = (int)(scaled / totalCm);
            p.remainder = (int)(scaled % totalCm);
            digList[n] = p;
            given += p.amount;
        }

        // Hand out leftover centimetres, biggest rounding loss first (ties by grid index).
        int leftover = targetCm - given;
        if (leftover > 0)
        {
            digList.Sort((a, b) => a.remainder != b.remainder
                ? b.remainder.CompareTo(a.remainder)
                : a.index.CompareTo(b.index));

            for (int k = 0; k < leftover; k++)
            {
                DigPoint p = digList[k];
                p.amount += 1;
                digList[k] = p;
            }
        }

        // Lower the terrain.
        foreach (DigPoint p in digList)
        {
            if (p.amount > 0)
            {
                surface[p.index] = (ushort)(surface[p.index] - p.amount);
            }
        }

        MarkDirty(minX, minZ, maxX, maxZ);
        return targetCm;
    }
    
    
    
    
    
    // ----------------------- BUILDING THE CHUNKS ----------------------- //

    private void BuildChunks()
    {
        // Cells along each side = points - 1
        int cellsX = map.width - 1;
        int cellsZ = map.depth - 1;

        // How many chunks fit, rounding up so the edge is covered
        int chunksX = Mathf.CeilToInt(cellsX / (float)chunkCells);
        int chunksZ = Mathf.CeilToInt(cellsZ / (float)chunkCells);
        
        chunks = new TerrainChunk[chunksX, chunksZ];

        for (int cz = 0; cz < chunksZ; cz++)
        {
            for (int cx = 0; cx < chunksX; cx++)
            {
                GameObject chunkObject = new GameObject($"Chunk {cx},{cz}");
                chunkObject.transform.SetParent(chunkParent, false);
                chunkObject.layer = chunkParent.gameObject.layer;

                TerrainChunk chunk = chunkObject.AddComponent<TerrainChunk>();
                chunk.Init(this, cx * chunkCells, cz * chunkCells, chunkCells, chunkMaterial);
                chunks[cx, cz] = chunk;
            }
        }

        Debug.Log($"TerrainManager: Built {chunksX * chunksZ} chunks ({chunksX} x {chunksZ}).");
    }
    
    // Surface height in metres at a grid point. Points outside the map use the nearest edge point.
    public float HeightAt(int x, int z)
    {
        x = Mathf.Clamp(x, 0, Width - 1);
        z = Mathf.Clamp(z, 0, Depth - 1);
        return surface[map.Index(x, z)] / 100f;
    }

    // Lighting direction, from the heights of the four neighbours.
    public Vector3 NormalAt(int x, int z)
    {
        float left = HeightAt(x - 1, z);
        float right = HeightAt(x + 1, z);
        float down = HeightAt(x, z - 1);
        float up = HeightAt(x, z + 1);
        return new Vector3(left - right, 2f * CellSize, down - up).normalized;
    }
    
    // Data for the shader, packed into a colour (each channel 0 to 1):
    // R = cheese thickness left (0 = rock showing, 1 = 30 cm or more)
    // G = how much was dug here (0 = untouched, 1 = 5 cm or more dug away)
    public Color ColorAt(int x, int z)
    {
        x = Mathf.Clamp(x, 0, Width - 1);
        z = Mathf.Clamp(z, 0, Depth - 1);
        int i = map.Index(x, z);

        float thickness = (surface[i] - rock[i]) / 30f;        // cm left, out of 30
        float dug = (map.surface[i] - surface[i]) / 5f;        // cm dug, out of 5

        return new Color(Mathf.Clamp01(thickness), Mathf.Clamp01(dug), 0f, 1f);
    }
    

}

struct DigPoint
{
    public int index;      // grid index
    public int amount;     // cm to remove
    public int remainder;  // what rounding cut off
}

