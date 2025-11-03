using UnityEngine;

// 그리드 셀 관리 및 배치
public sealed class GridManager
{
    public class BuildingInfo
    {
        public PlaceableBuildingData Data { get; }
        public Vector2Int BottomLeft { get; }
        public GameObject GameObject { get; }

        public BuildingInfo(PlaceableBuildingData data, Vector2Int bottomLeft, GameObject go)
        {
            Data = data;
            BottomLeft = bottomLeft;
            GameObject = go;
        }
    }

    int gridWidth = 50, gridHeight = 50;
    float cellSize = 1f;
    Vector2 origin = Vector2.zero;

    BuildingInfo[,] buildings;
    bool[,] occupied;

    public bool IsInitialized => buildings != null;
    public float CellSize => cellSize;

    public void Initialize(int width, int height, float cellSize, Vector2 origin)
    {
        gridWidth = width;
        gridHeight = height;
        this.cellSize = cellSize;
        this.origin = origin;
        buildings = new BuildingInfo[gridWidth, gridHeight];
        occupied = new bool[gridWidth, gridHeight];
    }

    public Vector3 GridToWorld(Vector2Int g)
    {
        float x = origin.x + g.x * cellSize + cellSize * 0.5f;
        float y = origin.y + g.y * cellSize + cellSize * 0.5f;
        return new Vector3(x, y, 0f);
    }

    public Vector2Int WorldToGrid(Vector3 world)
    {
        Vector2 local = new Vector2(world.x - origin.x, world.y - origin.y);
        int gx = Mathf.FloorToInt(local.x / cellSize);
        int gy = Mathf.FloorToInt(local.y / cellSize);
        return new Vector2Int(gx, gy);
    }

    bool InBounds(Vector2Int g) => g.x >= 0 && g.y >= 0 && g.x < gridWidth && g.y < gridHeight;

    public bool IsOccupied(Vector2Int g)
    {
        if (!InBounds(g)) return true;
        return occupied[g.x, g.y];
    }

    public bool AreaClear(Vector2Int bottomLeft, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
            {
                var g = new Vector2Int(bottomLeft.x + x, bottomLeft.y + y);
                if (!InBounds(g) || occupied[g.x, g.y]) return false;
            }
        return true;
    }

    public bool PlaceBuilding(PlaceableBuildingData data, Vector2Int bottomLeft)
    {
        if (!AreaClear(bottomLeft, data.size)) return false;

        var bottomLeftWorld = GridToWorld(bottomLeft);
        var offset = new Vector3((data.size.x - 1) * cellSize * 0.5f,
                                 (data.size.y - 1) * cellSize * 0.5f, 0f);
        var worldPivot = bottomLeftWorld + offset;

        GameObject obj = Manager.Pool.Spawn(data.prefab, new Vector2(worldPivot.x, worldPivot.y), Quaternion.identity);
        var info = new BuildingInfo(data, bottomLeft, obj);

        for (int x = 0; x < data.size.x; x++)
            for (int y = 0; y < data.size.y; y++)
            {
                var g = new Vector2Int(bottomLeft.x + x, bottomLeft.y + y);
                buildings[g.x, g.y] = info;
                occupied[g.x, g.y] = true;
            }
        return true;
    }

    public BuildingInfo GetBuildingAt(Vector2Int cell)
    {
        if (!InBounds(cell)) return null;
        return buildings[cell.x, cell.y];
    }

    public void RemoveBuilding(BuildingInfo info)
    {
        if (info == null) return;
        for (int x = 0; x < info.Data.size.x; x++)
            for (int y = 0; y < info.Data.size.y; y++)
            {
                var g = new Vector2Int(info.BottomLeft.x + x, info.BottomLeft.y + y);
                if (InBounds(g) && buildings[g.x, g.y] == info)
                {
                    buildings[g.x, g.y] = null;
                    occupied[g.x, g.y] = false;
                }
            }
        Manager.Pool.Despawn(info.GameObject);
    }
}
