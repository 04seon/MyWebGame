using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

/// <summary>
/// interactArea(Trigger Collider)가 붙은 오브젝트에 추가하세요.
/// Player 태그 오브젝트가 영역 안에 있을 때 E키가 활성화되고,
/// E키를 누르면 cage door가 아래로 내려갑니다.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CageDoorController : MonoBehaviour
{
    [Header("대상")]
    [Tooltip("내려갈 cage door 오브젝트")]
    [SerializeField] private Transform cageDoor;

    [Tooltip("(선택) E키 활성화 시 표시할 안내 UI 오브젝트")]
    [SerializeField] private GameObject interactPrompt;

    [Header("조건")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("문 이동 설정")]
    [Tooltip("내려가는 거리 (월드 단위, m)")]
    [SerializeField] private float lowerDistance = 3f;

    [Tooltip("내려가는 속도 (m/s)")]
    [SerializeField] private float lowerSpeed = 1f;

    private bool playerInside;
    private bool isLowering;
    private bool isLowered;
    private Vector3 targetPosition;

    private void Reset()
    {
        // 컴포넌트 추가 시 자동으로 Trigger로 설정
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        SetPrompt(false);
    }

    private void Update()
    {
        // E키 입력 처리 (플레이어가 영역 안 + 아직 내려가지 않았을 때만)
        if (playerInside && !isLowering && !isLowered && InteractPressed())
        {
            StartLowering();
        }

        // 문 내려가는 중
        if (isLowering)
        {
            cageDoor.position = Vector3.MoveTowards(
                cageDoor.position, targetPosition, lowerSpeed * Time.deltaTime);

            if ((cageDoor.position - targetPosition).sqrMagnitude < 0.0001f)
            {
                cageDoor.position = targetPosition;
                isLowering = false;
                isLowered = true;
            }
        }
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 새 Input System
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        // 기존 Input Manager
        return Input.GetKeyDown(interactKey);
#endif
    }

    private void StartLowering()
    {
        if (cageDoor == null)
        {
            Debug.LogWarning("[CageDoorController] cageDoor가 할당되지 않았습니다.", this);
            return;
        }

        targetPosition = cageDoor.position + Vector3.down * lowerDistance;
        isLowering = true;
        SetPrompt(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = true;
        if (!isLowered && !isLowering) SetPrompt(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = false;
        SetPrompt(false);
    }

    private void SetPrompt(bool active)
    {
        if (interactPrompt != null) interactPrompt.SetActive(active);
    }
}