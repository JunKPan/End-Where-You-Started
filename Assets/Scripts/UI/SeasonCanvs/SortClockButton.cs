using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SortClockButton : MonoBehaviour
{
    Button button;
    public int myOClock;
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (!Pointer.HadJump)//只有不在循环的时候，按钮才有效
            {
                PointTime.Instance.OnClickRotate(myOClock);

                PlayerController player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();//按下按钮时，玩家不翻滚
                player.isOnButton = true;

            }
        });

    }

}
