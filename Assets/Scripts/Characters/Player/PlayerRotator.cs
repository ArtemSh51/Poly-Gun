using UnityEngine;

public class PlayerRotator : MonoBehaviour
{
    private Vector3 _position;

    public void RotateY(InputReader inputReader, SpiritDetector spiritDetector)
    {
        if (spiritDetector.TryGetObtainNearestSpirit(out Spirit spirit))
        {
            _position = spirit.transform.position;
            _position.y = transform.position.y;

            transform.LookAt(_position);
        }
        else
        {
            Vector3 direction = new Vector3(inputReader.GetHorizontal(), 0, inputReader.GetVertical());

            transform.LookAt(transform.position + direction);
        }
    }
}
