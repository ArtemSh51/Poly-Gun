using UnityEngine.SceneManagement;

public class SceneLoadingState : State
{
    private int _indexScene;

    public SceneLoadingState(int indexScene)
    {
        _indexScene = indexScene;
    }

    public override void Enter()
    {
        SceneManager.LoadScene(_indexScene);
    }
}
