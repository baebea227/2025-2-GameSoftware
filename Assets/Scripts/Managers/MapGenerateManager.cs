using System;
using System.Collections.Generic;
using UnityEngine;

public enum NodeType
{
    Start,
    Store,
    RandomEvent,
    Upgrade,
    Rest,
    Boss
}

[Serializable]
public class MapNode
{
    public int column;                  // 몇 번째 열(층)
    public int row;                     // 해당 열에서 위/아래 인덱스
    public NodeType type;               // Start / Construction / Boss
    public List<MapNode> nextNodes = new List<MapNode>();  // 다음 열로 가는 연결들
}

[Serializable]
public class MapData
{
    // columns[c] = c번째 열에 있는 노드 리스트
    public List<List<MapNode>> columns = new List<List<MapNode>>();
}

public class MapGenerateManager
{
    // ------------------------
    //      설정값 (외부에서 수정 가능)
    // ------------------------

    // 열(층) 개수: 0 = 시작, 마지막 = 보스
    public int columnsCount = 6;

    // 중간 열(1 ~ columnsCount-2)에 들어갈 노드 수 범위
    public int minNodesPerColumn = 1;
    public int maxNodesPerColumn = 3;

    // 한 노드가 다음 열로 연결할 최소/최대 간선 수
    public int minConnectionsPerNode = 1;
    public int maxConnectionsPerNode = 3;


    // ------------------------
    //         상태값
    // ------------------------

    // 현재 런(run)의 맵
    public MapData CurrentMap { get; private set; }

    // 플레이어가 현재 위치한 노드
    public MapNode CurrentNode { get; private set; }

    // ------------------------
    //         공개 API
    // ------------------------

    public MapGenerateManager()
    {
        FlowManager.OnStartNewGame += StartNewRun;
    }

    /// <summary>
    /// 새로운 런 시작 → 랜덤 맵 생성
    /// </summary>
    public void StartNewRun()
    {
        CurrentMap = GenerateStructure();
        ConnectColumns(CurrentMap);
        AssignTypes(CurrentMap);

        // 시작 열의 첫 번째 노드를 현재 위치로 설정
        if (CurrentMap.columns.Count > 0 && CurrentMap.columns[0].Count > 0)
        {
            CurrentNode = CurrentMap.columns[0][0];
        }
        else
        {
            CurrentNode = null;
        }
    }

    /// <summary>
    /// 현재 노드에서 target 노드로 이동 가능한지 여부
    /// </summary>
    public bool CanMoveTo(MapNode target)
    {
        return CurrentNode != null && target != null && CurrentNode.nextNodes.Contains(target);
    }

    /// <summary>
    /// 노드 이동 (가능한 경우에만 이동)
    /// </summary>
    public void MoveTo(MapNode target)
    {
        if (CanMoveTo(target))
        {
            CurrentNode = target;
        }
    }

    // ------------------------
    //         내부 로직
    // ------------------------

    /// <summary>
    /// 열/행 구조만 있는 맵 뼈대 생성 (타입/연결 X)
    /// </summary>
    private MapData GenerateStructure()
    {
        MapData map = new MapData();

        for (int c = 0; c < columnsCount; c++)
        {
            List<MapNode> colNodes = new List<MapNode>();

            // 시작/보스 열은 항상 1개, 중간 열은 랜덤 개수
            int nodeCount;
            if (c == 0 || c == columnsCount - 1)
            {
                nodeCount = 1;
            }
            else
            {
                nodeCount = UnityEngine.Random.Range(minNodesPerColumn, maxNodesPerColumn + 1);
            }

            for (int i = 0; i < nodeCount; i++)
            {
                MapNode node = new MapNode
                {
                    column = c,
                    row = i
                };
                colNodes.Add(node);
            }

            map.columns.Add(colNodes);
        }

        return map;
    }

    /// <summary>
    /// 인접한 열끼리 노드 연결
    /// - 각 노드는 최소 1개의 다음 열 노드와 연결
    /// - 다음 열의 각 노드도 최소 1개의 이전 열 노드에서 연결을 받도록 보정
    /// </summary>
    private void ConnectColumns(MapData map)
    {
        for (int c = 0; c < map.columns.Count - 1; c++)
        {
            List<MapNode> curCol = map.columns[c];
            List<MapNode> nextCol = map.columns[c + 1];

            // 1) 현재 열의 각 노드가 여러 개의 다음 열 노드로 연결되도록
            foreach (MapNode node in curCol)
            {
                if (nextCol.Count == 0)
                    continue;

                // 노드당 연결 개수 결정 (1 ~ maxConnectionsPerNode)
                int targetCount = UnityEngine.Random.Range(minConnectionsPerNode, maxConnectionsPerNode + 1);
                targetCount = Mathf.Clamp(targetCount, 1, nextCol.Count); // 다음 열 노드 수보다 많이 연결되지 않게

                while (node.nextNodes.Count < targetCount)
                {
                    MapNode target = nextCol[UnityEngine.Random.Range(0, nextCol.Count)];
                    if (!node.nextNodes.Contains(target))
                    {
                        node.nextNodes.Add(target);
                    }
                    else
                    {
                        // 이미 그 노드와 연결되어 있으면 다른 타겟을 뽑게 루프 계속
                        // (nextCol.Count == node.nextNodes.Count 이면 더 이상 추가 불가)
                        if (node.nextNodes.Count >= nextCol.Count)
                            break;
                    }
                }
            }

            // 2) 다음 열의 각 노드는 최소 1개의 incoming 연결 보장
            foreach (MapNode nextNode in nextCol)
            {
                bool hasIncoming = false;

                foreach (MapNode n in curCol)
                {
                    if (n.nextNodes.Contains(nextNode))
                    {
                        hasIncoming = true;
                        break;
                    }
                }

                if (!hasIncoming)
                {
                    MapNode from = curCol[UnityEngine.Random.Range(0, curCol.Count)];
                    if (!from.nextNodes.Contains(nextNode))
                    {
                        from.nextNodes.Add(nextNode);
                    }
                }
            }
        }
    }

    public static NodeType GetRandomNodeType()
    {
        var values = new List<NodeType>((NodeType[])Enum.GetValues(typeof(NodeType)));
        values.Remove(NodeType.Start);
        values.Remove(NodeType.Boss);

        return values[UnityEngine.Random.Range(0, values.Count)];
    }


    /// <summary>
    /// 각 노드 타입을 Start / Construction / Boss로 지정
    /// </summary>
    private void AssignTypes(MapData map)
    {
        int lastIndex = map.columns.Count - 1;

        for (int c = 0; c < map.columns.Count; c++)
        {
            foreach (MapNode node in map.columns[c])
            {
                if (c == 0)
                {
                    node.type = NodeType.Start;
                }
                else if (c == lastIndex)
                {
                    node.type = NodeType.Boss;
                }
                else
                {
                    node.type = GetRandomNodeType();
                }
            }
        }
    }
}
