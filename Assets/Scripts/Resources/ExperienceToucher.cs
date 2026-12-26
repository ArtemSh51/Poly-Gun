using System;
using UnityEngine;

public class ExperienceToucher : MonoBehaviour
{
    [SerializeField] private RepositoryExperience _repositoryExperience;

    public event Action<Experience> Touched;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Experience experience))
        {
            _repositoryExperience.AddExperience(experience.CurrentValue);

            Touched?.Invoke(experience);

            if (_repositoryExperience.CurrentExperience >= _repositoryExperience.MaxValue / _repositoryExperience.MaxValue)
            {
                _repositoryExperience.AddLevel();
            }
        }
    }
}
