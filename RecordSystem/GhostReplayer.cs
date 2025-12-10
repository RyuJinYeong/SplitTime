// GhostReplayer.cs
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class GhostReplayer : MonoBehaviour
{
    public ReplayInputSource ghostInput;
    public InteractEmitter interactEmitter;

    public void Play(Recording rec)
    {
        if (!ghostInput) ghostInput = gameObject.AddComponent<ReplayInputSource>();
        if (!interactEmitter) interactEmitter = GetComponent<InteractEmitter>() ?? gameObject.AddComponent<InteractEmitter>();

        ghostInput.Play(rec);

        var move = GetComponent<PlayerMovement>();
        move.input = ghostInput;

        interactEmitter.input = ghostInput;
    }
}
