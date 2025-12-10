using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GoalZone : MonoBehaviour
{
    public string playerTag = "Player";

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!string.IsNullOrEmpty(playerTag) && !other.CompareTag(playerTag)) return;

        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        GameFlow.Instance.OnGoalReached(root);
    }
}
