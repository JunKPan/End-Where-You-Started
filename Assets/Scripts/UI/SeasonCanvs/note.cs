using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class note : MonoBehaviour
{
    public Image mask;
    public Image Note1;
    public Image Note2;
    public Pointer pointer;
    Color OriginalColor;
    RectTransform RectTransform;
    float OriginalX;
    void Start()
    {
        OriginalColor = Note1.color;
        //设置透明度
        Note1.color = Note1.color * new Color(1, 1, 1, 0);
        Note2.color = Note2.color * new Color(1, 1, 1, 0);

        RectTransform = mask.GetComponent<RectTransform>();
        OriginalX = RectTransform.rect.width;
    }

    void Update()
    {
        ShowNote();
        AdjustMask();
    }

    void ShowNote()
    {
        //Debug.Log("循环：" + Pointer.myLoopTimes);
        switch(Pointer.myLoopTimes)
        {
            case 2: Note2.color = OriginalColor; Note1.color = OriginalColor;break;
            case 1: Note1.color = OriginalColor; Note2.color = Note2.color * new Color(1, 1, 1, 0); break;
            case 0: Note1.color = Note1.color * new Color(1, 1, 1, 0); Note2.color = Note2.color * new Color(1, 1, 1, 0);break;
            default:break;
        }
    }

    void AdjustMask()
    {
        float value = (CallSeaCanvas.CallCD - CallSeaCanvas.currentCallCD) / CallSeaCanvas.CallCD;
        RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, value * OriginalX);
    }
}
