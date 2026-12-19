using System;
using UnityEngine;
using UnityEngine.UI;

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
        return Input.GetAxisRaw(Horizontal) + _fixedJoystick.Horizontal;
    }

    public float GetVertical()
    {
        return Input.GetAxisRaw(Vertical) + _fixedJoystick.Vertical;
    }
}
