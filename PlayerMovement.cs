using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
    public PlayerInputSource input;

    [Header("SFX")]
    public bool playMovementSfx = true;
    public AudioSource movementAudioSource;
    public AudioClip jumpClip;
    public AudioClip landClip;

    [Header("Move")]
    public float maxSpeed = 6f;
    public float groundAccel = 40f;
    public float airAccel = 40f;
    public float jumpImpulse = 12f;

    [Header("Checks")]
    public Vector2 groundBoxSize = new Vector2(0.9f, 0.1f);
    public Vector2 groundBoxOffset = new Vector2(0f, -0.6f);
    public Vector2 wallBoxSize = new Vector2(0.1f, 1.0f);
    public Vector2 wallBoxOffset = new Vector2(0.55f, 0f);
    public string trapTag = "DeathZone";

    [Header("Coyote Time")]
    public float coyoteTime = 0.1f;
    float coyoteTimer;

    [Header("Animation")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public float landTriggerMinFallSpeed = -0.1f;

    static readonly int HashIsWalking = Animator.StringToHash("isWalking");
    static readonly int HashIsGrounded = Animator.StringToHash("isGrounded");
    static readonly int HashVSpeed = Animator.StringToHash("vSpeed");
    static readonly int HashJump = Animator.StringToHash("Jump");
    static readonly int HashLand = Animator.StringToHash("Land");

    public Rigidbody2D rb;
    public Collider2D col;

    // --- 입력 버퍼 (Update에서 채우고 Fixed에서 소비) ---
    float bufferedInputX;         // 마지막 Update의 수평 입력
    bool bufferedJumpDown;       // Update 동안 한 번이라도 JumpDown이 들어오면 true

    // 애니/상태 보관
    bool wasGrounded;
    float prevYVel;

    // 캐시
    static readonly Collider2D[] _cache = new Collider2D[8];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.freezeRotation = true;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        if (!movementAudioSource) movementAudioSource = GetComponent<AudioSource>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!spriteRenderer) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (input == null)
            Debug.LogWarning("[PlayerMovement] PlayerInputSource가 없습니다.", this);
    }
    
    void Update()
    {
        if (input != null && input.isActiveAndEnabled)
        {
            bufferedInputX = input.GetHorizontal();
            if (input.GetJumpDown())
                bufferedJumpDown = true;   // 여러 Update 프레임 동안 들어온 edge 누적
        }

        DebugDrawGroundBox();
        DebugDrawWallBoxes();
    }

    void FixedUpdate()
    {
        bool grounded = CheckGrounded();

        // 코요테 타임
        if (grounded) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.fixedDeltaTime;

        // --- Fixed에서 입력 소비 ---
        float inputX = bufferedInputX;
        bool wantJump = bufferedJumpDown;
        bufferedJumpDown = false;   // edge는 한 틱만 유효

        // 점프(수평 모멘텀 유지)
        if (wantJump && coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            coyoteTimer = 0f;

            if (animator) animator.SetTrigger(HashJump);

            if (playMovementSfx && movementAudioSource && jumpClip)
                movementAudioSource.PlayOneShot(jumpClip);
        }

        // 수평 이동(지상/공중 동일 규칙)
        float targetX = inputX * maxSpeed;
        float accel = (Mathf.Abs(inputX) > 0.01f)
                      ? (grounded ? groundAccel : airAccel)
                      : (grounded ? groundAccel : airAccel);

        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, accel * Time.fixedDeltaTime);

        // 벽 달라붙음 방지 (플레이어 레이어는 무시)
        if (Mathf.Abs(newX) > 0.01f && HittingWall(Mathf.Sign(newX)))
            newX = 0f;

        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);

        // ===== 애니메이션 =====
        if (animator)
        {
            bool isWalking = grounded && Mathf.Abs(rb.linearVelocity.x) > 0.1f;
            animator.SetBool(HashIsWalking, isWalking);
            animator.SetBool(HashIsGrounded, grounded);
            animator.SetFloat(HashVSpeed, rb.linearVelocity.y);

            if (!wasGrounded && grounded && prevYVel < landTriggerMinFallSpeed)
            {
                animator.SetTrigger(HashLand);

                if (playMovementSfx && movementAudioSource && landClip)
                    movementAudioSource.PlayOneShot(landClip);
            }
        }

        if (spriteRenderer && Mathf.Abs(inputX) > 0.01f)
            spriteRenderer.flipX = (inputX < 0f);

        wasGrounded = grounded;
        prevYVel = rb.linearVelocity.y;
    }

    // ===== 충돌 체크 =====
    bool CheckGrounded()
    {
        Vector2 origin = (Vector2)transform.position + groundBoxOffset;
        int hits = Physics2D.OverlapBoxNonAlloc(origin, groundBoxSize, 0f, _cache);
        for (int i = 0; i < hits; i++)
        {
            var c2d = _cache[i];
            if (c2d == null || c2d == col) continue;
            if (c2d.isTrigger) continue;
            // if (c2d.CompareTag(trapTag)) continue; // 함정 바닥 제외 원하면 주석 해제
            return true;
        }
        return false;
    }

    bool HittingWall(float dir)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(wallBoxOffset.x * dir, wallBoxOffset.y);
        int hits = Physics2D.OverlapBoxNonAlloc(origin, wallBoxSize, 0f, _cache);
        for (int i = 0; i < hits; i++)
        {
            var c2d = _cache[i];
            if (c2d == null || c2d == col) continue;
            if (c2d.isTrigger) continue;
            if (c2d.CompareTag("Player")) continue; // 고스트/플레이어 간 끼임 방지
            return true;
        }
        return false;
    }

    public void SetControlEnabled(bool enabled)
    {
        this.enabled = enabled;
        if (!enabled)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    // ===== 디버그 =====
    void DebugDrawGroundBox()
    {
        Vector2 o = (Vector2)transform.position + groundBoxOffset;
        Vector2 hs = groundBoxSize * 0.5f;
        Vector3 a = new Vector3(o.x - hs.x, o.y - hs.y, 0);
        Vector3 b = new Vector3(o.x + hs.x, o.y - hs.y, 0);
        Vector3 c = new Vector3(o.x + hs.x, o.y + hs.y, 0);
        Vector3 d = new Vector3(o.x - hs.x, o.y + hs.y, 0);
        Debug.DrawLine(a, b, Color.green);
        Debug.DrawLine(b, c, Color.green);
        Debug.DrawLine(c, d, Color.green);
        Debug.DrawLine(d, a, Color.green);
    }

    void DebugDrawWallBoxes()
    {
        void Draw(float dir)
        {
            Vector2 o = (Vector2)transform.position + new Vector2(wallBoxOffset.x * dir, wallBoxOffset.y);
            Vector2 hs = wallBoxSize * 0.5f;
            Vector3 a = new Vector3(o.x - hs.x, o.y - hs.y, 0);
            Vector3 b = new Vector3(o.x + hs.x, o.y - hs.y, 0);
            Vector3 c = new Vector3(o.x + hs.x, o.y + hs.y, 0);
            Vector3 d = new Vector3(o.x - hs.x, o.y + hs.y, 0);
            Debug.DrawLine(a, b, Color.red);
            Debug.DrawLine(b, c, Color.red);
            Debug.DrawLine(c, d, Color.red);
            Debug.DrawLine(d, a, Color.red);
        }
        Draw(1f);
        Draw(-1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((Vector2)transform.position + groundBoxOffset, groundBoxSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(wallBoxOffset.x, wallBoxOffset.y), wallBoxSize);
        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(-wallBoxOffset.x, wallBoxOffset.y), wallBoxSize);
    }
}
