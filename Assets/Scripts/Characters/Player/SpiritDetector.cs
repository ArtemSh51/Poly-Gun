using System.Collections.Generic;
using UnityEngine;

public class SpiritDetector : MonoBehaviour
{
    [SerializeField] private int _countSpirits;
    [SerializeField] private int _radius;

    private Collider[] _colliders;
    private List<Spirit> _spirits = new List<Spirit>();

    public int Radius => _radius; 

    private void Start()
    {
        _colliders = new Collider[_countSpirits];
    }

    public void DetectSpirits()
    {
        _spirits.Clear();

        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders);

        for (int i = 0; i < count; i++)
        {
            if (_colliders[i].TryGetComponent(out Spirit spirit))
            {
                _spirits.Add(spirit);
            }
        }
    }

    public bool TryGetObtainNearestSpirit(out Spirit spirit)
    {
        spirit = null;

        float maxFloat = float.MaxValue;

        for (int i = 0; i < _spirits.Count; i++)
        {
            if (Vector3.Distance(transform.position, _spirits[i].transform.position) < maxFloat)
            {
                maxFloat = Vector3.Distance(transform.position, _spirits[i].transform.position);

                spirit = _spirits[i];

                return true;
            }
        }

        return false;
    }
}
