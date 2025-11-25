using UnityEngine;
using System;
using System.Collections;

public class Train : MonoBehaviour
{
    public float maxSpeed = 15f;      // 최고 속도

    public static Action OnTrainArrived;
    public static Action OnTrainDeparted;
    
    [Range(0.1f, 5f)]
    public float brakingWeight = 1.5f; // 멈출 때 무게감 (높을수록 밀리듯이 천천히 멈춤)
    public float acceleration = 2f;   // 출발 가속력 (낮을수록 무겁게 출발)

    private float startPos = -21f;
    private float stationPos = -4f;
    private float endPos = 30f;

    private float currentVelocity = 0f; // SmoothDamp용 참조 변수
    private float currentSpeed = 0f;    // 출발용 속도 변수
    
    private bool isArriving = false;
    private bool isDeparting = false;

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
    }

    void StartDepart()
    {
        isArriving = false;
        isDeparting = true;
        currentSpeed = 0f;
    }

    void Update()
    {
        if (isArriving)
        {
            ArrivePhysics();
        }
        else if (isDeparting)
        {
            DepartPhysics();
        }
    }

    // [도착]: SmoothDamp를 사용하여 "관성"을 구현
    // 목표 지점에 스프링처럼 부드럽게 달라붙는 방식
    void ArrivePhysics()
    {
        // 현재 위치에서 목표 위치(stationPos)로 부드럽게 이동
        // brakingWeight가 클수록 목표 지점에 도달하는 시간이 길어짐 (무거워 보임)
        float newX = Mathf.SmoothDamp(
            transform.position.x, 
            stationPos, 
            ref currentVelocity, 
            brakingWeight
        );

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // 목표 지점에 거의 도달했으면 강제로 고정하고 종료
        if (Mathf.Abs(transform.position.x - stationPos) < 0.05f)
        {
            transform.position = new Vector3(stationPos, transform.position.y, transform.position.z);
            isArriving = false;
            OnTrainArrived?.Invoke();
        }
    }

    // [출발]: 가속도를 누적하여 "탄력"을 구현
    void DepartPhysics()
    {
        // 시간 흐름에 따라 속도가 점점 붙음 (v = v0 + at)
        currentSpeed += acceleration * Time.deltaTime;

        // 최고 속도 제한
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

        // 이동
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);

        // 화면 밖으로 나가면 종료
        if (transform.position.x >= endPos)
        {
            isDeparting = false;
            Debug.Log("퇴장 완료");
            OnTrainDeparted?.Invoke();
        }
    }
}