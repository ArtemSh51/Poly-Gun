using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YG;

public class Blocker : ButtonController, IPointerEnterHandler, IPointerExitHandler
{
    private const string RuPrefix = "ru";
    private const string TrPrefix = "tr";

    [SerializeField] private Toggle _toggle;
    [SerializeField] private TextMeshProUGUI _tooltip;
    [SerializeField] private int _textSizeTooltip;
    [SerializeField] private int _purchaseTextSize;

    [SerializeField] private string ruText = "Купить";
    [SerializeField] private string enText = "Buy";
    [SerializeField] private string trText = "Sat?n almak";

    [SerializeField] private string ruCluePart1 = "Достигнете уровня: ";
    [SerializeField] private string ruCluePart2 = ", монет: ";

    [SerializeField] private string enCluePart1 = "Reach level: ";
    [SerializeField] private string enCluePart2 = ", coins: ";

    [SerializeField] private string trCluePart1 = "Ula??lacak seviye: ";
    [SerializeField] private string trCluePart2 = ", madeni paralar: ";

    [SerializeField] private RepositoryExperience _repositoryExperience;
    [SerializeField] private RepositoryMoney _repositoryMoney;

    [SerializeField] private int _experienceUnlock;
    [SerializeField] private int _moneyUnlock;

    private string GetLocalizedMessage()
    {
        switch (YG2.lang)
        {
            case "ru":
                return ruCluePart1 + _experienceUnlock + ruCluePart2 + _moneyUnlock;

            case "tr":
                return trCluePart1 + _experienceUnlock + trCluePart2 + _moneyUnlock;

            default:
                return enCluePart1 + _experienceUnlock + enCluePart2 + _moneyUnlock;
        }
    }

    private string GetLocalizedBuy()
    {
        switch (YG2.lang)
        {
            case RuPrefix:
                return ruText;

            case TrPrefix:
                return trText;

            default:
                return enText;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _tooltip.fontSize = _textSizeTooltip;
        _tooltip.text = GetLocalizedMessage();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.fontSize = _purchaseTextSize;
        _tooltip.text = GetLocalizedBuy();
    }

    public override void Click()
    {
        if (_repositoryExperience.CurrentLevel >= _experienceUnlock && _repositoryMoney.CurrentValue >= _moneyUnlock)
        {
            _toggle.interactable = true;

            _repositoryMoney.Spend(_moneyUnlock);

            Destroy(gameObject);
        }
    }
}
