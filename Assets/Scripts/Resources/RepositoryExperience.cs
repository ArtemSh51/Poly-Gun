using System;
using UnityEngine;
using YG;

public class RepositoryExperience : MonoBehaviour
{
    public event Action<float> ExperienceCollected;
    public event Action<string> ExperienceFilled;

    public int CurrentLevel { get; private set; }

    public float MaxValue { get; private set; } = 100;

    public float CurrentExperience { get; private set; }

    private void Start()
    {
        LoadLevel();
        LoadExperience();
    }

    private void LoadLevel()
    {
        CurrentLevel = YG2.saves.SavedLevel;
        ExperienceFilled?.Invoke(CurrentLevel.ToString());
    }

    private void LoadExperience()
    {
        CurrentExperience = YG2.saves.SavedExperience;
        ExperienceCollected?.Invoke(CurrentExperience);
    }

    public void AddExperience(float value)
    {
        CurrentExperience += (value / (float)MaxValue);

        ExperienceCollected?.Invoke(CurrentExperience);

        YG2.saves.SavedExperience = CurrentExperience;

        YG2.SaveProgress();
    }

    public void AddLevel()
    {
        CurrentLevel++;

        CurrentExperience = 0;

        ExperienceCollected?.Invoke(CurrentExperience);
        ExperienceFilled?.Invoke(CurrentLevel.ToString());

        YG2.saves.SavedLevel = CurrentLevel;

        YG2.SaveProgress();
    }
}
