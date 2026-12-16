using System.Collections.Generic;
using UnityEngine;
using YG;

public class SlotSwitcher : MonoBehaviour
{
    [SerializeField] private List<Slot> _slots;

    private void OnEnable()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].Toggle.onValueChanged.AddListener(ChangeValue);

            if (YG2.saves.EnabledToggles.Count != 0)
            {
                _slots[i].Toggle.interactable = YG2.saves.EnabledToggles[i];

                if (_slots[i].Toggle.interactable && _slots[i].Blocker != null)
                {
                    Destroy(_slots[i].Blocker.gameObject);
                }
            }
        }
    }

    private void OnDisable()
    {
        YG2.saves.EnabledToggles.Clear();

        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].Toggle.onValueChanged.RemoveListener(ChangeValue);

            YG2.saves.EnabledToggles.Add(_slots[i].Toggle.interactable);
        }

        YG2.SaveProgress();
    }

    private void ChangeValue(bool value)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            if (_slots[i].Toggle.isOn)
            {
                _slots[i].GameObject.SetActive(true);
            }
            else
            {
                _slots[i].GameObject.SetActive(false);
            }
        }
    }
}