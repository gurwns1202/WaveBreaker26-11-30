using System;
using System.Collections;
using UnityEngine;


public enum GameState
{
    Start,
    Playing,
    End
}
public class GameManager : Managers<GameManager>
{
    [SerializeField] StageDataSo _stageDataSo;
    public Transform Player;
    
    public GameState GameState { get; private set; } = GameState.Start;

    public float StageTimer { get; private set; } = 0;
    public float StageElasedTime { get; private set; } = 0;


    private void Start()
    {
        StageTimer = _stageDataSo.StageTimer;
        GameState = GameState.Start;
       StartCoroutine(GameStartCountDownPopup());
    }
    
    

    private void Update()
    {
        if (IsGameEnd())
            return;
        StageTimer -= Time.deltaTime;
        if (StageTimer <= 0)
        {
            StageTimer = 0;
            GameOver();
        }

        StageElasedTime = _stageDataSo.StageTimer - StageTimer;
        GUIManager.Instance.GameHud.SetTimer(StageTimer);
    }

    private IEnumerator GameStartCountDownPopup()
    {
       yield return StartCoroutine( GUIManager.Instance.
            GameStartCountDownPopup.CountDown(_stageDataSo.StartCountDown));
       GameState = GameState.Playing;
    }

    private void GameOver()
    {
        GameState = GameState.End;
    }

    public bool IsGameEnd()
    {
        return GameState != GameState.Playing;
    }
}
