using System;
using UnityEngine;

public class ChunkGround : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private Transform[] tilemaps;

    //타일맵의 월드 크기
    [SerializeField] private Vector2 mapSize = new Vector2(32, 32);
   
    void Update()
    {
        if (player == null || tilemaps == null || tilemaps.Length == 0)
            return;

        foreach (var map in tilemaps)
        {
            //플레이어와 해당 맵의 중김 사이의 거리 차이
            float diffx = player.position.x - map.position.x;
            float diffy = player.position.y - map.position.y;
            
            // x축의 거리가 맵 크기를 넘어가면 반대편으로 2칸 이동
            if (Mathf.Abs(diffx) > mapSize.x)
            {
                float dirx = diffx > 0 ? 1f : -1f;
                map.position += Vector3.right * dirx * (mapSize.x * 2);
            }
            
            // y축의 거리가 맵 크기를 넘어가면 반대편으로 2칸 이동
            if (Mathf.Abs(diffy) > mapSize.y)
            {
                float diry = diffy > 0 ? 1f : -1f;
                map.position += Vector3.up * diry * (mapSize.y * 2);
            }
        }
    }

   

}
