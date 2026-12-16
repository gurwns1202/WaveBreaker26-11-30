using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameStartCountDownPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _countdownText;
    [SerializeField] private float peakScale = 1.3f;
    [SerializeField] private float poopUpRatio = 0.2f;
    //65%부터 페이드 아웃 시작한다.
    [SerializeField] private float fadeOutStartRatio = 0.65f;
    
    
    public IEnumerator CountDown(float countdownTime)
    {
        int count = Mathf.CeilToInt(countdownTime);

        for (int i = count; i > 0; i--)
        {
            _countdownText.text = $"{i}";
            yield return StartCoroutine(AnimatePopAndFade(1.0f));
        }
        _countdownText.text = "GAME START";
        yield return StartCoroutine(AnimatePopAndFade(0.8f));
        
        gameObject.SetActive(false);
    }

    public IEnumerator AnimatePopAndFade(float duration)
    {
        float elapsed = 0f;
        RectTransform rect = _countdownText.rectTransform;
        Color color = _countdownText.color;

        rect.localScale = Vector3.one;
        color.a = 1f;
        _countdownText.color = color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            // 1. 스케일 연출 : 0~0.2 구간에서 커지고 (1.0 -> 1.3), 이후 원래 크기로 복귀 (1.3 -> 1.0)
            float scale = 0;
            if (t > poopUpRatio)
            {
                float upT = t / poopUpRatio;
                scale = Mathf.Lerp(1.0f, peakScale, Mathf.SmoothStep(0f, 1f, upT));
            }
            else
            {
                float downT = (t - poopUpRatio) / (1f - poopUpRatio);
                scale =  Mathf.Lerp(peakScale, 1.0f, Mathf.SmoothStep(0f, 1f, downT));
            }

            rect.localScale = Vector3.one * scale;
            
            //페이드 아웃 : 후반부에 서서히 투명해짐
            if (t >= fadeOutStartRatio)
            {
                float fadeT = (t - fadeOutStartRatio) / (1f - fadeOutStartRatio);
                color.a = Mathf.Lerp(1f, 0f, fadeT);
                _countdownText.color = color;
            }

            yield return null;
        }
        // 종료 시점 값 보정
        rect.localScale = Vector3.one;
        color.a = 0f;
        _countdownText.color = color;
    }
}
