using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildController : MonoBehaviour
{
    public Camera mainCamera;
    public PlaceableBuildingData currentBuildingData;

    [Header("Preview Colors")]
    public Color canPlaceColor = new Color(0f, 1f, 0f, 0.5f);
    public Color cannotPlaceColor = new Color(1f, 0f, 0f, 0.5f);

    GameObject previewInstance;

    void Start()
    {
        // 그리드 초기화 (예: 100x100 크기)
        if (!Manager.Grid.IsInitialized)
        {
            Manager.Grid.init(100, 100, 1f, Vector2.zero);
        }

        if (currentBuildingData != null)
        {
            previewInstance = CreatePreview(currentBuildingData);
            previewInstance.SetActive(false);
        }
    }

    void Update()
    {
        // UI 위 입력 무시
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (previewInstance != null && previewInstance.activeSelf)
                previewInstance.SetActive(false);
            return;
        }

        // 건물 종류가 바뀌면 프리뷰 재생성
        if (currentBuildingData != null &&
            (previewInstance == null || !previewInstance.name.StartsWith(currentBuildingData.name)))
        {
            if (previewInstance != null) GameObject.Destroy(previewInstance);
            previewInstance = CreatePreview(currentBuildingData);
        }

        // 마우스 좌표 → 그리드 좌표
        Vector2 screenPos = Mouse.current.position.ReadValue();       // 스크린 좌표
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);  // 월드 좌표 변환
        Vector2Int g = Manager.Grid.WorldToGrid(worldPos);

        // 프리뷰 표시
        if (currentBuildingData != null && previewInstance != null)
        {
            previewInstance.SetActive(true);
            previewInstance.transform.position = Manager.Grid.GridToWorld(g);

            if (Manager.Grid.AreaClear(g, currentBuildingData.size))
            {
                SetPreviewColor(canPlaceColor);
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Manager.Grid.PlaceBuilding(currentBuildingData, g);
                }
            }
            else
            {
                SetPreviewColor(cannotPlaceColor);
            }
        }

        // 우클릭으로 제거
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            var info = Manager.Grid.GetBuildingAt(g);
            if (info != null)
            {
                Manager.Grid.RemoveBuilding(info);
            }
        }
    }

    // 프리뷰 생성: 프리팹을 복제해 스프라이트 컬러/알파를 조정
    GameObject CreatePreview(PlaceableBuildingData data)
    {
        GameObject preview = GameObject.Instantiate(data.prefab);
        preview.name = data.name + "_Preview";

        // 모든 콜라이더 비활성화
        foreach (var col in preview.GetComponentsInChildren<Collider2D>())
            col.enabled = false;
        foreach (var col in preview.GetComponentsInChildren<Collider>())
            col.enabled = false;

        // 스프라이트 렌더러 색상과 투명도 설정 (Color 속성이 스프라이트를 틴트합니다:contentReference[oaicite:5]{index=5})
        foreach (var sr in preview.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = 0.5f;
            sr.color = c;
        }

        // 3D 모델의 경우 Material 색상 조절
        foreach (var rend in preview.GetComponentsInChildren<Renderer>())
        {
            if (rend is SpriteRenderer) continue;
            Material newMat = new Material(rend.material);
            Color c = newMat.color;
            c.a = 0.5f;
            newMat.color = c;
            rend.material = newMat;
        }

        return preview;
    }

    // 프리뷰 색상 변경 (알파 유지)
    void SetPreviewColor(Color color)
    {
        if (previewInstance == null) return;
        foreach (var sr in previewInstance.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = color;
            c.a = sr.color.a;
            sr.color = c;
        }
        foreach (var rend in previewInstance.GetComponentsInChildren<Renderer>())
        {
            if (rend is SpriteRenderer) continue;
            Color c = color;
            c.a = rend.material.color.a;
            rend.material.color = c;
        }
    }
}
