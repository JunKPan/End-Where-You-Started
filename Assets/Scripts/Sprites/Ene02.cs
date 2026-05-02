using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ene02 : MonoBehaviour
{
    LayerMask layerMask;
    Rigidbody2D rb;
    Enemy Enemy;
    public GameObject Bullet;
    Animator animator;
    AudioSource AudioSource;

    public float speed = 100;
    public float radius = 7;//检测玩家的范围
    public float timer = 5;//攻击时间间隔
    public float CurrentTimer = 5;
    public float LaunchForce = 100;//发射子弹的速度
    bool GonnaLaunch = false;//是否开始射击
    public float LaunchDeltaTime = 0.3f;//发射单个子弹的间隔时间
    float CurrentLaunchDeltaTime = 0.3f;
    public int LaunchTimes = 3;//发射子弹的次数
    int CurrentLaunchTimes = 3;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Enemy = GetComponent<Enemy>();
        layerMask = LayerMask.GetMask("Player");

        animator = GetComponent<Animator>();

        AudioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
        Move();
        
    }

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


        if (Enemy.isAlarmed)
        {//每隔一段时间就发射子弹
            if (CurrentTimer > 0)
            {
                CurrentTimer -= Time.deltaTime; //Debug.Log("Enemy02的时间:" + CurrentTimer);
            }
            else
            {
                GonnaLaunch = true;
                CurrentTimer = timer;
            }

            //发射子弹
            if(GonnaLaunch)
            {
                if (CurrentLaunchDeltaTime < 0 && CurrentLaunchTimes > 0)
                {
                    GameObject go = Instantiate(Bullet, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
                    go.GetComponent<Rigidbody2D>().AddForce(Enemy.GetEPVector2(gameObject) * LaunchForce);
                    CurrentLaunchDeltaTime = LaunchDeltaTime;
                    CurrentLaunchTimes--;//剩余发射次数-1

                    //设置发射时的动画
                    animator.SetFloat("FacingX",Enemy.GetEPVector2(gameObject).x);
                    animator.SetFloat("FacingY", Enemy.GetEPVector2(gameObject).y);
                }
                else if (CurrentLaunchTimes > 0)
                {
                    CurrentLaunchDeltaTime -= Time.deltaTime;
                }
                else
                {
                    //设置待机状态的动画
                    animator.SetFloat("FacingX", 0);
                    animator.SetFloat("FacingY", 0);

                    CurrentLaunchTimes = LaunchTimes;//重置可发射次数，供下次发射
                    GonnaLaunch = false;//结束这次发射
                }
            }
            GuaGua();
        }
    }

    float MoveTimer = 5;
    float MovingTimer = 3;
    int num;
    void Move()
    {
        if(MoveTimer>0)
        { MoveTimer -= Time.deltaTime; num = Random.Range(1, 10); }
        else
        {
            
            if (1 <= num && num < 3)//朝玩家走去
            {
                rb.velocity = Enemy.GetEPVector2(gameObject)*Time.deltaTime*speed;
            }
            else if (3<=num && num < 6)//朝玩家离去
            {
                rb.velocity = -Enemy.GetEPVector2(gameObject) * Time.deltaTime * speed;
            }
            //如果都不在上面的范围内，那就不动

            //移动一段时间后，再次开始待机状态
            if(MovingTimer > 0) MovingTimer -= Time.deltaTime;
            else
            {
                MovingTimer = 3;
                MoveTimer = 5;//再次开始待机状态
            }
            
        }
        
    }

    public float GuaTimer = 5;
    //public int MaxPossibility = 3;
    void GuaGua()
    {
        if (GuaTimer > 0)
        {
            GuaTimer -= Time.deltaTime;
        }
        else
        {
            int num = Random.Range(1, 10); Debug.Log("呱呱叫" + num);
            if (num >= 1 && num <= 4)
                AudioSource.PlayOneShot(AudioSource.clip);

            GuaTimer = 5;
        }
    }
}
