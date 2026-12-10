using UnityEngine;
using UnityEngine.Pool;

public interface ISpawnStrategy
{
        
        public GameObject SpawnObject();
        public void Release(GameObject rewardItem);
}