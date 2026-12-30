using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ColorDate", menuName = "Data/ColorDateSo")]
public class ColorDateSo : ScriptableObject
{
    public StageModeColorTable EasyMode;
    public StageModeColorTable NormalMode;   
    public StageModeColorTable HardMode;

    public StageModeColorTable GetModeColor(StageMode mode)
    {
        return mode switch
        {
            StageMode.Easy => EasyMode,
            StageMode.Normal => NormalMode,
            _ => HardMode
        };
    }

#if UNITY_EDITOR
    [ContextMenu("난이도별 색상 채우기")]
    private void FillColors()
    {
        // 초록
        EasyMode = new StageModeColorTable
        {
            RoofBg = new Color32(0x2F, 0x7A, 0x3A, 255),
            RoofLine = new Color32(0x14, 0x48, 0x1D, 255),
            RoofLight = new Color32(0x3E, 0x94, 0x49, 255),
            LabelBgColor = new Color32(0x13, 0x45, 0x1C, 255),
            LabelTextColor = new Color32(0x8F, 0xE3, 0x9A, 255),
            StageFrameDecoColor = new Color32(0x24, 0x4A, 0x2A, 255),
            StageFrameBorderColor = new Color32(0x78, 0xD6, 0x84, 255)
        };

        // 파랑
        NormalMode = new StageModeColorTable
        {
            RoofBg = new Color32(0x2A, 0x5C, 0x94, 255),
            RoofLine = new Color32(0x10, 0x30, 0x5A, 255),
            RoofLight = new Color32(0x38, 0x72, 0xB0, 255),
            LabelBgColor = new Color32(0x0F, 0x2E, 0x57, 255),
            LabelTextColor = new Color32(0x86, 0xBD, 0xF7, 255),
            StageFrameDecoColor = new Color32(0x22, 0x3A, 0x58, 255),
            StageFrameBorderColor = new Color32(0x71, 0xB0, 0xF7, 255)
        };

        // 빨강 (원래 카드 색)
        HardMode = new StageModeColorTable
        {
            RoofBg = new Color32(0x91, 0x28, 0x29, 255),
            RoofLine = new Color32(0x6B, 0x0D, 0x11, 255),
            RoofLight = new Color32(0xA5, 0x32, 0x34, 255),
            LabelBgColor = new Color32(0x69, 0x0F, 0x0D, 255),
            LabelTextColor = new Color32(0xF7, 0x86, 0x8C, 255),
            StageFrameDecoColor = new Color32(0x5A, 0x24, 0x21, 255),
            StageFrameBorderColor = new Color32(0xF7, 0x71, 0x7B, 255)
        };

        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
    }
#endif
}

[Serializable]
public struct StageModeColorTable
{
    public Color RoofBg;
    public Color RoofLine;
    public Color RoofLight;
    
    public Color LabelBgColor;
    public Color LabelTextColor;
    
    public Color StageFrameDecoColor;
    public Color StageFrameBorderColor;
    
    
}