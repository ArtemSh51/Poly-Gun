using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : ButtonController
{
    [SerializeField] private int _indexScene;

    public override void Click()
    {
        SceneManager.LoadScene(_indexScene);
    }
}
