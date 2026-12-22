using UnityEngine;
using System;
using YG;

public class RepositoryMoney : MonoBehaviour
{
    public event Action<string> MoneyCollected;

    public int CurrentValue {  get; private set; }

    private void Start()
    {
        MoneyCollected?.Invoke(YG2.saves.SavedMoney.ToString());

        CurrentValue = YG2.saves.SavedMoney;
    }

    public void Add(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException($"{nameof(value)} должно быть не меньше 0");
        }

        CurrentValue += value;

        YG2.saves.SavedMoney = CurrentValue;

        YG2.SaveProgress();

        MoneyCollected?.Invoke(CurrentValue.ToString());
    }

    public void Spend(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException($"{nameof(value)} не может быть меньше 0");
        }

        CurrentValue -= value;

        MoneyCollected?.Invoke(CurrentValue.ToString());

        YG2.saves.SavedMoney = CurrentValue;

        YG2.SaveProgress();
    }
}
