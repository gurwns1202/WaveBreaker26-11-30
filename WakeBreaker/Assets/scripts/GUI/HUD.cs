using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{

    [SerializeField]private TextMeshProUGUI TimerText;

    public void SetTimer(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);
        TimerText.text = $"{minutes}:{seconds}";
    }
}
