using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private PlayerRotator _playerRotator;
    [SerializeField] private SpiritDetector _spiritDetector;

    private void Update()
    {
        _playerMover.Move(_inputReader);

        _spiritDetector.DetectSpirits();

        _playerRotator.RotateY(_inputReader, _spiritDetector);
    }
}
