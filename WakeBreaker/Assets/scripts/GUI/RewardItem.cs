using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardItem : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    public void SetItemData(Sprite itemIcon, int count)
    {
        icon.sprite = itemIcon;
        countText.text = count.ToString();
    }
    
    
}
