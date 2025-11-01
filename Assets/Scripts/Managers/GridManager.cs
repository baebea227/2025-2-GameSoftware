using UnityEngine;

public sealed class GridManager
{
    // 내부 클래스: 배치된 건물 정보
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

    // 그리드 설정
    int gridWidth = 50;
    int gridHeight = 50;
    float cellSize = 1f;
    Vector2 origin = Vector2.zero;

    // 셀 상태 저장
    BuildingInfo[,] buildings;
    bool[,] occupied;

    // 초기화 – 게임 시작 시 Manager에서 호출
    public void init(int width, int height, float cellSize, Vector2 origin)
    {
        this.gridWidth = width;
        this.gridHeight = height;
        this.cellSize = cellSize;
        this.origin = origin;
        buildings = new BuildingInfo[gridWidth, gridHeight];
        occupied = new bool[gridWidth, gridHeight];
    }

    // 그리드 ↔ 월드 좌표 변환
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

    bool InBounds(Vector2Int g) =>
        g.x >= 0 && g.y >= 0 && g.x < gridWidth && g.y < gridHeight;

    bool IsOccupied(Vector2Int g)
    {
        if (!InBounds(g)) return true;
        return occupied[g.x, g.y];
    }

    // 지정 영역이 모두 비어있는지 검사
    public bool AreaClear(Vector2Int bottomLeft, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int g = new Vector2Int(bottomLeft.x + x, bottomLeft.y + y);
                if (!InBounds(g) || IsOccupied(g)) return false;
            }
        return true;
    }

    // 건물 배치
    public bool PlaceBuilding(PlaceableBuildingData data, Vector2Int bottomLeft)
    {
        if (!AreaClear(bottomLeft, data.size))
            return false;

        // 월드 중앙 좌표
        Vector3 worldCenter = GridToWorld(bottomLeft + new Vector2Int(data.size.x / 2, data.size.y / 2));
        // 풀에서 오브젝트 꺼내기 – 계속 instantiate하지 않아 성능 향상:contentReference[oaicite:1]{index=1}
        GameObject obj = Manager.Pool.Spawn(data.prefab, worldCenter, Quaternion.identity);
        var info = new BuildingInfo(data, bottomLeft, obj);

        // 셀 채우기
        for (int x = 0; x < data.size.x; x++)
            for (int y = 0; y < data.size.y; y++)
            {
                Vector2Int g = new Vector2Int(bottomLeft.x + x, bottomLeft.y + y);
                buildings[g.x, g.y] = info;
                occupied[g.x, g.y] = true;
            }
        return true;
    }

    // 특정 셀의 건물 정보 반환
    public BuildingInfo GetBuildingAt(Vector2Int g)
    {
        if (!InBounds(g)) return null;
        return buildings[g.x, g.y];
    }

    // 건물 제거
    public void RemoveBuilding(BuildingInfo info)
    {
        if (info == null) return;

        for (int x = 0; x < info.Data.size.x; x++)
            for (int y = 0; y < info.Data.size.y; y++)
            {
                Vector2Int g = new Vector2Int(info.BottomLeft.x + x, info.BottomLeft.y + y);
                if (InBounds(g) && buildings[g.x, g.y] == info)
                {
                    buildings[g.x, g.y] = null;
                    occupied[g.x, g.y] = false;
                }
            }
        // 오브젝트를 풀에 반환
        Manager.Pool.Despawn(info.GameObject);
    }

    // 그리드 초기화 여부 확인
    public bool IsInitialized => buildings != null;
}
