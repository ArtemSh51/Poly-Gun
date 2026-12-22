using System;

public class PlayerHealth : Health
{
    public event Action Killed;

    public override void Kill()
    {
        Killed?.Invoke();
    }
}
