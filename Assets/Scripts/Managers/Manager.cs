using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// ∏≈¥œ¿˙ ΩÃ±€≈Ê
public class Manager : MonoBehaviour
{
    static Manager s_instance;

    PoolManager _pool = new PoolManager();
    BuildManager _build = new BuildManager();
    SpawnManager _spawn = new SpawnManager();
    FlowManager _flow = new FlowManager();
    MapGenerateManager _mapGenerate = new MapGenerateManager();

    public static Manager Instance { get { init(); return s_instance; } }
    public static PoolManager Pool { get { return Instance._pool; } }
    public static BuildManager Build { get { return Instance._build; } }
    public static SpawnManager Spawn { get { return Instance._spawn; } }
    public static FlowManager Flow { get { return Instance._flow; } }
    public static MapGenerateManager MapGenerate { get { return Instance._mapGenerate; } }


    void Start()
    {
        init();
    }

    void Update()
    {
        _build?.Tick();
    }

    static void init()
    {
        if (s_instance == null)
        {
            GameObject go = GameObject.Find("@Manager");
            if (go == null)
            {
                go = new GameObject { name = "@Manager" };
                go.AddComponent<Manager>();
            }
            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Manager>();
        }
    }

    private void OnDestroy()
    {
        _build.Dispose();
    }
}
