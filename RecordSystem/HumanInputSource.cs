// HumanInputSource.cs
using UnityEngine;

public class HumanInputSource : PlayerInputSource
{
    public string horizontal = "Horizontal";
    public string jumpButton = "Jump";

    public override float GetHorizontal() => Input.GetAxisRaw(horizontal);
    public override bool GetJumpDown() => Input.GetButtonDown(jumpButton);
    public override bool GetInteractDown() => Input.GetKeyDown(KeyCode.E);
}
