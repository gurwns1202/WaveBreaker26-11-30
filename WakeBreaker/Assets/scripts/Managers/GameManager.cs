using UnityEngine;

public class GameManager : PersistentManagers<GameManager>
{
   public StageData CurrentStageData { get; private set; }

   public void SetCurrentStageData(StageData stageData)
   {
      CurrentStageData = stageData;
   }
   
   
   
}
