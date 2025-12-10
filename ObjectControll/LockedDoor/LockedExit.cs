using UnityEngine;

public class LockedExit : MonoBehaviour
{
    public KeyColor requiredColor = KeyColor.Red;

    public GameObject lockVisual;
    public GameObject unlockVisual;

    public AudioSource audioSource;
    public AudioClip sfxUnlock;

    public bool consumeKeyOnUnlock = true;  // 열 때 키 소모 여부

    Collider2D _col;
    bool _unlocked;

    void Awake()
    {
        _col = GetComponent<Collider2D>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        SetLockedVisual(true);
    }

    void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (_unlocked) return;

        // 플레이어 충돌만 검사 (태그 체크 or KeyHolder 유무)
        var holder = collision.GetComponentInParent<KeyHolder>();
        if (holder == null) return;

        // 열쇠 보유 확인
        if (!holder.HasKey(requiredColor)) return;

        // 열기
        if (consumeKeyOnUnlock) holder.ConsumeKey(requiredColor);
        Unlock();
    }

    public void Unlock()
    {
        if (_unlocked) return;
        _unlocked = true;

        if (audioSource && sfxUnlock) audioSource.PlayOneShot(sfxUnlock);

        SetLockedVisual(false);

        lockVisual.SetActive(false);
        _col.enabled = false;
        unlockVisual.SetActive(true);
    }

    void SetLockedVisual(bool locked)
    {
        if (lockVisual) lockVisual.SetActive(locked);
    }
}
