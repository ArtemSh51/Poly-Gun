using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Blocker : ButtonController, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Toggle _toggle;
    [SerializeField] private TextMeshProUGUI _tooltip;
    [SerializeField] private int _textSizeTooltip;
    [SerializeField] private int _purchaseTextSize;

    [SerializeField] private RepositoryExperience _repositoryExperience;
    [SerializeField] private RepositoryMoney _repositoryMoney;

    [SerializeField] private int _experienceUnlock;
    [SerializeField] private int _moneyUnlock;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _tooltip.fontSize = _textSizeTooltip;
        _tooltip.text = $"Достигнете уровня: {_experienceUnlock}, монет: {_moneyUnlock}";
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.fontSize = _purchaseTextSize;
        _tooltip.text = "Купить";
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
