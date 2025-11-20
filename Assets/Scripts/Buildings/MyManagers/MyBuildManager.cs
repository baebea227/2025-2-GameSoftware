using UnityEditor;
using UnityEngine;

public class MyBuildManager : MonoBehaviour
{
    public static MyBuildManager Instance { get; private set; }

    public GameObject previewPrefab;
    GameObject previewObject;

    private bool canBuild = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (previewObject != null)
        {
            UpdatePreview();

            if (Input.GetMouseButtonDown(0))
            {
                if (canBuild)
                {
                    int cost = 100; // 예시 비용
                    if (MoneyManager.Instance.SpendMoney(cost))
                    {
                        Instantiate(previewPrefab, previewObject.transform.position, Quaternion.identity);
                        Debug.Log("[MyBuildManager] 건물이 성공적으로 건설되었습니다.");
                    }
                }
                else
                {
                    Debug.LogWarning("[MyBuildManager] 이 위치에는 건물을 지을 수 없습니다.");
                }
            }
        }
    }

    public void EnterBuildMode()
    {
        previewObject = Instantiate(previewPrefab);
        SetAlpha(previewObject, 0.5f);
    }

    public void UpdatePreview() {
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        previewObject.transform.position = pos;
    }

    void OnTriggerStay2D(Collider2D col) {
        canBuild = false;
    }

    void OnTriggerExit2D(Collider2D col) {
        canBuild = true;
    }

    void SetAlpha(GameObject obj, float alpha)
    {
        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();
        foreach (var renderer in renderers)
        {
            Color color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }

    public void ExitBuildMode()
    {
        Destroy(previewObject);
    }
}
