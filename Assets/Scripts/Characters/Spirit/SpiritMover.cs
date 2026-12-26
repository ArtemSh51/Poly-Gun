using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SpiritMover : MonoBehaviour
{
    private Player _player;

    private NavMeshAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    public void SetPlayer(Player player)
    {
        if (player == null)
        {
            throw new Exception($"{player} не может быть null");
        }

        _player = player;
    }

    public void Move()
    {
        _agent.SetDestination(_player.transform.position);
    }
}
