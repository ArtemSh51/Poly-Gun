using UnityEngine;

public class Viewer : MonoBehaviour, IViewer
{
    [SerializeField] private Bar _healthBar;

    public void ChangeHealthBarValue(float value)
    {
        _healthBar.ChangeBarValue(value);
    }
}
