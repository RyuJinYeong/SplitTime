using System.Collections.Generic;
using UnityEngine;

public class LeverSwitch : MonoBehaviour
{
    public Vector2 interactBoxSize = new Vector2(2.0f, 1.0f); // 레이 사이즈
    public Vector2 interactBoxOffset = new Vector2(0f, 0.4f); // 레이 기준점
    public LayerMask playerLayer;
    public float useCooldown = 0.2f;
    float _coolTimer;

    public List<GameObject> targets = new();

    public SpriteRenderer leverSR;
    public Sprite spriteOn;   // 레버 ON 상태 스프라이트
    public Sprite spriteOff;  // 레버 OFF 상태 스프라이트
    public Animator animator;
    static readonly int HashUse = Animator.StringToHash("Attack");

    public AudioSource audioSource;
    public AudioClip sfxOn;
    public AudioClip sfxOff;

    bool _isOn = true;
    static readonly Collider2D[] _overlapCache = new Collider2D[4];

    void Awake()
    {
        if (!leverSR) leverSR = GetComponentInChildren<SpriteRenderer>();
        if (!audioSource) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_coolTimer > 0f) _coolTimer -= Time.deltaTime;

        bool near = IsPlayerInInteractBox();

        /*
        if (near && _coolTimer <= 0f && Input.GetKeyDown(KeyCode.E))
        {
            ApplyState(!_isOn, playSfx: true, playAnim: true);
            _coolTimer = useCooldown;
        }*/
    }

    public bool TryUseExternal()
    {
        if (_coolTimer > 0f) return false;
        ApplyState(!_isOn, playSfx: true, playAnim: true);
        _coolTimer = useCooldown;
        return true;
    }

    bool IsPlayerInInteractBox()
    {
        Vector2 origin = (Vector2)transform.position + interactBoxOffset;
        int hits = Physics2D.OverlapBoxNonAlloc(origin, interactBoxSize, 0f, _overlapCache, playerLayer);        
        return hits > 0;
    }

    void ApplyState(bool on, bool playSfx, bool playAnim)
    {
        _isOn = on;

        for (int i = 0; i < targets.Count; i++)
        {
            var go = targets[i];
            if (!go) continue;
            go.SetActive(on);
        }

        if (leverSR)
            leverSR.sprite = on ? spriteOn : spriteOff;

        if (playAnim && animator)
            animator.SetTrigger(HashUse);

        if (playSfx && audioSource)
            audioSource.PlayOneShot(on ? sfxOn : sfxOff);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.35f);
        Vector3 center = (Vector2)transform.position + interactBoxOffset;
        Gizmos.DrawCube(center, interactBoxSize);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, interactBoxSize);
    }
}
