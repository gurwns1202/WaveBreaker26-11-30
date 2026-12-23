using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


public enum GameState
{
    Start,
    Playing,
    End
}
public class GameManager : Managers<GameManager>
{

    private struct RewardItem
    {
        public Sprite Icon;
        public int Amount;
    }
    
    [SerializeField] private StageDataSo _stageDataSo;
    [SerializeField] private ItemDataSo _itemDataSo;
    
    public Transform Player;
    
    public GameState GameState { get; private set; } = GameState.Start;

    public float StageTimer { get; private set; } = 0;
    public float StageElasedTime { get; private set; } = 0;
    
    private HUD _gameHud; 

    private void Start()
    {
        StageTimer = _stageDataSo.StageTimer;
        GameState = GameState.Start;
        _gameHud = GUIManager.Instance.Show<HUD>();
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
            Victory();
        }

        StageElasedTime = _stageDataSo.StageTimer - StageTimer;
        _gameHud.SetTimer(StageTimer);
    }

    private IEnumerator GameStartCountDownPopup()
    {
       yield return StartCoroutine( GUIManager.Instance.
           Show<GameStartCountDownPopup>().CountDown(_stageDataSo.StartCountDown));
       GameState = GameState.Playing;
    }

    public void Victory()
    {
        GameState = GameState.End;

        //보상 아이템 정보
        List<RewardItem> rewardItems = new List<RewardItem>();
        foreach (var rewardData in _stageDataSo.StageRewardDatas)
        {
            var itemData = _itemDataSo.GetItamData(rewardData.RewardItemId);
            if (itemData != null)
            {
                rewardItems.Add(new RewardItem
                {
                    Icon = itemData.Icon,
                    Amount = rewardData.RewardItemCount
                });
            }
        }

        var ui = GUIManager.Instance.Show<GameResultScene>();
        ui.GameVictory();
        ui.ClearRewardItems();

        foreach (var rewardItem in rewardItems)
        {
            ui.SetRewarditem(rewardItem.Icon,rewardItem.Amount );
        }
        
    }

    public void GameOver()
    {
        GameState = GameState.End;
        var ui = GUIManager.Instance.Show<GameResultScene>();
        ui. GameDefeat();
    }

    public bool IsGameEnd()
    {
        return GameState != GameState.Playing;
    }
}
