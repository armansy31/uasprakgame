using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Maze Size")]
    public int width = 25;
    public int height = 25;
    public float cellSize = 2f;

    [Header("Prefabs")]
    public List<GameObject> wallPrefabs;
    public GameObject floorPrefab;

    [Header("Maze Position Offset")]
    public Vector3 mazeOrigin = Vector3.zero;

    private byte[,] map;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        GenerateMaze();
    }

    public void GenerateMaze()
    {
        ClearMaze();

        map = new byte[width, height];

        // fill with walls
        for (int z = 0; z < height; z++)
            for (int x = 0; x < width; x++)
                map[x, z] = 1;

        // Prim algorithm
        int mx = 2, mz = 2;
        map[mx, mz] = 0;

        List<Vector2Int> walls = new List<Vector2Int>
        {
            new Vector2Int(mx + 1, mz),
            new Vector2Int(mx - 1, mz),
            new Vector2Int(mx, mz + 1),
            new Vector2Int(mx, mz - 1)
        };

        int loops = 0;
        while (walls.Count > 0 && loops < 5000)
        {
            int r = Random.Range(0, walls.Count);
            mx = walls[r].x;
            mz = walls[r].y;
            walls.RemoveAt(r);

            if (mx > 0 && mz > 0 && mx < width - 1 && mz < height - 1)
            {
                if (CountSquareNeighbours(mx, mz) == 1)
                {
                    map[mx, mz] = 0;
                    walls.Add(new Vector2Int(mx + 1, mz));
                    walls.Add(new Vector2Int(mx - 1, mz));
                    walls.Add(new Vector2Int(mx, mz + 1));
                    walls.Add(new Vector2Int(mx, mz - 1));
                }
            }

            loops++;
        }

        // Entrance & Exit
        map[1, 0] = 0;
        map[width - 2, height - 1] = 0;

        DrawMaze();
    }

    void ClearMaze()
    {
        foreach (var o in spawnedObjects)
            if (o != null) Destroy(o);

        spawnedObjects.Clear();
    }

    int CountSquareNeighbours(int x, int z)
    {
        int count = 0;

        if (x <= 0 || x >= width - 1 || z <= 0 || z >= height - 1)
            return 5;

        if (map[x - 1, z] == 0) count++;
        if (map[x + 1, z] == 0) count++;
        if (map[x, z - 1] == 0) count++;
        if (map[x, z + 1] == 0) count++;

        return count;
    }

    void DrawMaze()
    {
        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 pos = mazeOrigin + new Vector3(x * cellSize, 0f, z * cellSize);

                // floor
                if (floorPrefab)
                {
                    var floor = Instantiate(floorPrefab, pos, Quaternion.identity, transform);
                    spawnedObjects.Add(floor);
                }

                // wall
                if (map[x, z] == 1 && wallPrefabs.Count > 0)
                {
                    GameObject wp = wallPrefabs[Random.Range(0, wallPrefabs.Count)];
                    var wall = Instantiate(wp, pos + Vector3.up * (cellSize / 2f), Quaternion.identity, transform);
                    wall.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
                    spawnedObjects.Add(wall);
                }
            }
        }
    }
}
