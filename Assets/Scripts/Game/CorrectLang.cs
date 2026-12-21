using UnityEngine;
using YG;

public static class CorrectLang
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        YG2.onCorrectLang += OnChangeLang;
    }

    public static void OnChangeLang(string lang)
    {
        if (lang != "ru" && lang != "en" && lang != "tr")
        {
            YG2.lang = "en";
        }
    }
}