using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StageCardListView : MonoBehaviour, IBeginDragHandler,IEndDragHandler
{
    [SerializeField] private StageTableSo stageTableSo;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private StageCard cardPrefab;

    [SerializeField] private float maxScale = 1.15f;
    [SerializeField] private float minScale = 0.85f;
    [SerializeField] private float smoothSpeed = 12f;
    [SerializeField] private float distanceThreshold = 358f;

    
    //관성이 이 속도보다 느려지면 스냅 시작
    [SerializeField] private float snapStartSpeed = 300f;
    // 1초에 설정 값 만큼 이동
    [SerializeField] private float snapSpeed = 800f;

    [SerializeField] private int frontSpacerCount = 2;
    
    [SerializeField] private List<StageCard> _stageCards = new List<StageCard>();
    
    private RectTransform _viewport;
    private RectTransform _content;
    private bool _isDragging;
    
    void Start()
    {
        _viewport = scrollRect.viewport;
        _content = scrollRect.content;
        
        var stageCards = _content.GetComponentsInChildren<StageCard>();
        foreach (var stageCard in stageCards)
        {
            if (stageCard == null)
                continue;
            _stageCards.Add(stageCard);
        }
        
        RebuildStageCards(stageTableSo.StageDatabases);
    }
    
    public void RebuildStageCards(List<StageData> stageDatas)
    {
        if (_content == null || cardPrefab == null)
        {
            Debug.Log("_content == null || cardPrefab == null 입니다");
            return;
        }

        for (int i = 0; i < _stageCards.Count; i++)
        {
            if (_stageCards[i] != null)
                Destroy(_stageCards[i].gameObject);
        }
        _stageCards.Clear();

        for (int i = 0; i < stageDatas.Count; i++)
        {
            StageCard card = Instantiate(cardPrefab, _content);
            card.transform.SetSiblingIndex(frontSpacerCount + i);
            card.SetStageData(stageDatas[i]);
            _stageCards.Add(card);
        }
    }

    private void LateUpdate()
    {
        float centerX = _content.InverseTransformPoint(
            _viewport.TransformPoint(_viewport.rect.center)).x;
   
        float nearestDist = float.MaxValue;
        float nearestOffset = 0;
        
        for (int i = 0; i < _stageCards.Count; i++)
        {
            var stageCard = _stageCards[i];
            if(stageCard == null || !stageCard.gameObject.activeSelf)
                continue;
            if (!stageCard.TryGetComponent(out RectTransform rt))
                continue;
            
            Transform cardTransform = stageCard.transform;
            float offset = centerX - cardTransform.localPosition.x;
            float dist = Mathf.Abs(offset);

            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearestOffset = offset;
            }
            
            float t = Mathf.Clamp01(dist / distanceThreshold);
            float scaleVal =  Mathf.Lerp(maxScale, minScale, t);
            
            Vector3 targetScale = new Vector3(scaleVal, scaleVal, scaleVal);

            rt.localScale = smoothSpeed > 0
                ? Vector3.Lerp(rt.localScale, targetScale, Time.deltaTime * smoothSpeed)
                : targetScale;
            
        }

        Snap(nearestOffset);
    }

    private void Snap(float offset)
    {
        //드래그 중이거나 아직 빠르게 움직이는 중이면 기다린다
        if (_isDragging || Mathf.Abs(scrollRect.velocity.x) > snapStartSpeed)
            return;

        scrollRect.velocity = Vector2.zero;

        Vector2 position = _content.anchoredPosition;
        position.x += Mathf.MoveTowards(0, offset, snapSpeed * Time.deltaTime);
        _content.anchoredPosition = position;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
    }
    
    
}
