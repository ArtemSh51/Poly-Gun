using System;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);
    private const string Vertical = nameof(Vertical);

    [SerializeField] private KeyCode _shoot = KeyCode.Mouse0;
    [SerializeField] private FixedJoystick _fixedJoystick;
    [SerializeField] private Button _button;

    public event Action Shooted;

    private void OnEnable()
    {
        _button.onClick.AddListener(Shoot);
    }

    private void Update()
    {
        if (Input.GetKeyDown(_shoot) && Time.timeScale == 1)
        {
            Shooted?.Invoke();
        }
    }

    private void OnDisable()
    {
        _button.onClick.AddListener(Shoot);
    }

    private void Shoot()
    {
        Shooted?.Invoke();
    }

    public float GetHorizontal()
    {
        if (YG2.envir.isMobile)
        {
            return _fixedJoystick.Horizontal;
        }
        else
        {
            return Input.GetAxisRaw(Horizontal);
        }
    }

    public float GetVertical()
    {
        if (YG2.envir.isMobile)
        {
            return _fixedJoystick.Vertical;
        }
        else
        {
            return Input.GetAxisRaw(Vertical);
        }
    }
}
