using System.Linq;
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public KeyColor color = KeyColor.Red;

    public float pickupRadius = 1.2f;        // 플레이어가 이 거리 안으로 오면 습득
    public LayerMask playerMask;             // Player가 있는 레이어
    public float recheckInterval = 0.1f;

    public Vector2 followOffset = new(0.4f, 0.6f);
    public float followLerp = 12f;           // 위치 보간 속도

    Transform _owner;            // 따라다닐 대상(플레이어 Transform)
    KeyHolder _ownerHolder;      // 소유 플레이어의 KeyHolder
    Rigidbody2D _rb;
    Collider2D _col;
    float _timer;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (_owner == null)
        {
            // 주기적으로 근처 플레이어 탐색
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = recheckInterval;
                TryPickupNearestPlayer();
            }
            return;
        }

        // 소유 중이면 시각적으로 따라다니기 (물리X)
        Vector3 target = _owner.position + (Vector3)followOffset;
        transform.position = Vector3.Lerp(transform.position, target, followLerp * Time.deltaTime);
    }

    void TryPickupNearestPlayer()
    {
        var hits = Physics2D.OverlapCircleAll(transform.position, pickupRadius, playerMask);
        if (hits == null || hits.Length == 0) return;

        // 가장 가까운 플레이어 선택
        var nearest = hits
            .Select(h => h.GetComponentInParent<KeyHolder>())
            .Where(h => h != null)
            .OrderBy(h => Vector2.SqrMagnitude((Vector2)h.transform.position - (Vector2)transform.position))
            .FirstOrDefault();

        if (nearest == null) return;

        // 소유 확정
        _ownerHolder = nearest;
        _owner = nearest.transform;
        _ownerHolder.AddKey(color, this);

        // 물리 영향 제거(시각 전용 팔로우)
        if (_rb) { _rb.bodyType = RigidbodyType2D.Kinematic; _rb.linearVelocity = Vector2.zero; }
        if (_col) _col.enabled = false;
    }

    /// <summary>문이 열릴 때 키를 소모하면서 사라질 때 호출.</summary>
    public void ConsumeAndVanish()
    {
        // 연출을 주고 싶다면 여기에서 파티클/사운드 후 Destroy
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
#endif
}
