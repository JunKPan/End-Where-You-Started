using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SortButton : MonoBehaviour
{
    Button button;
    public float Damage = -25;
    public int season = 0;
    public bool IamSeason = false;
    public SortingManager sortingManager;
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if(!Pointer.HadJump)//只有不在循环的时候，按钮才有效
            {
                float currenPosX = transform.position.x;
                sortingManager.Sort(currenPosX);

                PlayerController player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();//按下按钮时，玩家不翻滚
                player.isOnButton = true;
                
            }           
        });
    }

}
