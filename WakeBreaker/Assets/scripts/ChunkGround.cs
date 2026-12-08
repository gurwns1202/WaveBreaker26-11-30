using System;
using UnityEngine;

public class ChunkGround : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] tilemaps;

    // 타일맵의 월드 크기
    [SerializeField] private Vector2 mapSize = new Vector2(32, 32);
    
    void Update()
    {
        if(player == null || tilemaps == null || tilemaps.Length == 0)
            return;

        foreach (var map in tilemaps)
        {
            // 플레이어와 해당 맵의 중심 사이의 거리 차이
            float diffX = player.position.x - map.position.x;
            float diffY = player.position.y - map.position.y;

            // X축 거리가 맵 크기를 넘어가면 반대편으로 2칸 이동
            if (Mathf.Abs(diffX) > mapSize.x)
            {
                float dirX = diffX > 0 ? 1f : -1f;
                map.position += Vector3.right * dirX * (mapSize.x * 2);
            }

            // Y축 거리가 맵 크기를 넘어가면 반대편으로 2칸 이동
            if (Mathf.Abs(diffY) > mapSize.y)
            {
                float dirY = diffY > 0 ? 1f : -1f;
                map.position += Vector3.up * dirY * (mapSize.y * 2);
            }
        }
    }

    private Vector3[] cornerPoints = new Vector3[4];

    private void OnDrawGizmosSelected()
    {
        if (tilemaps == null || tilemaps.Length != 4) return;

        // 1. 4개 타일맵의 전체 무게중심 계산 및 좌표 복사
        Vector3 center = Vector3.zero;
        for (int i = 0; i < 4; i++)
        {
            if (tilemaps[i] == null) return;
            cornerPoints[i] = tilemaps[i].position;
            center += cornerPoints[i];
        }
        center /= 4f;

        // 2. 중앙점 기준 각도순 정렬 (LINQ 없이 Array.Sort 사용)
        System.Array.Sort(cornerPoints, (a, b) =>
        {
            float angleA = Mathf.Atan2(a.y - center.y, a.x - center.x);
            float angleB = Mathf.Atan2(b.y - center.y, b.x - center.x);
            return angleA.CompareTo(angleB);
        });

        // 3. 4개의 중심점을 이어 하나의 사각형 그리기
        Gizmos.color = Color.yellow;
        for (int i = 0; i < 4; i++)
        {
            Vector3 current = cornerPoints[i];
            Vector3 next = cornerPoints[(i + 1) % 4]; // 마지막 점(3)은 첫 번째 점(0)과 연결
        
            Gizmos.DrawLine(current, next);
            Gizmos.DrawSphere(current, 0.3f);
        }
    }
}

