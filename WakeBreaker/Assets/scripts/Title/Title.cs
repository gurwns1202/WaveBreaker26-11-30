using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Title : MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI tapToStartText;
    [SerializeField] private float fadeTime = 1f;
    [SerializeField] private float startDelay = 1f;
    
    
    
    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;
        
        float alpha = Mathf.PingPong(_timer/fadeTime, 1f);
        
        Color currentColor = tapToStartText.color;
        currentColor.a = alpha;
        tapToStartText.color = currentColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_timer < startDelay)
            return;
        SceneLoader.Instance.LoadScene(SceneName.Lobby);
    }
}
