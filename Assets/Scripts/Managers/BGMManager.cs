using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager
{
    private class BgmInfo
    {
        public string Path;
        public float Volume;

        public BgmInfo(string path, float volume)
        {
            Path = path;
            Volume = volume;
        }
    }

    private AudioSource _audioSource;
    private Dictionary<string, BgmInfo> _bgmTable;
    private bool _initialized = false;

    // Manager에서 한 번만 호출해주면 됨
    public void Initialize(GameObject host)
    {
        if (_initialized)
            return;

        // host(@Manager)에 붙은 AudioSource 사용, 없으면 추가
        _audioSource = host.GetComponent<AudioSource>();
        if (_audioSource == null)
            _audioSource = host.AddComponent<AudioSource>();

        _audioSource.loop = true;

        InitBgmTable();

        // 씬 이벤트 구독
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;

        // 현재 활성화된 씬 기준으로 한 번 재생
        var activeScene = SceneManager.GetActiveScene();
        PlayBgmForScene(activeScene.name);

        _initialized = true;
    }

    // 필요하면 Manager.OnDestroy 쪽에서 호출해서 이벤트 해제
    public void Dispose()
    {
        if (!_initialized)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        _initialized = false;
    }

    // 씬 이름 - 브금 경로 - 볼륨 값 정의
    private void InitBgmTable()
    {
        _bgmTable = new Dictionary<string, BgmInfo>
        {
            { "MainMenu", new BgmInfo("Sound/music-loop-bundle-download_2024_q4/MainSceneBGM", 0.4f) },
            { GameSceneManager.MapSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/SampleSceneBGM", 0.4f) },
            { GameSceneManager.BattleSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/SampleSceneBGM", 0.4f) },
            { GameSceneManager.StoreSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/ShopBGM", 0.4f) },
            { GameSceneManager.UpgradeSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/ShopBGM", 0.4f) },
            { GameSceneManager.RestSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/RestSceneBGM", 0.4f) },
            { GameSceneManager.BossSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/Dawn", 1f) },
            { GameSceneManager.GameOverScene, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/PlayerDieBGM", 1f) },
        };
    }

    // 씬 로드(시작)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBgmForScene(scene.name);
    }

    // 씬 언로드(종료)
    private void OnSceneUnloaded(Scene scene)
    {
        StopBgm();
    }

    // 씬 이름에 맞는 BGM 재생
    public void PlayBgmForScene(string sceneName)
    {
        if (_audioSource == null)
            return;

        if (!_bgmTable.TryGetValue(sceneName, out var info))
        {
            // 매핑 없으면 BGM 끔
            StopBgm();
            return;
        }

        AudioClip clip = Resources.Load<AudioClip>(info.Path);

        if (clip == null)
        {
            Debug.LogWarning($"[BGMManager] Resources에서 BGM을 찾을 수 없습니다. path = {info.Path}");
            return;
        }

        // 같은 클립이면 다시 건드릴 필요 없음
        if (_audioSource.clip == clip && _audioSource.isPlaying)
            return;

        _audioSource.clip = clip;
        _audioSource.volume = info.Volume;
        _audioSource.Play();
    }

    // 수동으로 정지시키고 싶을 때도 사용 가능
    public void StopBgm()
    {
        if (_audioSource == null)
            return;

        _audioSource.Stop();
        _audioSource.clip = null;
    }
}
