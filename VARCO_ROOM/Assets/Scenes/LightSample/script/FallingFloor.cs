using UnityEngine;

/// <summary>
/// 떨어지는 플로어 기믹.
/// Player 태그 오브젝트가 올라가면 일정 시간(기본 1초) 후 떨어지기 시작하고,
/// 떨어진 지 일정 시간(기본 4초)이 지나면 원래 위치로 돌아와 다시 작동합니다.
/// 플로어 오브젝트(Collider 포함)에 추가하세요.
/// </summary>
[RequireComponent(typeof(Collider))]
public class FallingFloor : MonoBehaviour
{
    [Header("조건")]
    [SerializeField] private string playerTag = "Player";

    [Header("타이밍")]
    [Tooltip("플레이어가 밟은 뒤 떨어지기 시작하기까지의 시간(초)")]
    [SerializeField] private float fallDelay = 1f;

    [Tooltip("떨어지기 시작한 뒤 원위치로 돌아오기까지의 시간(초)")]
    [SerializeField] private float resetAfterFallTime = 4f;

    [Header("낙하")]
    [Tooltip("낙하 가속도 (m/s²). 9.81이면 중력과 동일")]
    [SerializeField] private float fallAcceleration = 9.81f;

    [Tooltip("최대 낙하 속도 (m/s)")]
    [SerializeField] private float maxFallSpeed = 20f;

    [Header("밟은 것으로 인정할 조건 (충돌용)")]
    [Tooltip("위에서 밟았는지 판정하는 법선 기준 (0~1). 클수록 평평한 윗면만 인정")]
    [SerializeField, Range(0f, 1f)] private float topContactThreshold = 0.5f;

    private enum State { Idle, Waiting, Falling }

    private State state = State.Idle;
    private float timer;
    private float fallSpeed;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Update()
    {
        switch (state)
        {
            case State.Waiting:
                timer += Time.deltaTime;
                if (timer >= fallDelay)
                {
                    state = State.Falling;
                    timer = 0f;
                    fallSpeed = 0f;
                }
                break;

            case State.Falling:
                timer += Time.deltaTime;

                fallSpeed = Mathf.Min(fallSpeed + fallAcceleration * Time.deltaTime, maxFallSpeed);
                transform.position += Vector3.down * fallSpeed * Time.deltaTime;

                if (timer >= resetAfterFallTime)
                {
                    ResetFloor();
                }
                break;
        }
    }

    private void ResetFloor()
    {
        transform.SetPositionAndRotation(startPosition, startRotation);
        state = State.Idle;
        timer = 0f;
        fallSpeed = 0f;
    }

    private void StartCountdown()
    {
        if (state != State.Idle) return;

        state = State.Waiting;
        timer = 0f;
    }

    // --- 일반 Collider + Rigidbody 플레이어일 때 ---
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag(playerTag)) return;

        // 위에서 밟았을 때만 인정 (옆/아래 접촉 무시)
        foreach (ContactPoint contact in collision.contacts)
        {
            // 접촉 법선은 '플로어 → 상대'가 아니라 '상대 → 플로어' 방향이므로 부호 주의
            if (-contact.normal.y >= topContactThreshold)
            {
                StartCountdown();
                return;
            }
        }
    }

    // --- CharacterController 플레이어이거나, 윗면에 Trigger를 따로 둘 때 ---
    // 플로어 자식으로 얇은 Trigger BoxCollider를 윗면에 올리고 이 스크립트가 있는
    // 부모에 이벤트가 전달되도록 하거나, 플로어 Collider 자체를 Trigger로 쓰지 말고
    // 아래 OnTriggerEnter를 쓰려면 이 스크립트를 Trigger 오브젝트에 추가하세요.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            StartCountdown();
        }
    }
}