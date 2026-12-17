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

    public float StageTimer { get; private set; }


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
        //Debug.Log("GameOver");
    }

    public bool IsGameEnd()
    {
        return GameState != GameState.Playing;
    }
}
