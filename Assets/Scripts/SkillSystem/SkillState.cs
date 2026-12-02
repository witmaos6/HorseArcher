using System;

[Serializable]
public class SkillState
{
    public float CurrentCooldown { get; private set; }

    public bool IsOnCooldown => CurrentCooldown > 0f;

    public bool IsActive { get; private set; }

    public bool TryBegin()
    {
        if (IsActive)
            return false;

        IsActive = true;
        return true;
    }

    public void End()
    {
        IsActive = false;
    }

    public void StartCooldown(float duration)
    {
        CurrentCooldown = Math.Max(0f, duration);
    }

    public void Tick(float deltaTime)
    {
        if (!IsOnCooldown)
            return;

        CurrentCooldown = Math.Max(0f, CurrentCooldown - deltaTime);
    }

    public void ResetCooldown()
    {
        CurrentCooldown = 0f;
    }
}