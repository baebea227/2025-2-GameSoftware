// 20223085 배상혁

using UnityEngine;
using System;
using System.Collections;

public class Train : MonoBehaviour
{
    [Header("Train Settings")]
    [Range(0f, 1f)]
    private float maxVolume = 0.2f;

    private float maxSpeed = 10f;
    private float brakingWeight = 1.5f;
    private float acceleration = 5f;

    private float startPos = -21f;
    private float stationPos = -4f;
    private float endPos = 30f;

    private float currentVelocity = 0f;
    private float currentSpeed = 0f;
    
    private bool isArriving = false;
    private bool isDeparting = false;

    public static Action OnTrainArrived;
    public static Action OnTrainDeparted;

    public AudioSource trainArriveSource;
    public AudioSource trainDepartSource;

    void OnEnable()
    {
        GameSceneManager.OnMainSceneReady += StartArrive;
        FlowManager.OnMainSceneEnd += StartDepart;
    }

    void OnDisable() 
    {
        GameSceneManager.OnMainSceneReady -= StartArrive;
        FlowManager.OnMainSceneEnd -= StartDepart;
    }

    void StartArrive()
    {
        transform.position = new Vector3(startPos, -0.5f, 0f);
        isArriving = true;
        isDeparting = false;
        currentVelocity = maxSpeed;

        if (trainArriveSource != null)
        {
            trainArriveSource.loop = true;
            trainArriveSource.pitch = 1f;
            
            // 0 에서 maxVolume 으로 페이드 인
            StartCoroutine(PlayArriveSoundSequence());
        }
    }

    void StartDepart()
    {
        isArriving = false;
        isDeparting = true;
        currentSpeed = 0f;

        if (trainDepartSource != null)
        {
            trainDepartSource.loop = true;
            trainDepartSource.pitch = 0.5f;
            
            // maxVolume 에서 0 으로 페이드 아웃
            StartCoroutine(FadeSound(trainDepartSource, maxVolume, 0f, 4f));
        }
    }

    void Update()
    {
        if (isArriving) ArrivePhysics();
        else if (isDeparting) DepartPhysics();
    }

    void ArrivePhysics()
    {
        float newX = Mathf.SmoothDamp(transform.position.x, stationPos, ref currentVelocity, brakingWeight);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (trainArriveSource != null && trainArriveSource.isPlaying)
        {
            float speedRatio = Mathf.Clamp01(Mathf.Abs(currentVelocity) / maxSpeed);
            trainArriveSource.pitch = Mathf.Lerp(0.5f, 1.2f, speedRatio); 
        }

        if (Mathf.Abs(transform.position.x - stationPos) < 0.05f)
        {
            transform.position = new Vector3(stationPos, transform.position.y, transform.position.z);
            isArriving = false;
            
            if (trainArriveSource != null) trainArriveSource.Stop();
            OnTrainArrived?.Invoke();
        }
    }

    void DepartPhysics()
    {
        currentSpeed += acceleration * Time.deltaTime;
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);

        if (trainDepartSource != null && trainDepartSource.isPlaying)
        {
            float speedRatio = currentSpeed / maxSpeed;
            trainDepartSource.pitch = Mathf.Lerp(0.6f, 1.1f, speedRatio);
        }

        if (transform.position.x >= endPos)
        {
            isDeparting = false;
            
            if (trainDepartSource != null) trainDepartSource.Stop();
            
            Debug.Log("퇴장 완료");
            OnTrainDeparted?.Invoke();
        }
    }

    IEnumerator FadeSound(AudioSource source, float startVol, float endVol, float duration)
    {
        source.volume = startVol;
        
        if (!source.isPlaying) source.Play();

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            source.volume = Mathf.Lerp(startVol, endVol, timer / duration);
            yield return null;
        }

        source.volume = endVol;

        // 목표 볼륨이 0이면 정지
        if (Mathf.Approximately(endVol, 0f))
        {
            source.Stop();
        }
    }

    IEnumerator PlayArriveSoundSequence()
    {
        yield return StartCoroutine(FadeSound(trainArriveSource, 0f, maxVolume, 1f));
        yield return new WaitForSeconds(2f);
        yield return StartCoroutine(FadeSound(trainArriveSource, maxVolume, 0f, 2f));
    }
}