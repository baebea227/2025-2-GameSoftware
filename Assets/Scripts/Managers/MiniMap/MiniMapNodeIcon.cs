using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapNodeIcon : MonoBehaviour
{
    [Tooltip("아이콘을 표시할 이미지 (비워두면 자기 자신 Image를 사용)")]
    [SerializeField] private Image iconImage;

    // 캐싱 (같은 Sprite를 매번 Resources.Load 하지 않도록)
    private static readonly Dictionary<NodeType, Sprite> _spriteCache = new Dictionary<NodeType, Sprite>();

    private void Reset()
    {
        if (iconImage == null)
            iconImage = GetComponent<Image>();
    }

    public void SetNodeType(NodeType type)
    {
        if (iconImage == null)
            iconImage = GetComponent<Image>();

        if (iconImage == null)
        {
            Debug.LogWarning($"MiniMapNodeIcon: Image 컴포넌트를 찾을 수 없습니다. ({name})");
            return;
        }

        Sprite sprite = GetSprite(type);
        if (sprite == null)
        {
            Debug.LogWarning($"MiniMapNodeIcon: Sprite를 찾을 수 없습니다. 경로 = Resources/MiniMap/{type}");
            return;
        }
        iconImage.gameObject.SetActive(true);
        iconImage.sprite = sprite;
    }

    private Sprite GetSprite(NodeType type)
    {
        if (_spriteCache.TryGetValue(type, out var cached))
            return cached;

        string path = $"Sprites/MiniMap/{type}"; // Start → Resources/MiniMap/Start
        Sprite loaded = Resources.Load<Sprite>(path);
        _spriteCache[type] = loaded;
        return loaded;
    }
}
