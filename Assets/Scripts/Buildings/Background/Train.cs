using UnityEngine;
using System.Collections;

public class Train : MonoBehaviour
{
    [Header("기차 물리 설정 (이것만 조절하세요)")]
    public float maxSpeed = 15f;      // 최고 속도
    
    [Range(0.1f, 5f)]
    public float brakingWeight = 1.5f; // 멈출 때 무게감 (높을수록 밀리듯이 천천히 멈춤)
    public float acceleration = 2f;   // 출발 가속력 (낮을수록 무겁게 출발)

    [Header("위치 설정")]
    private float startPos = -21f;
    private float stationPos = -4f;
    private float endPos = 12f;

    private float currentVelocity = 0f; // SmoothDamp용 참조 변수
    private float currentSpeed = 0f;    // 출발용 속도 변수
    
    private bool isArriving = false;
    private bool isDeparting = false;

    void Start()
    {
        // 시작 위치로 이동
        transform.position = new Vector3(startPos, -0.5f, 0f);
        StartCoroutine(TrainSequence()); // 테스트용 *****************************
    }

    // 테스트용****************************
    IEnumerator TrainSequence()
    {
        // --- 1. 진입 (빠른 속도로 들어와서 무겁게 제동) ---
        isArriving = true;
        currentVelocity = maxSpeed; // 이미 최고 속도로 달리는 상태로 진입 가정
        
        // 도착할 때까지 대기
        yield return new WaitUntil(() => isArriving == false);

        // --- 2. 정차 ---
        yield return new WaitForSeconds(3f);

        // --- 3. 출발 (무겁게 가속) ---
        isDeparting = true;
        currentSpeed = 0f; // 정지 상태에서 시작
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
        }
    }
}