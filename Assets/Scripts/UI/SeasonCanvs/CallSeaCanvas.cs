using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CallSeaCanvas : MonoBehaviour
{
    public static CallSeaCanvas Instance;
    RectTransform rectTransform;
    public GameObject circle;//玩家攻击范围的圆圈

    public bool CanCallSea = true;//玩家是否可以召唤SeaCanvas
    public static float CallCD = 9;
    public static float currentCallCD = 0.1f;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        

        rectTransform = GetComponentInChildren<RectTransform>();
        //Debug.Log(rectTransform.gameObject.name);
        rectTransform.gameObject.SetActive(false);
    }

    
    void Update()
    {
        //Debug.Log("HadJUmp状态：" + Pointer.HadJump);
        

        if(Input.GetButtonDown("Fire2"))
        {
            
            if(rectTransform.gameObject.activeSelf && !Pointer.HadJump)//不在循环的时候才可以关闭
            {
                rectTransform.gameObject.SetActive(false);
                circle.SetActive(false);
            }
            else//如果SeaCanvas未处于激活状态，那么按下右键时，就尝试激活
            {
                if(CanCallSea)//如果未处于CD中，就激活
                {
                    rectTransform.gameObject.SetActive(true);
                    circle.SetActive(true);
                }
                else//如果处于CD中，就不激活
                {
                    Debug.Log("编曲还在CD中");
                }
            }
        }

        if (Pointer.HadJump)//当按下空格，或正在循环时，HadJUmp为真
        {
            Debug.Log("CallSeaCAnvas中：HadJump:" + Pointer.HadJump);
            CanCallSea = false;//当被激活，且按下空格键进入循环时，就进入CD倒计时（下方）
        }

        if (!CanCallSea)//"!CanCallSea"表示正在CD中
        {
            Debug.Log("CallSeaCanvas中：CanCallSea"+CanCallSea);
            //Debug.Log("sea冷却:" + currentCallCD);
            if (currentCallCD > 0)
            {                
                currentCallCD -= Time.deltaTime;
            }
            else
            {
                CanCallSea = true;
                Pointer.myLoopTimes = AllPoint.LoopTimes;//当Sea的CD结束后，重置POinter的循环次数
                currentCallCD = CallCD;
                
            }
        }
    }
}
