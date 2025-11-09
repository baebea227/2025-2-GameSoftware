using UnityEngine;

// 그리드 셀 관리 및 배치 (실수 크기 건물 지원 버전)
//
// 이 버전은 PlaceableBuildingData의 size가 Vector2 (부동 소수점)로 표현된다는 가정 하에 작성되었습니다.
// 건물의 크기가 그리드 셀의 정수 배수가 아닌 경우에도 올바르게 동작하도록
// 각 건물이 차지하는 셀 영역을 Floor/ceil 연산을 통해 계산합니다.
//
// 예:
//   cellSize = 0.5f,
//   building size = (2.5, 1.5),
//   bottomLeft = (3.2, 2.0) (그리드 좌표)
// 라면 해당 건물은 x 방향으로 셀 인덱스 [floor(3.2)=3]부터 [ceil(3.2+2.5)=6]까지,
// y 방향으로 [floor(2.0)=2]부터 [ceil(2.0+1.5)=4]까지의 셀을 차지합니다.
//
// 기존 GridManager의 Vector2Int 기반 메소드들이 Vector2를 사용하도록 변경되었습니다.

public sealed class GridManager
{
    public class BuildingInfo
    {
        public PlaceableBuildingData Data { get; }
        public Vector2 BottomLeft { get; }
        public GameObject GameObject { get; }

        public BuildingInfo(PlaceableBuildingData data, Vector2 bottomLeft, GameObject go)
        {
            Data = data;
            BottomLeft = bottomLeft;
            GameObject = go;
        }
    }

    int gridWidth = 50, gridHeight = 50;
    float cellSize = 0.5f;
    Vector2 origin = Vector2.zero;

    // 정수 셀 단위 그리드에 더해, 부분 셀까지 사용하기 위해 subdivision을 도입합니다.
    // subdivision이 2이면 하나의 셀을 2×2개의 마이크로 셀로 나눕니다. 마이크로 셀 단위로 점유 여부를 체크하여
    // 0.5×0.5 등의 소형 건물도 한 셀 안에 여러 개 배치할 수 있습니다.
    // 필요시 subdivision 값을 더 높은 값으로 설정하여 더 세밀한 크기의 건물 배치도 지원할 수 있습니다.
    int subdivision = 2;
    BuildingInfo[,] microBuildings;
    bool[,] microOccupied;

    // 기존 정수 셀 단위 저장소는 남겨두지만 사용하지 않습니다.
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

        // 마이크로 셀 그리드 초기화
        int microWidth = gridWidth * subdivision;
        int microHeight = gridHeight * subdivision;
        microBuildings = new BuildingInfo[microWidth, microHeight];
        microOccupied = new bool[microWidth, microHeight];
    }

    /// <summary>
    /// 주어진 그리드 좌표(gx, gy)에 해당하는 월드 좌표를 반환합니다.
    /// g는 정수 혹은 실수여도 되며 셀 중심 위치가 계산됩니다.
    /// </summary>
    public Vector3 GridToWorld(Vector2 g)
    {
        float x = origin.x + g.x * cellSize + cellSize * 0.5f;
        float y = origin.y + g.y * cellSize + cellSize * 0.5f;
        return new Vector3(x, y, 0f);
    }

    /// <summary>
    /// 주어진 월드 좌표를 그리드 좌표로 변환합니다.
    /// 결과는 실수 좌표이며, 셀 인덱스에 해당하는 값이 됩니다.
    /// </summary>
    public Vector2 WorldToGrid(Vector3 world)
    {
        Vector2 local = new Vector2(world.x - origin.x, world.y - origin.y);
        float gx = local.x / cellSize;
        float gy = local.y / cellSize;
        return new Vector2(gx, gy);
    }

    bool InBounds(Vector2 g) => g.x >= 0f && g.y >= 0f && g.x < gridWidth && g.y < gridHeight;

    /// <summary>
    /// 주어진 셀(정수 또는 실수)에 건물이 차지 중인지 확인합니다.
    /// 내부적으로 floor 연산을 통해 실제 셀 인덱스를 구합니다.
    /// </summary>
    public bool IsOccupied(Vector2 g)
    {
        // 마이크로 셀 기준으로 점유 여부를 확인한다.
        int microX = Mathf.FloorToInt(g.x * subdivision);
        int microY = Mathf.FloorToInt(g.y * subdivision);
        if (microX < 0 || microY < 0 || microX >= gridWidth * subdivision || microY >= gridHeight * subdivision)
            return true;
        return microOccupied[microX, microY];
    }

    /// <summary>
    /// 주어진 좌측 하단 그리드 좌표와 크기를 가진 영역이 비어있는지 확인합니다.
    /// 영역은 실수 크기를 허용하며, 포함되는 셀 범위를 floor/ceil을 통해 계산합니다.
    /// </summary>
    public bool AreaClear(Vector2 bottomLeft, Vector2 size)
    {
        // 마이크로 셀 단위로 영역을 계산한다.
        int startMicroX = Mathf.FloorToInt(bottomLeft.x * subdivision);
        int startMicroY = Mathf.FloorToInt(bottomLeft.y * subdivision);
        int endMicroX = Mathf.CeilToInt((bottomLeft.x + size.x) * subdivision);
        int endMicroY = Mathf.CeilToInt((bottomLeft.y + size.y) * subdivision);

        for (int mx = startMicroX; mx < endMicroX; mx++)
            for (int my = startMicroY; my < endMicroY; my++)
            {
                if (mx < 0 || my < 0 || mx >= gridWidth * subdivision || my >= gridHeight * subdivision)
                    return false;
                if (microOccupied[mx, my]) return false;
            }
        return true;
    }

    /// <summary>
    /// 주어진 빌딩 데이터를 지정된 좌측 하단 셀에 배치합니다.
    /// size가 실수인 경우에도 그리드 셀을 올바르게 계산하여 배치합니다.
    /// </summary>
    public bool PlaceBuilding(PlaceableBuildingData data, Vector2 bottomLeft)
    {
        if (!AreaClear(bottomLeft, data.size)) return false;

        // 건물의 월드 중심 계산. 기존 공식을 그대로 사용하되 size가 실수라는 가정하에 작동한다.
        var bottomLeftWorld = GridToWorld(bottomLeft);
        var offset = new Vector3((data.size.x - 1f) * cellSize * 0.5f,
                                 (data.size.y - 1f) * cellSize * 0.5f,
                                 0f);
        var worldPivot = bottomLeftWorld + offset;

        GameObject obj = Manager.Pool.Spawn(data.prefab, new Vector2(worldPivot.x, worldPivot.y), Quaternion.identity);
        var info = new BuildingInfo(data, bottomLeft, obj);

        // 마이크로 셀 단위로 건물이 차지하는 영역에 정보 등록
        int startMicroX = Mathf.FloorToInt(bottomLeft.x * subdivision);
        int startMicroY = Mathf.FloorToInt(bottomLeft.y * subdivision);
        int endMicroX = Mathf.CeilToInt((bottomLeft.x + data.size.x) * subdivision);
        int endMicroY = Mathf.CeilToInt((bottomLeft.y + data.size.y) * subdivision);

        for (int mx = startMicroX; mx < endMicroX; mx++)
            for (int my = startMicroY; my < endMicroY; my++)
            {
                if (mx < 0 || my < 0 || mx >= gridWidth * subdivision || my >= gridHeight * subdivision) continue;
                microBuildings[mx, my] = info;
                microOccupied[mx, my] = true;
            }
        return true;
    }

    /// <summary>
    /// 주어진 셀 위치(실수 가능)에 해당하는 건물 정보를 반환합니다.
    /// </summary>
    public BuildingInfo GetBuildingAt(Vector2 cell)
    {
        // 마이크로 셀 단위에서 건물을 찾는다.
        int microX = Mathf.FloorToInt(cell.x * subdivision);
        int microY = Mathf.FloorToInt(cell.y * subdivision);
        if (microX < 0 || microY < 0 || microX >= gridWidth * subdivision || microY >= gridHeight * subdivision)
            return null;
        return microBuildings[microX, microY];
    }

    /// <summary>
    /// 지정된 건물을 제거하고 점유 상태를 초기화합니다.
    /// </summary>
    public void RemoveBuilding(BuildingInfo info)
    {
        if (info == null) return;
        Vector2 bottomLeft = info.BottomLeft;
        Vector2 size = info.Data.size;

        int startMicroX = Mathf.FloorToInt(bottomLeft.x * subdivision);
        int startMicroY = Mathf.FloorToInt(bottomLeft.y * subdivision);
        int endMicroX = Mathf.CeilToInt((bottomLeft.x + size.x) * subdivision);
        int endMicroY = Mathf.CeilToInt((bottomLeft.y + size.y) * subdivision);

        for (int mx = startMicroX; mx < endMicroX; mx++)
            for (int my = startMicroY; my < endMicroY; my++)
            {
                if (mx < 0 || my < 0 || mx >= gridWidth * subdivision || my >= gridHeight * subdivision) continue;
                if (microBuildings[mx, my] == info)
                {
                    microBuildings[mx, my] = null;
                    microOccupied[mx, my] = false;
                }
            }
        Manager.Pool.Despawn(info.GameObject);
    }
}