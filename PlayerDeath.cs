using System.Collections;
using UnityEngine;

public enum ActorType { Player, Ghost }

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerDeath : MonoBehaviour
{
    [Header("Actor")]
    public ActorType actorType = ActorType.Player; // 프리팹/런타임에서 설정

    [Header("Refs")]
    public Animator animator;
    public PlayerMovement movement;
    public string deathZoneTag = "DeathZone";

    [Header("Respawn")]
    public float deathFreezeTime = 0.5f;

    Rigidbody2D rb;
    Collider2D col;
    bool isDead;

    static readonly int HashHit = Animator.StringToHash("Hit");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!movement) movement = GetComponent<PlayerMovement>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isDead && other.CompareTag(deathZoneTag))
            StartCoroutine(DieRoutine());
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (!isDead && other.collider.CompareTag(deathZoneTag))
            StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        isDead = true;
        if (animator) animator.SetTrigger(HashHit);
        if (movement) movement.enabled = false;

        // 물리 잠깐 정지
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        yield return new WaitForSeconds(deathFreezeTime);

        if (actorType == ActorType.Player)
        {
            // 플레이어만 런매니저에 통지 → 씬 리로드/새 러너 스폰
            RunManager.Instance.NotifyPlayerDeath();
        }
        else
        {
            // 고스트는 그냥 제거 (매니저 호출 금지)
            Destroy(gameObject);
        }
    }
}
