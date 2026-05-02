using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    [TextArea(1,4)]
    public string[] myTexts;
    public GameObject Dialog;
    Text Text;
    public bool StartShow = false;
    float myShowTime = 5;
    float y = 0;//dialog的初始位置
    void Start()
    {
        Text = Dialog.GetComponentInChildren<Text>();
        y = Dialog.transform.position.y;
    }

    // Update is called once per frame
    public float ShowSpeed = 100;//对话框下滑的速度
    
    void Update()
    {
        /*
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("按下了Q");
            Show(0);
        }
        */
        if(StartShow)
        {   //让Dialog下滑

            if (y - Dialog.transform.position.y < 200)//不调整对话框大小的话，它的高是100
                Dialog.transform.position = new Vector2(Dialog.transform.position.x, Dialog.transform.position.y - Time.deltaTime*ShowSpeed);    
            
            if(myShowTime > 0)
            {
                myShowTime -= Time.deltaTime;
            }
            else
            {
                StartShow = false;
            }
        }
        else
        {
            if (y - Dialog.transform.position.y > 0)//不调整对话框大小的话，它的高是100
                Dialog.transform.position = new Vector2(Dialog.transform.position.x, Dialog.transform.position.y + Time.deltaTime * ShowSpeed);
        }
    }

    public void Show(int index,float ShowTime)
    {
        Text.text = myTexts[index];
        myShowTime = ShowTime;
        StartShow = true;
    }
    public void Show(int index)
    {
        Text.text = myTexts[index];
        myShowTime = 5;
        StartShow = true;
    }
}
