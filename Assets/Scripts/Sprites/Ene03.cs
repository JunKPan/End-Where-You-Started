using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ene03 : MonoBehaviour
{
    Enemy Enemy;
    LayerMask layerMask;
    Rigidbody2D rb;
    Animator animator;
    GameObject Player;
    PlayerState playerState;
    public GameObject circle;

    public float radius = 5;//检测玩家和攻击玩家的范围
    public float Damage = -30;
    public float speed = 100;
    void Start()
    {
        Enemy = GetComponent<Enemy>();
        layerMask = LayerMask.GetMask("Player");
        animator = GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        playerState = FindObjectOfType<PlayerState>();
        rb = GetComponent<Rigidbody2D>();
        circle.SetActive(false);
    }

   
    void Update()
    {
        Attack();
        Move();
    }

    public float timer = 1;
    public float CurrentTimer = 1;
    public float PushForce = 20;//推开玩家的力道
    public float PoisingTime = 4;//怪物的蓄力攻击时间（等于循环两次的时间）
    public float CurrentPoisingTime = 4;
    public float FreezingTime = 1;//让玩家无法移动的时间
    public float CurrentFreezingTime = 1;
    void Attack()
    {
        if (Physics2D.OverlapCircle(transform.position, radius, layerMask) != null)
        {
            GameObject go = Physics2D.OverlapCircle(transform.position, radius, layerMask).gameObject;
            if (go == GameObject.FindGameObjectWithTag("Player"))
            {
                Enemy.isAlarmed = true;
            }
        }
        if (Enemy.HP + 10 < Enemy.HPMax)//当怪物受到伤害时，也攻击玩家
            Enemy.isAlarmed = true;


        if (Enemy.isAlarmed)//CurrentTimer是待机时长，CurrentPoisingTimer是蓄力攻击的时长
        {
            if (CurrentTimer > 0)
            {
                CurrentTimer -= Time.deltaTime; //Debug.Log("Enemy01的时间:" + CurrentTimer);
            }
            else
            {
                if(CurrentPoisingTime > 0)
                {
                    circle.SetActive(true);
                    CurrentPoisingTime -= Time.deltaTime;
                    animator.SetBool("isActive",true);//蓄力时，有动画
                }
                else
                {
                    if(Physics2D.OverlapCircle(transform.position,radius, layerMask) != null)
                    {

                        playerState.FreezFrom03 = true;//先停止PlayerController对玩家运动的更新

                        Rigidbody2D playerRB = Player.GetComponent<Rigidbody2D>();
                        playerRB.AddForce(Enemy.GetEPVector2(gameObject) * PushForce);//推开玩家

                        playerState.changeHP(Damage);//伤害玩家
                       
                    }
                    circle.SetActive(false);
                    animator.SetBool("isActive", false);//结束攻击动画
                    CurrentPoisingTime = PoisingTime;//重置蓄力时间
                    CurrentTimer = timer;//进入待机状态
                }
                
            }
            if (playerState.FreezFrom03)
            {
                if (CurrentFreezingTime > 0)
                {
                    CurrentFreezingTime -= Time.deltaTime;
                }
                else
                {
                    playerState.FreezFrom03 = false;
                    CurrentFreezingTime = FreezingTime;
                }
            }

        }

        
    }

    float MoveTimer = 5;
    float MovingTimer = 3;
    int num;
    void Move()
    {
        if (MoveTimer > 0)
        { MoveTimer -= Time.deltaTime; num = Random.Range(1, 10); }
        else
        {

            if (1 <= num && num < 6)//朝玩家走去
            {
                rb.velocity = Enemy.GetEPVector2(gameObject) * Time.deltaTime * speed;
            }
            else if (6 <= num && num < 8)//朝玩家离去
            {
                rb.velocity = -Enemy.GetEPVector2(gameObject) * Time.deltaTime * speed;
            }
            //如果都不在上面的范围内，那就不动

            //移动一段时间后，再次开始待机状态
            if (MovingTimer > 0) MovingTimer -= Time.deltaTime;
            else
            {
                MovingTimer = 3;
                MoveTimer = 5;//再次开始待机状态
            }

        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
