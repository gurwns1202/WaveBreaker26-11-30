using UnityEngine;


public enum GameState
{
    Playing,
    End
}
public class GameManager : Managers<GameManager>
{
    [SerializeField] StageDataSo _stageDataSo;
    public Transform Player;
    
    public GameState GameState { get; private set; } = GameState.Playing;

    private float _stageTimer;
   
    
    private void Start()
    {
        _stageTimer = _stageDataSo.StageTimer;
        GameState = GameState.Playing;
       StartCoroutine( GUIManager.Instance.
           GameStartCountDownPopup.CountDown(3));
    }

    private void Update()
    {
        if (IsGameEnd())
            return;
        _stageTimer -= Time.deltaTime;
        if (_stageTimer <= 0)
        {
            _stageTimer = 0;
            GameOver();
        }
        GUIManager.Instance.GameHud.SetTimer(_stageTimer);
    }

    private void GameOver()
    {
        GameState = GameState.End;
        //Debug.Log("GameOver");
    }

    public bool IsGameEnd()
    {
        return GameState == GameState.End;
    }
}
