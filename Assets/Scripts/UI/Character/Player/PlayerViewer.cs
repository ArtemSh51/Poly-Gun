using TMPro;
using UnityEngine;

public class PlayerViewer : MonoBehaviour, IPlayerViewer
{
    [SerializeField] private Bar _healthBar;
    [SerializeField] private Bar _experienceBar;
    [SerializeField] private TextMeshProUGUI _textWave;
    [SerializeField] private TextMeshProUGUI _textExperience;
    [SerializeField] private TextMeshProUGUI _moneyText;

    public void ChangeHealthBarValue(float value)
    {
        _healthBar.ChangeBarValue(value);
    }

    public void ChangeExperienceBarValue(float value)
    {
        _experienceBar.ChangeBarValue(value);
    }

    public void ChangeWaveText(string text)
    {
        _textWave.text = text;
    }

    public void ChangeExperienceText(string text)
    {
        _textExperience.text = text;
    }

    public void ChangeMoneyText(string text)
    {
        _moneyText.text = text;
    }
}
