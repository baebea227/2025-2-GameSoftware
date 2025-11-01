using UnityEngine;

[CreateAssetMenu(menuName = "Build/Placeable Building Data")]
public class PlaceableBuildingData : ScriptableObject
{
    public GameObject prefab;         // 실제 배치할 프리팹
    public Vector2Int size = new Vector2Int(1, 1); // 셀 단위 크기
}
