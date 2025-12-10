using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PressureButton : MonoBehaviour
{
    public ButtonGroup group;

    public List<string> allowedTags = new() { "Player", "Ghost" };

    [Header("Visual")]
    public Sprite upVisual;
    public Sprite downVisual;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pressSFX;
    public AudioClip releaseSFX;
    [Range(0f, 0.2f)]
    public float pitchVariation = 0.05f;

    readonly HashSet<Rigidbody2D> _occupants = new();

    void Awake()
    {
        if (!audioSource) audioSource = GetComponent<AudioSource>();
        SetPressedVisual(false);
    }

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = false;
        SetPressedVisual(false);
    }

    void OnEnable()
    {
        _occupants.Clear();
        SetPressedVisual(false);
    }
        void OnTriggerEnter2D(Collider2D other)
    {
        var rb = other.attachedRigidbody;
        if (!IsAllowed(rb)) return;
        if (_occupants.Add(rb))
        {
            if (_occupants.Count == 1) SetPressedVisual(true);
            group?.NotifyChanged();
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        var rb = other.attachedRigidbody;
        if (!IsAllowed(rb)) return;
        if (_occupants.Remove(rb))
        {
            if (_occupants.Count == 0) SetPressedVisual(false);
            group?.NotifyChanged();
        }
    }


    void OnCollisionEnter2D(Collision2D col)
    {
        if (!IsAllowed(col.rigidbody)) return;
        if (_occupants.Add(col.rigidbody))
        {
            if (_occupants.Count == 1) SetPressedState(true);
            group?.NotifyChanged();
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (!IsAllowed(col.rigidbody)) return;
        if (_occupants.Remove(col.rigidbody))
        {
            if (_occupants.Count == 0) SetPressedState(false);
            group?.NotifyChanged();
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (!IsAllowed(col.rigidbody)) return;
        if (!_occupants.Contains(col.rigidbody))
        {
            _occupants.Add(col.rigidbody);
            if (_occupants.Count == 1) SetPressedState(true);
            group?.NotifyChanged();
        }
    }

    public bool IsPressed => _occupants.Count > 0;

    bool IsAllowed(Rigidbody2D rb)
    {
        if (rb == null) return false;
        var go = rb.gameObject;
        foreach (var tag in allowedTags)
            if (go.CompareTag(tag)) return true;
        return false;
    }

    void SetPressedState(bool pressed)
    {
        SetPressedVisual(pressed);
        PlaySFX(pressed);
    }

    void SetPressedVisual(bool pressed)
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.sprite = pressed ? downVisual : upVisual;
    }

    void PlaySFX(bool pressed)
    {
        if (!audioSource) return;

        AudioClip clip = pressed ? pressSFX : releaseSFX;
        if (!clip) return;

        audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        audioSource.PlayOneShot(clip);
    }
}
