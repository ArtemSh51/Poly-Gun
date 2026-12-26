using UnityEngine;

public class Spirit : MonoBehaviour
{
    [SerializeField] private SpiritMover _spiritMover;
    [SerializeField] private SpiritAttacker _spiritAttacker;

    private void Update()
    {
        _spiritMover.Move();

        _spiritAttacker.Attack();
    }
}
