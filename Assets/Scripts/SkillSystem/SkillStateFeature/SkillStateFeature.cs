

using UnityEngine;

public abstract class SkillStateFeature
{
    public virtual void Tick(float deltaTime) { }
}

public sealed class CooldownStateFeature : SkillStateFeature
{
    public float CurrentCooldown { get; private set; }

    public float Duration { get; private set; }

    public bool IsOnCooldown => CurrentCooldown > 0f;

    public void StartCooldown(float duration)
    {
        Duration = duration;
        CurrentCooldown = duration;
    }

    public override void Tick(float deltaTime)
    {
        if (!IsOnCooldown)
            return;

        CurrentCooldown = Mathf.Max(0f, CurrentCooldown - deltaTime);
    }
}

public sealed class ChargeStateFeature : SkillStateFeature
{
    public bool IsCharging { get; private set; }
    public float CurrentCharge { get; private set; }
    public float MaxCharge { get; private set; }

    public bool IsFullCharge => CurrentCharge >= MaxCharge;

    public void StartCharge(float maxCharge)
    {
        MaxCharge = maxCharge;
        CurrentCharge = 0f;
        IsCharging = true;
    }

    public void StopCharge()
    {
        IsCharging = false;
    }

    public override void Tick(float deltaTime)
    {
        if (!IsCharging)
            return;

        CurrentCharge = Mathf.Min(CurrentCharge + deltaTime, MaxCharge);
    }
}
