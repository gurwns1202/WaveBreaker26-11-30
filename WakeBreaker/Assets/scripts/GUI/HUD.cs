using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{

    [SerializeField]private TextMeshProUGUI TimerText;

    //플레이어 체력
    [SerializeField] private Slider playerHealthBar;
    [SerializeField] private TextMeshProUGUI playerHealthText;
     
    public void SetTimer(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);
        TimerText.text = $"{minutes}:{seconds}";
    }

    public void SetPlayerHealth(int current, int max)
    {
        float ratio = (float)current / max;
        playerHealthBar.value = ratio;
        playerHealthText.text = $"{current}/{max}";
    }
}
