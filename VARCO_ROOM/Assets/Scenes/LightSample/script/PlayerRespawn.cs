using UnityEngine;

/// <summary>
/// 리스폰 포인트 오브젝트에 추가하세요.
/// Player 태그가 붙은 오브젝트를 찾아, 지정한 높이(기본 -8) 이하로 떨어지면
/// 이 오브젝트의 위치(와 Y 회전)로 이동시킵니다.
/// 리스폰 시 이펙트(파티클 프리팹)와 효과음(SFX)을 재생할 수 있습니다.
/// </summary>
public class PlayerRespawn : MonoBehaviour
{
    [Header("리스폰")]
    [Tooltip("이 높이(월드 Y) 이하로 떨어지면 리스폰")]
    [SerializeField] private float respawnHeight = -8f;

    [Tooltip("체크하면 리스폰 포인트의 회전(Y축)도 플레이어에 적용")]
    [SerializeField] private bool applyRotation = true;

    [Header("리스폰 이펙트")]
    [Tooltip("리스폰 위치(도착 지점)에서 생성할 이펙트 프리팹 (비워두면 이펙트 없음)")]
    [SerializeField] private GameObject respawnEffectPrefab;

    [Tooltip("(선택) 떨어진 위치(출발 지점)에서 생성할 이펙트 프리팹")]
    [SerializeField] private GameObject departEffectPrefab;

    [Tooltip("이펙트 위치 오프셋 (리스폰 위치 기준)")]
    [SerializeField] private Vector3 effectOffset = Vector3.zero;

    [Tooltip("이펙트를 이 시간(초) 뒤에 자동 삭제")]
    [SerializeField] private float effectLifetime = 3f;

    [Tooltip("체크하면 이펙트를 플레이어의 자식으로 붙여서 따라다니게 함")]
    [SerializeField] private bool attachEffectToPlayer = false;

    [Header("리스폰 SFX")]
    [Tooltip("리스폰될 때 재생할 효과음 (비워두면 소리 없음)")]
    [SerializeField] private AudioClip respawnSfx;

    [Tooltip("(선택) 떨어져서 사라질 때 재생할 효과음")]
    [SerializeField] private AudioClip departSfx;

    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;

    [Tooltip("체크하면 거리와 상관없이 항상 같은 크기로 들림 (2D). 해제하면 3D 소리")]
    [SerializeField] private bool playSfx2D = true;

    private Transform player;
    private CharacterController playerController;
    private Rigidbody playerRb;

    private void Start()
    {
        FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found == null) return;

        player = found.transform;
        playerController = found.GetComponent<CharacterController>();
        playerRb = found.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // 플레이어가 아직 없거나 교체(재생성)된 경우 다시 찾음
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        if (player.position.y <= respawnHeight)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        // 출발 지점(떨어진 위치) 이펙트 / 사운드
        if (departEffectPrefab != null)
        {
            SpawnEffect(departEffectPrefab, player.position, player.rotation, null);
        }
        PlaySfx(departSfx, player.position);

        // CharacterController는 활성 상태에서 transform을 바꾸면 위치가 덮어써질 수 있어 잠시 끔
        if (playerController != null) playerController.enabled = false;

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero; // Unity 6 미만 버전이면 rb.velocity로 변경
            playerRb.angularVelocity = Vector3.zero;
        }

        player.position = transform.position;
        if (applyRotation)
        {
            player.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        if (playerController != null) playerController.enabled = true;

        // Rigidbody의 경우 물리 위치도 즉시 동기화
        Physics.SyncTransforms();

        // 도착 지점(리스폰 위치) 이펙트 / 사운드
        SpawnEffect(respawnEffectPrefab, transform.position + effectOffset, player.rotation,
                    attachEffectToPlayer ? player : null);
        PlaySfx(respawnSfx, transform.position);
    }

    private void SpawnEffect(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (prefab == null) return;

        GameObject fx = Instantiate(prefab, position, rotation, parent);
        if (effectLifetime > 0f)
        {
            Destroy(fx, effectLifetime);
        }
    }

    private void PlaySfx(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;

        if (playSfx2D)
        {
            // 2D: 위치와 상관없이 항상 일정한 크기로 재생
            GameObject temp = new GameObject("RespawnSfx");
            temp.transform.position = position;
            AudioSource source = temp.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = sfxVolume;
            source.spatialBlend = 0f;
            source.Play();
            Destroy(temp, clip.length + 0.1f);
        }
        else
        {
            // 3D: 해당 위치에서 거리 감쇠가 적용되어 재생
            AudioSource.PlayClipAtPoint(clip, position, sfxVolume);
        }
    }
}