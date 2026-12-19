using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _speed;

    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(InputReader inputReader)
    {
        float horizontal = inputReader.GetHorizontal();
        float vertical = inputReader.GetVertical();

        Vector3 moveable = (Vector3.right * horizontal + Vector3.forward * vertical).normalized * _speed * Time.deltaTime;

        if (_characterController.isGrounded)
        {
            moveable.y = -2;
        }
        else
        {
            moveable += Physics.gravity * Time.deltaTime;
        }

        _characterController.Move(moveable);
    }
}
