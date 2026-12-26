using System.Collections.Generic;
using UnityEngine;
using YG;

public class SlotSwitcher : MonoBehaviour
{
    [SerializeField] private List<Slot> _slots;

    [SerializeField] private int _index;

    private void OnEnable()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].Toggle.onValueChanged.AddListener(ChangeValue);

            if (_index == 0)
            {
                if (YG2.saves.InteractableGunToggles.Count != 0)
                {
                    _slots[i].Toggle.interactable = YG2.saves.InteractableGunToggles[i];

                    if (_slots[i].Toggle.interactable && _slots[i].Blocker != null)
                    {
                        Destroy(_slots[i].Blocker.gameObject);
                    }
                }
            }
            else
            {
                if (YG2.saves.InteractableSkinToggles.Count != 0)
                {
                    _slots[i].Toggle.interactable = YG2.saves.InteractableSkinToggles[i];

                    if (_slots[i].Toggle.interactable && _slots[i].Blocker != null)
                    {
                        Destroy(_slots[i].Blocker.gameObject);
                    }
                }
            }
        }
    }

    private void OnDisable()
    {
        if (_index == 0)
        {
            YG2.saves.InteractableGunToggles.Clear();

            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Toggle.onValueChanged.RemoveListener(ChangeValue);

                YG2.saves.InteractableGunToggles.Add(_slots[i].Toggle.interactable);
            }
        }
        else
        {
            YG2.saves.InteractableSkinToggles.Clear();

            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Toggle.onValueChanged.RemoveListener(ChangeValue);

                YG2.saves.InteractableSkinToggles.Add(_slots[i].Toggle.interactable);
            }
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