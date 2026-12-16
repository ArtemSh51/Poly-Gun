using System;

public class SpiritHealth : Health
{
    public event Action<Spirit> Killed;

    private void OnEnable()
    {
        SetFullHealth();
    }

    public override void Kill()
    {
        Killed?.Invoke(GetComponent<Spirit>());
    }
}
