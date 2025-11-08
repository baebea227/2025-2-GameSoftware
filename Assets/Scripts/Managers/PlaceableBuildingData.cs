using UnityEngine;

[CreateAssetMenu(menuName = "Build/Placeable Building Data")]
public class PlaceableBuildingData : ScriptableObject
{
    public GameObject prefab;         // 실제 배치할 프리팹
    public Vector2 size = new Vector2(0.5f, 0.5f); // 셀 단위 크기
}
