using System.Collections.Generic;
using UnityEngine;

public sealed class PoolManager
{
    const int MaxObjects = 200;

    // prefab -> 비활성 스택
    readonly Dictionary<GameObject, Stack<GameObject>> _pools = new();
    // instance -> prefab
    readonly Dictionary<GameObject, GameObject> _instanceToPrefab = new();

    // LRU: 가장 오래전에 despawn된 오브젝트를 앞쪽에 둠
    readonly LinkedList<GameObject> _lruInactive = new();
    readonly Dictionary<GameObject, LinkedListNode<GameObject>> _lruNodes = new();

    Transform _root;   // @pool
    int _totalCount;   // 총 관리 개수 (활성 + 비활성)

    void EnsureRoot()
    {
        if (_root) return;
        var go = GameObject.Find("@pool");
        if (!go)
        {
            go = new GameObject("@pool");
            Object.DontDestroyOnLoad(go);
        }
        _root = go.transform;
    }

    void EnsurePool(GameObject prefab)
    {
        if (!_pools.ContainsKey(prefab))
            _pools[prefab] = new Stack<GameObject>(32);
    }

    // 스택에서 특정 인스턴스 제거
    void RemoveFromStack(GameObject prefab, GameObject instance)
    {
        var src = _pools[prefab];
        if (src.Count == 0) return;

        var temp = new Stack<GameObject>(src.Count);
        bool found = false;
        while (src.Count > 0)
        {
            var o = src.Pop();
            if (!found && o == instance) { found = true; continue; }
            temp.Push(o);
        }
        while (temp.Count > 0) src.Push(temp.Pop());
    }

    void LruRemove(GameObject obj)
    {
        if (_lruNodes.TryGetValue(obj, out var node))
        {
            _lruInactive.Remove(node);
            _lruNodes.Remove(obj);
        }
    }

    // 총량 제한 체크
    void EnforceCap()
    {
        EnsureRoot();
        while (_totalCount > MaxObjects && _lruInactive.Count > 0)
        {
            var oldest = _lruInactive.First.Value;
            _lruInactive.RemoveFirst();
            _lruNodes.Remove(oldest);

            if (_instanceToPrefab.TryGetValue(oldest, out var prefab))
            {
                RemoveFromStack(prefab, oldest);
                _instanceToPrefab.Remove(oldest);
            }

            if (oldest) Object.Destroy(oldest);
            _totalCount--;
        }
    }

    // ===== 공개 API =====

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        EnsureRoot();
        EnsurePool(prefab);

        var stack = _pools[prefab];
        GameObject obj;

        if (stack.Count > 0)
        {
            obj = stack.Pop();
            LruRemove(obj);
        }
        else
        {
            obj = Object.Instantiate(prefab);
            _totalCount++;
        }

        _instanceToPrefab[obj] = prefab;

        var t = obj.transform;
        t.SetParent(parent ? parent : _root, false);
        t.SetPositionAndRotation(position, rotation);

        if (!obj.activeSelf) obj.SetActive(true);

        EnforceCap();
        return obj;
    }

    public void Despawn(GameObject instance)
    {
        if (!instance) return;

        if (!_instanceToPrefab.TryGetValue(instance, out var prefab))
        {
            Object.Destroy(instance); // 풀 외부 오브젝트
            return;
        }

        if (instance.activeSelf) instance.SetActive(false);
        instance.transform.SetParent(_root, false);

        _pools[prefab].Push(instance);

        var node = _lruInactive.AddLast(instance);
        _lruNodes[instance] = node;

        // _instanceToPrefab는 유지해야 풀 소속을 인식할 수 있음
    }
}
