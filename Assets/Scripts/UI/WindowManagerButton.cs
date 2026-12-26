using System.Collections.Generic;
using UnityEngine;

public class WindowManagerButton : ButtonController
{
    [SerializeField] private List<Canvas> _windowsClosed;
    [SerializeField] private Canvas _windowOpened;

    public override void Click()
    {
        for (int i = 0; i < _windowsClosed.Count; i++)
        {
            _windowsClosed[i].gameObject.SetActive(false);
        }

        _windowOpened.gameObject.SetActive(true);
    }
}
