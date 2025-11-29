using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource; // 배경음악용 스피커
    [SerializeField] private AudioSource sfxSource; // 효과음용 스피커

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;

    private void Awake()
    {
        // 싱글톤 패턴 (게임 내에 단 하나만 존재)
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바뀌어도 파괴되지 않음
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 🎵 배경음악 재생 (반복 재생)
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return; // 이미 같은 음악이면 무시

        bgmSource.clip = clip;
        bgmSource.loop = true; // 무한 반복
        bgmSource.Play();
    }

    // 🔊 효과음 재생 (중첩 가능)
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        
        // PlayOneShot은 소리가 겹쳐도 끊기지 않고 위에 덮어씌워 재생됨 (총소리, 버튼음 등에 필수)
        sfxSource.PlayOneShot(clip, masterVolume); 
    }
    
    // 🔊 효과음 정지 (필요할 때)
    public void StopSFX()
    {
        sfxSource.Stop();
    }
}