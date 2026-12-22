using UnityEngine;
using YG;

public static class CorrectLang
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        YG2.onCorrectLang += ChangeLang;
    }

    public static void ChangeLang(string lang)
    {
        if (lang != "ru" && lang != "en" && lang != "tr")
        {
            YG2.lang = "en";
        }
    }
}