using UnityEngine;
using YG;

public class LanguageSelector : ButtonController
{
    [SerializeField] private string _languagePrefix;

    public override void Click()
    {
        YG2.SwitchLanguage(_languagePrefix);
    }
}
