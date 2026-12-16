using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);
    private const string Vertical = nameof(Vertical);

    [SerializeField] private KeyCode _shoot = KeyCode.Mouse0;

    public event Action Shooted;

    private void Update()
    {
        if (Input.GetKeyDown(_shoot) && Time.timeScale == 1)
        {
            Shooted?.Invoke();
        }
    }

    public float GetHorizontal()
    {
        return Input.GetAxisRaw(Horizontal);
    }

    public float GetVertical()
    {
        return Input.GetAxisRaw(Vertical);
    }
}
