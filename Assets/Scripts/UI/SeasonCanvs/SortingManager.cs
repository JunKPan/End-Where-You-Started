using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SortingManager : MonoBehaviour
{
    public Button[] buttons;
    public static SortingManager instance;
    
    public int num = 4;
    public float PixelLen = 130;
    public float DeltaDis = 34;
    public float EndPosX = 0;//最右端按钮的位置
    public float StartPosX = 0;//最左端按钮的位置


    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        num = buttons.Length; Debug.Log(num);
        PixelLen = buttons[num - 1].transform.position.x - buttons[0].transform.position.x;
        DeltaDis = PixelLen / (num - 1);

        EndPosX = buttons[num - 1].transform.position.x;
        StartPosX = buttons[0].transform.position.x;
    }

    
    public void Sort(float currentPosX)
    {
        Debug.Log("按钮间的距离是："+DeltaDis);Debug.Log("按钮的总长度是：" + PixelLen);
        float MoveTimes = Mathf.Round((EndPosX - currentPosX) / DeltaDis) + 1;//每个按钮要向右移动多少次
        //Debug.Log("要右移" + MoveTimes + "次");
        for(int i = 0;i < MoveTimes;i++)
        {
            for (int j = 0; j < num; j++)//遍历每个按钮
            {
                //Debug.Log("按钮" + buttons[j] + "移动前的位置："+buttons[j].transform.position);
                buttons[j].transform.position += new Vector3(DeltaDis, 0, 0);//按钮向右移动
                if (buttons[j].transform.position.x > EndPosX+180)//"100"是误差值
                {//按钮来到最左边
                    buttons[j].transform.position = new Vector3(StartPosX, buttons[j].transform.position.y, buttons[j].transform.position.z);
                }
            }
        }
    }
}
