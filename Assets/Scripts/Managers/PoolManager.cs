using System.Collections.Generic;
using UnityEngine;

public sealed class PoolManager
{
    const int MaxObjects = 100;

    // ───────── 내부 자료구조 ─────────
    // prefab별 풀: 비활성 리스트 + 인덱스 맵(swap-remove용)
    sealed class Pool
    {
        public readonly List<GameObject> inactive = new(32);                 // 비활성 객체들
        public readonly Dictionary<GameObject, int> index = new();           // instance -> inactive 내 인덱스
    }

    // prefab -> Pool
    readonly Dictionary<GameObject, Pool> _pools = new();

    // instance -> prefab
    readonly Dictionary<GameObject, GameObject> _instanceToPrefab = new();

    // 전역 LRU(비활성만 관리): 가장 오래전에 despawn 된 오브젝트를 앞쪽에 둔다.
    readonly LinkedList<GameObject> _lruInactive = new();
    readonly Dictionary<GameObject, LinkedListNode<GameObject>> _lruNodes = new();

    Transform _root;   // @pool
    int _totalCount;   // 총 관리 개수 (활성 + 비활성)

    // ───────── 유틸 ─────────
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

    Pool EnsurePool(GameObject prefab)
    {
        if (!_pools.TryGetValue(prefab, out var pool))
        {
            pool = new Pool();
            _pools[prefab] = pool;
        }
        return pool;
    }

    void LruRemove(GameObject obj)
    {
        if (_lruNodes.TryGetValue(obj, out var node))
        {
            _lruInactive.Remove(node);
            _lruNodes.Remove(obj);
        }
    }

    // prefab 풀의 inactive에서 instance를 O(1)로 제거 (swap-remove)
    static void RemoveFromPoolFast(Pool pool, GameObject instance)
    {
        if (!pool.index.TryGetValue(instance, out int idx)) return; // 이미 빠졌거나 활성 상태인 경우
        int last = pool.inactive.Count - 1;
        if (last < 0) return;

        if (idx != last)
        {
            var lastObj = pool.inactive[last];
            pool.inactive[idx] = lastObj;
            pool.index[lastObj] = idx;
        }
        pool.inactive.RemoveAt(last);
        pool.index.Remove(instance);
    }

    // 총량 제한 강제: 넘치는 동안 LRU에서 가장 오래된 비활성 객체를 파기 (모두 O(1))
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
                var pool = _pools[prefab];
                RemoveFromPoolFast(pool, oldest);        // ← O(1)
                _instanceToPrefab.Remove(oldest);
            }

            if (oldest) Object.Destroy(oldest);
            _totalCount--;
        }
    }

    // ───────── 공개 API ─────────
    public GameObject Spawn(GameObject prefab, Vector2 position, Quaternion rotation, Transform parent = null)
    {
        EnsureRoot();
        var pool = EnsurePool(prefab);

        GameObject obj;
        if (pool.inactive.Count > 0)
        {
            // 재사용: 리스트의 마지막에서 Pop (O(1))
            int last = pool.inactive.Count - 1;
            obj = pool.inactive[last];
            pool.inactive.RemoveAt(last);
            pool.index.Remove(obj);

            // 전역 LRU에서 제거 (O(1))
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

        EnforceCap(); // cap에 걸려도 O(1) 경로로 정리
        return obj;
    }

    public void Despawn(GameObject instance)
    {
        if (!instance) return;

        if (!_instanceToPrefab.TryGetValue(instance, out var prefab))
        {
            // 풀 외부 오브젝트는 그냥 파기
            Object.Destroy(instance);
            return;
        }

        if (instance.activeSelf) instance.SetActive(false);
        instance.transform.SetParent(_root, false);

        // prefab 풀에 비활성으로 등록 (O(1))
        var pool = _pools[prefab];
        pool.index[instance] = pool.inactive.Count;
        pool.inactive.Add(instance);

        // 전역 LRU 뒤에 추가 (O(1))
        var node = _lruInactive.AddLast(instance);
        _lruNodes[instance] = node;

        // _instanceToPrefab는 유지 (풀 소속 인식용)
    }

    // ───────── 추가: 씬 전환 시 전체 비활성화 ─────────
    public void DeactivateAll()
    {
        EnsureRoot();

        foreach (var kv in _pools)
        {
            var pool = kv.Value;

            // 1) inactive 리스트에 있는 녀석들 (이미 비활성이나 안전성 위해 다시 확인)
            for (int i = 0; i < pool.inactive.Count; i++)
            {
                var obj = pool.inactive[i];
                if (obj && obj.activeSelf)
                    obj.SetActive(false);
            }

            // 2) 활성 상태인 오브젝트들 찾기 (inactive에 없는 애들)
            foreach (var pair in _instanceToPrefab)
            {
                var obj = pair.Key;

                // 현재 prefab pool 소속인지 확인
                if (pool == _pools[pair.Value])
                {
                    if (obj && obj.activeSelf)
                        obj.SetActive(false);
                }
            }
        }
    }

}
