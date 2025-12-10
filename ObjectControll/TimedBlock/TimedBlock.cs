using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TimedBlock : MonoBehaviour
{
    public string triggerTag = "Player";

    public GameObject activeModel;

    public float offDuration = 3.0f;

    public AudioSource audioSource;       // 오디오 소스
    public AudioClip sfxDisappear;        // 꺼질 때
    public AudioClip sfxReappear;         // 켜질 때

    // 내부 상태
    bool busy;

    void Awake()
    {
        SetActiveModel(true);
        if (!audioSource) audioSource = GetComponent<AudioSource>();
    }

    
    void OnCollisionEnter2D(Collision2D col)
    {
        if (busy) return;
        if (col.collider != null && col.collider.CompareTag(triggerTag))
            StartCoroutine(OffThenOn());
    }

    IEnumerator OffThenOn()
    {
        busy = true;
        PlayOneShotSafe(sfxDisappear);

        float warnTime = 1.0f;
        float t = 0;

        SpriteRenderer sr = activeModel.GetComponent<SpriteRenderer>();
        while (t < warnTime)
        {
            bool visible = (Mathf.FloorToInt(t * 20f) % 2) == 0;
            sr.enabled = visible;
            t += Time.deltaTime;
            yield return null;
        }
        sr.enabled = true;

        SetActiveModel(false);
        yield return new WaitForSeconds(offDuration);

        SetActiveModel(true);
        PlayOneShotSafe(sfxReappear);

        busy = false;
    }


    void SetActiveModel(bool on)
    {
        activeModel.SetActive(on);
    }

    void PlayOneShotSafe(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}
