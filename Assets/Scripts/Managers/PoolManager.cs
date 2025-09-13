// FILE: PoolManager.cs
using System.Collections.Generic;
using UnityEngine;

public sealed class PoolManager
{
    // prefab → 비활성 인스턴스 스택
    private readonly Dictionary<GameObject, Stack<GameObject>> _pools = new();
    // 인스턴스 → 원본 prefab
    private readonly Dictionary<GameObject, GameObject> _instanceToPrefab = new();
    // prefab → 폴더 트랜스폼(정리용)
    private readonly Dictionary<GameObject, Transform> _parents = new();

    private Transform _root;

    /// 초기화(선택). root가 없으면 자동으로 @PoolRoot를 만든다.
    public void Init(Transform root = null)
    {
        if (_root != null) return;
        if (root != null) _root = root;
        else
        {
            var go = new GameObject("@PoolRoot");
            Object.DontDestroyOnLoad(go);
            _root = go.transform;
        }
    }

    private void EnsurePool(GameObject prefab)
    {
        if (_pools.ContainsKey(prefab)) return;
        _pools[prefab] = new Stack<GameObject>(32);
        var folder = new GameObject($"{prefab.name}_Pool");
        folder.transform.SetParent(_root != null ? _root : null, false);
        _parents[prefab] = folder.transform;
    }

    /// 미리 생성
    public void Prewarm(GameObject prefab, int count)
    {
        Init();
        EnsurePool(prefab);
        var parent = _parents[prefab];
        for (int i = 0; i < count; i++)
        {
            var obj = Object.Instantiate(prefab, parent);
            obj.SetActive(false);
            _pools[prefab].Push(obj);
        }
    }

    /// 꺼내오기
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        Init();
        EnsurePool(prefab);

        var stack = _pools[prefab];
        GameObject obj = stack.Count > 0 ? stack.Pop() : Object.Instantiate(prefab);

        _instanceToPrefab[obj] = prefab;

        var t = obj.transform;
        t.SetParent(parent, false);
        t.SetPositionAndRotation(position, rotation);

        if (!obj.activeSelf) obj.SetActive(true);
        if (obj.TryGetComponent<IPoolable>(out var p)) p.OnSpawn();

        return obj;
    }

    /// 컴포넌트로 바로 가져오기
    public T Get<T>(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
    {
        return Get(prefab, position, rotation, parent).GetComponent<T>();
    }

    /// 반납
    public void Release(GameObject obj)
    {
        if (obj == null) return;

        if (!_instanceToPrefab.TryGetValue(obj, out var prefab))
        {
            // 풀 소속이 아니면 그냥 파괴(프로젝트 정책에 맞게 수정 가능)
            Object.Destroy(obj);
            return;
        }

        if (obj.TryGetComponent<IPoolable>(out var p)) p.OnDespawn();

        obj.SetActive(false);
        obj.transform.SetParent(_parents[prefab], false);
        _pools[prefab].Push(obj);
        _instanceToPrefab.Remove(obj);
    }

    /// 해당 프리팹의 활성 개체 전부 반납
    public void ReleaseAll(GameObject prefab)
    {
        List<GameObject> temp = null;
        foreach (var kv in _instanceToPrefab)
        {
            if (kv.Value == prefab)
            {
                temp ??= new List<GameObject>();
                temp.Add(kv.Key);
            }
        }
        if (temp != null) foreach (var o in temp) Release(o);
    }

    /// 전체 정리(선택). destroy=true면 메모리 반납.
    public void ClearAll(bool destroy = false)
    {
        if (!destroy) return;

        foreach (var kv in _pools)
        {
            var stack = kv.Value;
            while (stack.Count > 0) Object.Destroy(stack.Pop());
        }
        foreach (var p in _parents.Values) Object.Destroy(p.gameObject);

        _pools.Clear();
        _parents.Clear();
        _instanceToPrefab.Clear();
        _root = null;
    }
}

/// 풀 사용 객체가 구현하면 스폰/반납 시 콜백
public interface IPoolable
{
    void OnSpawn();
    void OnDespawn();
}
