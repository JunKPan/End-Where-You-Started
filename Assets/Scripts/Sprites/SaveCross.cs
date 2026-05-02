using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveCross : MonoBehaviour
{
    bool once = true;
    Animator anim;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            //玩家每次接近复活点都能回血
            PlayerState playerState1 = FindObjectOfType<PlayerState>();
            playerState1.HP = playerState1.HPMax;

            if (once)
            {
                //激活动画
                anim = GetComponent<Animator>();
                anim.SetBool("isActive", true);

                //设置重生点
                PlayerState playerState = FindObjectOfType<PlayerState>();
                playerState.RespawnPosition = transform.position;

                //自动存档
                WriteSave writeSave = GetComponent<WriteSave>();
                writeSave.SaveBySerialization();
                once = false;
            }
        }
    }
}
