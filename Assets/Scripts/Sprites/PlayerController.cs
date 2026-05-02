using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.Playables;

public class PlayerController : MonoBehaviour
{
    public float speed = 70;
    float horizontal;
    float vertical;
    public float DodgeCD = 1;//闪避的CD
    public float CurrentDodCD = 0;
    public float DodgingExistTime = 0.7f;//闪避的时间
    public float CurrentDET = 0.1f;
    //public static bool isButtonPressed = false;//当按钮被按下的时候，玩家不翻滚
    public bool isReadSave = true;


    public Camera cameraA;
    Rigidbody2D rb;
    public GameObject seasonCanvas;
    Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        cameraA = Camera.main;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        
        if(isReadSave)
        {
            ReadSave readsve = GetComponent<ReadSave>();
            readsve.LoadBySerialization();
        }    
        

        animator = GetComponent<Animator>();

        cameraA = Camera.main;
    }

    
    void Update()
    {
        if(!PlayerState.Instance.isDodging)//闪避的时候不接受输入
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");

            AnimationControl01();
            
        }
        else //闪避的时候
        {
            
        }
       
        Dodge();
        Flip();
    }


    private void FixedUpdate()
    {                                          //玩家受到ENe03的攻击时，速度不更新
        if (!PlayerState.Instance.isDodging && !PlayerState.Instance.FreezFrom03 && !PlayerState.Instance.PlotFreez)//闪避的时候，速度不更新
            rb.velocity = new Vector2(horizontal * Time.deltaTime * speed, vertical * Time.deltaTime * speed);
    }

    public float DodgeForce = 10;//闪避的距离
    bool inDodgeCD = false;
    public  bool isOnButton = false;
    void Dodge()
    {
        //Debug.Log("CurrentDET:" + CurrentDET);
        //Debug.Log("DodgeCd:" + CurrentDodCD);

        if (Input.GetButtonUp("Fire1"))//按按钮的时候，不能翻滚，该如何实现？
        {  
            if(!isOnButton)
            {
                if (!inDodgeCD)//不在CD的时候，才能翻滚
                {
                    PlayerState.Instance.isDodging = true;
                    rb.velocity = Vector2.zero;//先让玩家停下来
                    rb.AddForce(GetPMVector2() * DodgeForce);
                    inDodgeCD = true;

                    animator.SetBool("isJump", true);//打开跳跃动画
                }
            }
            isOnButton = false;//玩家松开Fire1时，就重置isOnButton  
        }

        if (PlayerState.Instance.isDodging)
        {
            if (CurrentDET >= 0)
            {
                CurrentDET -= Time.deltaTime;
                PlayerState.isInvincible = true;//翻滚时玩家无敌
            }
            else
            {
                animator.SetBool("isJump", false);//关闭跳跃动画

                CurrentDET = DodgingExistTime;
                PlayerState.isInvincible = false;//翻滚结束，无敌消失
                PlayerState.Instance.isDodging = false;
            }
        }
        if(inDodgeCD)
        {
            if(CurrentDodCD > 0)
            {
                CurrentDodCD -= Time.deltaTime;
            }
            else
            {
                CurrentDodCD = DodgeCD;
                inDodgeCD = false;
            }
        }
    }
    //获取从玩家指向鼠标的向量
    public Vector2 GetPMVector2()
    {
        Vector2 v = Input.mousePosition - cameraA.WorldToScreenPoint(gameObject.transform.position);
        v.Normalize();
        return v;
    }

    void AnimationControl01()//控制走路的动画
    {
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            animator.SetBool("isWalk", true);
        else
            animator.SetBool("isWalk", false);
    }

    void Flip()//控制玩家的动画
    {
        if (rb.velocity.x > 0.1f)
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        if (rb.velocity.x < -0.1f)
            gameObject.transform.rotation = Quaternion.Euler(0, 180, 0);
    }
}
