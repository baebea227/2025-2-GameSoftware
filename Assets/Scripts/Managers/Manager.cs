using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Manager : MonoBehaviour
{
    static Manager s_instance;

    PoolManager _pool = new PoolManager();
    SpawnManager _spawn = new SpawnManager();
    FlowManager _flow = new FlowManager();
    MapGenerateManager _mapGenerate = new MapGenerateManager();
    GameSceneManager _scene = new GameSceneManager();
    HPManager _hp = new HPManager();
    PlayerManager _player = new PlayerManager();
    BGMManager _bgm = new BGMManager();

    public static Manager Instance { get { init(); return s_instance; } }
    public static PoolManager Pool { get { return Instance._pool; } }
    public static SpawnManager Spawn { get { return Instance._spawn; } }
    public static FlowManager Flow { get { return Instance._flow; } }
    public static MapGenerateManager MapGenerate { get { return Instance._mapGenerate; } }
    public static GameSceneManager Scene { get { return Instance._scene; } }
    public static HPManager HP { get { return Instance._hp; } }
    public static PlayerManager Player { get { return Instance._player; } }
    public static BGMManager BGM { get { return Instance._bgm; } }


    void Start()
    {
        init();
        _bgm.Initialize(gameObject);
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

    public void Call(){}
}
