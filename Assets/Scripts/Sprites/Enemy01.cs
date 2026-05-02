using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy01 : MonoBehaviour
{
    PlayerState playerState;
    Enemy Enemy;
    Rigidbody2D rb;
    LayerMask layerMask;
    Animator animator;
    //public int mySeason = 3;
    AudioSource AudioSource;

    public float HPMax = 2250;
    public float radius = 5;
    public float damage = -6.66f;
    private void Awake()
    {
        Enemy = GetComponent<Enemy>();
        
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        layerMask = LayerMask.GetMask("Player");
        Enemy.HPMax = HPMax;
        Enemy.HP = HPMax;
        //Enemy.mySeason = mySeason;
        playerState = FindObjectOfType<PlayerState>();
        animator = GetComponent<Animator>();
        AudioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
        
    }
    private void FixedUpdate()
    {
        AnimationControl();
    }

    public float timer = 1;
    public float CurrentTimer = 1;
    public float JumpForce = 20;
    void Attack()
    {
        if (Physics2D.OverlapCircle(transform.position, radius, layerMask) != null )
        {
            GameObject go = Physics2D.OverlapCircle(transform.position, radius, layerMask).gameObject;
            if (go == GameObject.FindGameObjectWithTag("Player"))
            {
                Enemy.isAlarmed = true;
            }
        }
        if (Enemy.HP + 10 < Enemy.HPMax)//当怪物受到伤害时，也攻击玩家
            Enemy.isAlarmed = true;


            if(Enemy.isAlarmed)
            {
                if (CurrentTimer > 0)
                {
                    CurrentTimer -= Time.deltaTime; //Debug.Log("Enemy01的时间:" + CurrentTimer);
                }
                else
                {
                    rb.AddForce(Enemy.GetEPVector2(gameObject) * JumpForce);
                    CurrentTimer = timer;
                }
                GuaGua();
            }         
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            playerState.changeHP(damage);
            //Debug.Log("玩家血量：" + PlayerState.HP);
        }
    }

    void AnimationControl()
    {
        animator.SetFloat("FacingX", rb.velocity.x);
        animator.SetFloat("FacingY",rb.velocity.y);        
    }

    public float GuaTimer = 5;
    void GuaGua()
    {
        if(GuaTimer > 0)
        {
            GuaTimer -= Time.deltaTime;
        }
        else
        {
            int num = Random.Range(1, 10);Debug.Log("呱呱叫" + num);
            if(num >= 1 && num <= 4)
                AudioSource.PlayOneShot(AudioSource.clip);

            GuaTimer = 5;
        }
    }
}
