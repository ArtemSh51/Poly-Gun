using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using YG;

public class HintIndicator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const string RuPrefix = "ru";
    private const string TrPrefix = "tr";

    [SerializeField] private string ruText = "Купить";
    [SerializeField] private string enText = "Buy";
    [SerializeField] private string trText = "Sat?n almak";

    [SerializeField] private string ruCluePart1 = "Достигнете уровня: ";
    [SerializeField] private string ruCluePart2 = ", монет: ";

    [SerializeField] private string enCluePart1 = "Reach level: ";
    [SerializeField] private string enCluePart2 = ", coins: ";

    [SerializeField] private string trCluePart1 = "Ula??lacak seviye: ";
    [SerializeField] private string trCluePart2 = ", madeni paralar: ";

    [SerializeField] private TextMeshProUGUI _tooltip;
    [SerializeField] private int _textSizeTooltip;
    [SerializeField] private int _purchaseTextSize;
    [SerializeField] private Blocker _blocker;

    private string GetLocalizedMessage()
    {
        switch (YG2.lang)
        {
            case RuPrefix:
                return ruCluePart1 + _blocker.ExperienceUnlock + ruCluePart2 + _blocker.MoneyUnlock;

            case TrPrefix:
                return trCluePart1 + _blocker.ExperienceUnlock + trCluePart2 + _blocker.MoneyUnlock;

            default:
                return enCluePart1 + _blocker.ExperienceUnlock + enCluePart2 + _blocker.MoneyUnlock;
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
}
