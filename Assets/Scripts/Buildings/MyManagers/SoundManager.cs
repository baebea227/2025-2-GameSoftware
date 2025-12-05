// 20223085 배상혁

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

    // 배경음악 재생
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return; // 이미 같은 음악이면 무시

        bgmSource.clip = clip;
        bgmSource.loop = true; // 무한 반복
        bgmSource.Play();
    }

    // 효과음 재생
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        
        sfxSource.PlayOneShot(clip, masterVolume); 
    }
    
    public void StopSFX()
    {
        sfxSource.Stop();
    }
}