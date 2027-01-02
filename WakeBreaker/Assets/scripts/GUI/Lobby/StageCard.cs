using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageCard : MonoBehaviour
{
    [SerializeField] private ColorDateSo colorDateSo;
    [SerializeField] private Image roofBg;
    [SerializeField] private Image roofline;
    [SerializeField] private Image roofLight;
    [SerializeField] private Image labelBg;
    [SerializeField] private Image stageFrameDeco;
    [SerializeField] private Image stageFrameBorder;
    
    [SerializeField] private TextMeshProUGUI modeText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descText;
    
    [SerializeField] private Image iconImage;
    [SerializeField] private List<Image> starIcons;

    [SerializeField] private Sprite activeStarIcon;
    [SerializeField] private Sprite inactiveStarIcon;

    [SerializeField] private Button playButton;
    
    private StageData _stageData;
    

    public void SetStageData(StageData stageData)
    {
        _stageData = stageData;
        nameText.text = stageData.StageName;
        descText.text = stageData.StageDescription;
        iconImage.sprite = stageData.StageIcon;


        for (int i = 0; i < starIcons.Count; i++)
        {
            if(i < stageData.StageLevel)
                starIcons[i].sprite = activeStarIcon;
            else
                starIcons[i].sprite = inactiveStarIcon;
        }

        modeText.text = stageData.StageMode switch
        {
            StageMode.Easy => "쉬움",
            StageMode.Normal => "보통",
            _ => "어려움",
        };
        SetModeColor(colorDateSo.GetModeColor(stageData.StageMode));
        
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(OnClick);
    }


    private void SetModeColor(StageModeColorTable color)
    {
        roofBg.color = color.RoofBg;
        roofline.color = color.RoofLine;
        roofLight.color = color.RoofLight;
        
        labelBg.color = color.LabelBgColor;
        modeText.color = color.LabelTextColor;
        
        stageFrameDeco.color = color.StageFrameDecoColor;
        stageFrameBorder.color = color.StageFrameBorderColor;
    }

    private void OnClick()
    {
        GameManager.Instance.SetCurrentStageData(_stageData);
        SceneLoader.Instance.LoadScene(SceneName.MainGame);
    }
    
}
