using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using YG;

[CreateAssetMenu(fileName = "Wave")]
public class Wave : State
{
    private const int Second = 1000;

    private const string RuPrefix = "ru";
    private const string TrPrefix = "tr";

    [SerializeField] private string _ruName = "Волна";
    [SerializeField] private string _enName = "Wave";
    [SerializeField] private string _trName = "Dalga";

    [SerializeField] private int _countEnimies;
    [SerializeField] private float _timeBeforeCreation;
    [SerializeField] private float _chanceFirstSpiritAppearing;
    [SerializeField] private float _chanceSecondSpiritAppearing;
    [SerializeField] private float _chanceThirdSpiritAppearing;
    [SerializeField] private float _lifetimeWaveInscription;
    [SerializeField] private float _delayForNextWave;

    private Game _game;
    private SpiritSpawner _spiritSpawner;
    private UniTask _waveTask;

    public event Action<string> WaveTextChanged;

    public void SetGame(Game game)
    {
        _game = game;
    }

    public void SetSpiritSpawner(SpiritSpawner spiritSpawner)
    {
        _spiritSpawner = spiritSpawner;
    }

    public override void Enter()
    {
        WaveTextChanged?.Invoke($"{GetLocalizedName()} {_game.CurrentWaveIndex + 1}");

        _spiritSpawner.SetSpawn(_countEnimies, _timeBeforeCreation, new List<float>()
            {_chanceFirstSpiritAppearing, _chanceSecondSpiritAppearing, _chanceThirdSpiritAppearing});

        EraseWaveInscription().Forget();
    }

    public override void Update()
    {
        if (_spiritSpawner.CountCreatedEnimies == _spiritSpawner.CountEnimies)
        {
            if (_spiritSpawner.CurrentCountEnimies == 0)
            {
                if (_waveTask.Status != UniTaskStatus.Pending)
                {
                    if (_game.CurrentWaveIndex != _game.Waves.Length - 1)
                    {
                        _waveTask = WaitForNextWave();
                    }
                    else
                    {
                        _waveTask = WaitForWin();
                    }

                    _waveTask.Forget();
                }
            }
        }
    }

    private string GetLocalizedName()
    {
        switch (YG2.lang)
        {
            case RuPrefix:
                return _ruName;

            case TrPrefix:
                return _trName;

            default:
                return _enName;
        }
    }

    private async UniTask EraseWaveInscription()
    {
        await UniTask.Delay((int)(Second * _lifetimeWaveInscription));

        WaveTextChanged?.Invoke("");
    }

    private async UniTask WaitForNextWave()
    {
        await UniTask.Delay((int)(Second * _delayForNextWave));

        _game.MoveNextIndex();

        _game.StateMachine.ChangeState(_game.Waves[_game.CurrentWaveIndex]);
    }

    private async UniTask WaitForWin()
    {
        await UniTask.Delay((int)(Second * _delayForNextWave));

        _game.StateMachine.ChangeState(_game.Win);
    }
}
