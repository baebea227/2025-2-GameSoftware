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

    // Manager���� �� ���� ȣ�����ָ� ��
    public void Initialize(GameObject host)
    {
        if (_initialized)
            return;

        // host(@Manager)�� ���� AudioSource ���, ������ �߰�
        _audioSource = host.GetComponent<AudioSource>();
        if (_audioSource == null)
            _audioSource = host.AddComponent<AudioSource>();

        _audioSource.loop = true;

        InitBgmTable();

        // �� �̺�Ʈ ����
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;

        // ���� Ȱ��ȭ�� �� �������� �� �� ���
        var activeScene = SceneManager.GetActiveScene();
        PlayBgmForScene(activeScene.name);

        _initialized = true;
    }

    // �ʿ��ϸ� Manager.OnDestroy �ʿ��� ȣ���ؼ� �̺�Ʈ ����
    public void Dispose()
    {
        if (!_initialized)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        _initialized = false;
    }

    // �� �̸� - ��� ��� - ���� �� ����
    private void InitBgmTable()
    {
        _bgmTable = new Dictionary<string, BgmInfo>
        {
            { "MainMenu", new BgmInfo("Sound/music-loop-bundle-download_2024_q4/MainSceneBGM", 0.1f) },
            { GameSceneManager.MapSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/SampleSceneBGM", 0.1f) },
            { GameSceneManager.BattleSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/SampleSceneBGM", 0.1f) },
            { GameSceneManager.StoreSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/ShopBGM", 0.1f) },
            { GameSceneManager.UpgradeSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/ShopBGM", 0.1f) },
            { GameSceneManager.RestSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/RestSceneBGM", 0.1f) },
            { GameSceneManager.BossSceneName, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/Dawn", 1f) },
            { GameSceneManager.GameOverScene, new BgmInfo("Sound/music-loop-bundle-download_2024_q4/PlayerDieBGM", 0.3f) },
        };
    }

    // �� �ε�(����)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBgmForScene(scene.name);
    }

    // �� ��ε�(����)
    private void OnSceneUnloaded(Scene scene)
    {
        StopBgm();
    }

    // �� �̸��� �´� BGM ���
    public void PlayBgmForScene(string sceneName)
    {
        if (_audioSource == null)
            return;

        if (!_bgmTable.TryGetValue(sceneName, out var info))
        {
            // ���� ������ BGM ��
            StopBgm();
            return;
        }

        AudioClip clip = Resources.Load<AudioClip>(info.Path);

        if (clip == null)
        {
            Debug.LogWarning($"[BGMManager] Resources���� BGM�� ã�� �� �����ϴ�. path = {info.Path}");
            return;
        }

        // ���� Ŭ���̸� �ٽ� �ǵ帱 �ʿ� ����
        if (_audioSource.clip == clip && _audioSource.isPlaying)
            return;

        _audioSource.clip = clip;
        _audioSource.volume = info.Volume;
        _audioSource.Play();
    }

    // �������� ������Ű�� ���� ���� ��� ����
    public void StopBgm()
    {
        if (_audioSource == null)
            return;

        _audioSource.Stop();
        _audioSource.clip = null;
    }
}
