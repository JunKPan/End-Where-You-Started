using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door2 : MonoBehaviour
{
    public GameObject CorrespondingDoor1;
    Animator Animator;
    BoxCollider2D BoxCollider2D;
    CapsuleCollider2D CapsuleCollider2D;
    void Start()
    {
        Animator = GetComponent<Animator>();
        BoxCollider2D = GetComponent<BoxCollider2D>();
        CapsuleCollider2D = GetComponent<CapsuleCollider2D>();
        Animator.SetBool("isOpen", true);
        BoxCollider2D.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (once)//如果玩家进入大门，就开始检测什么时候会打开
            Detect();
    }

    void Detect()
    {
        if(CorrespondingDoor1 != null && CorrespondingDoor1.GetComponent<BoxCollider2D>().isActiveAndEnabled == false)//如果对应的大门是打开的，自己也打开
        {
            Animator.SetBool("isOpen", true);
            BoxCollider2D.enabled = false;
        }
    }

    //用于检测玩家是否进入门内
    bool once = false;//自动关门只会被触发一次
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {            
            if(!once)
            {
                Debug.Log("玩家进入");
                Animator.SetBool("isOpen", false);//关闭大门
                BoxCollider2D.enabled = true;
                once = true;
            }
        }
    }
}
