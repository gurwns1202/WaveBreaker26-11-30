using UnityEngine;

public class GameManager : Managers<GameManager>
{
    [SerializeField] StageDataSo _stageDataSo;
    public Transform Player;

    private float _stageTimer;
    
    
    private void Start()
    {
        _stageTimer = _stageDataSo.StageTimer;
    }

    private void Update()
    {
        _stageTimer -= Time.deltaTime;
        if (_stageTimer <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("GameOver");
    }
    
   // private bool IsGameOver()
   // {
    //    return _stageDataSo.StageTimer <= 0;
    //}
    
}
