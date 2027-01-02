using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public enum GameState
{
    Start,
    Playing,
    End
}
public class LevelManager : Managers<LevelManager>
{

    private struct RewardItem
    {
        public Sprite Icon;
        public int Amount;
    }
    
    [SerializeField] private ItemDataSo itemDataSo;
    
    public Transform Player;
    
    public GameState GameState { get; private set; } = GameState.Start;

    public float StageTimer { get; private set; } = 0;
    public float StageElasedTime { get; private set; } = 0;

    public StageData CurrentStageData{ get; private set; }
    
    private HUD _gameHud;

    private void Start()
    {
#if UNITY_EDITOR
        
        if (GameManager.Instance.CurrentStageData == null) ;
        {
            SetCurrentStageData(StageTableSo.GetDefaultStageData());
            return;
        }
#endif
        SetCurrentStageData(GameManager.Instance.CurrentStageData);  
    }

    public void SetCurrentStageData(StageData stageData)
    {
        CurrentStageData = stageData;
        StageTimer = CurrentStageData.StageTimer;
        GameState = GameState.Start;
        _gameHud = GUIManager.Instance.Show<HUD>();
        StartCoroutine(GameStartCountDownPopup());
    }
    
    private void Update()
    {
        if (GameState != GameState.Playing)
            return;
        if (IsGameEnd())
            return;
        StageTimer -= Time.deltaTime;
        if (StageTimer <= 0)
        {
            StageTimer = 0;
            Victory();
        }

        StageElasedTime = CurrentStageData.StageTimer - StageTimer;
        _gameHud.SetTimer(StageTimer);
    }

    private IEnumerator GameStartCountDownPopup()
    {
       yield return StartCoroutine( GUIManager.Instance.
           Show<GameStartCountDownPopup>().CountDown(CurrentStageData.StartCountDown));
       GameState = GameState.Playing;
    }

    public void Victory()
    {
        GameState = GameState.End;

        //보상 아이템 정보
        List<RewardItem> rewardItems = new List<RewardItem>();
        foreach (var rewardData in CurrentStageData.StageRewardDatas)
        {
            var itemData = itemDataSo.GetItamData(rewardData.RewardItemId);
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
