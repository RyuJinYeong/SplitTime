// PlayerInputSource.cs
using UnityEngine;

public abstract class PlayerInputSource : MonoBehaviour
{
    public abstract float GetHorizontal();
    public abstract bool GetJumpDown();
    public virtual bool GetInteractDown() => Input.GetKeyDown(KeyCode.E);
}
