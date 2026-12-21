using UnityEngine;
using YG;

public class Game : MonoBehaviour
{
    public const int IndexLoseScene = 2;
    public const int IndexWinScene = 3;

    public Wave[] Waves => _waves;

    [SerializeField] private Wave[] _waves;
    [SerializeField] private PlayerHealth _playerHealth;

    [SerializeField] private SpiritSpawner _spiritSpawner;

    public StateMachine StateMachine { get; private set; }

    public SceneLoadingState Lose {  get; private set; }

    public SceneLoadingState Win {  get; private set; }

    public int CurrentWaveIndex { get; private set; }

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        StateMachine = new StateMachine();
        Lose = new SceneLoadingState(IndexLoseScene);
        Win = new SceneLoadingState(IndexWinScene);

        for (int i = 0; i < _waves.Length; i++)
        {
            _waves[i].SetGame(this);
            _waves[i].SetSpiritSpawner(_spiritSpawner);
        }

        StateMachine.Initialize(_waves[CurrentWaveIndex]);
    }

    private void OnEnable()
    {
        _playerHealth.Killed += LoadLoseScene;
    }

    private void Update()
    {
        StateMachine.Update();
    }

    private void OnDisable()
    {
        _playerHealth.Killed -= LoadLoseScene;
    }

    public void MoveNextIndex()
    {
        CurrentWaveIndex++;
    }

    private void LoadLoseScene()
    {
        StateMachine.ChangeState(Lose);
    }
}
