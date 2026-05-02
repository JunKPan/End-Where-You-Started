using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Pointer : MonoBehaviour
{
    public Button startButton;
    public Button endButton;
    public CallSeaCanvas CallSeaCanvas;
    public GameObject circle;//玩家攻击范围的圆圈
    public RectTransform rectTransformStartButton;
    public RectTransform rectTransformEndButton;
    RectTransform myRectTransform;

    float x = 0;//指针的位置    
    public float BaseDamage = -25;
    float Damage = -25;//当前对敌人造成的伤害 
    float StartPointerX = 0;//指针开始的位置
    float EndPointerX = 0;//指针结束的位置
    public float speed = 10;//指针的速度
    public static int myLoopTimes;//本地的指针已经循环过的次数

    public static bool HadJump = false;//检测是否按下过空格键
    public float DistanceFromStartPositionToFirstButton = 400;//我不知道怎么命名(╯‵□′)╯︵┻━┻
    void Start()
    {
        myRectTransform = GetComponent<RectTransform>();
        rectTransformStartButton = startButton.GetComponent<RectTransform>();
        rectTransformEndButton = endButton.GetComponent<RectTransform>();
        Debug.Log("起始按钮" + rectTransformStartButton.position.x); Debug.Log("终止按钮" + rectTransformEndButton.position.x);

        /*
        StartPointerX = rectTransformStartButton.rect.x - DistanceFromStartPositionToFirstButton;
        EndPointerX = rectTransformEndButton.rect.x + DistanceFromStartPositionToFirstButton;
        x = StartPointerX;
        */

        StartPointerX = startButton.transform.position.x - DistanceFromStartPositionToFirstButton;
        EndPointerX = endButton.transform.position.x + DistanceFromStartPositionToFirstButton;
        x = StartPointerX;

        myLoopTimes = AllPoint.LoopTimes;

        Damage = BaseDamage;

        HadJump = false;
    }

    float ReportTime = 0;
    void Update()
    {
        //Debug.Log("伤害加成是" + AllPoint.DamageInPer);
        //StartPointerX = startButton.transform.position.x - 250;
        //EndPointerX = endButton.transform.position.x + 250;

        //移动指针,演奏乐曲       
        if (Input.GetKeyDown(KeyCode.Space) && seasonCAnvas.activeSelf)//当seasonCanvas被激活时，才可以按下空格键
            HadJump = true;
        if(HadJump)
        {
            ReportTime += Time.deltaTime;
            if(myLoopTimes > 0)
            {
                x += Time.deltaTime * speed;
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
                
                if (transform.position.x >= EndPointerX)//每循环一次，就：
                {
                    //HadJump = false;
                    x = StartPointerX;
                    transform.position = new Vector3(StartPointerX, transform.position.y, transform.position.z);

                    //对每一个敌人都重置isMySeason，这样在第二次循环的时候，可以再次叠加相同季节的伤害加成
                    
                    Enemy[] enemies = GameObject.FindObjectsOfType<Enemy>();
                    for (int i = 0; i < enemies.Length; i++)
                    {
                        enemies[i].isMySeason = false;
                        enemies[i].once = false;//每循环一次，就记为没有一个敌人受到过相同季节的伤害，
                    }
                    
                    //AllPoint.DamageInPer = 1;//每一次循环，都还原攻击加成
                    

                    myLoopTimes--;//循环次数减一
                    Debug.Log("已循环" + myLoopTimes);
                }               
            }
            else
            {
                EndLoop();Debug.Log("EndLoop");
            }
        }
        //如果编曲的CD结束了，就重置循环时间
        //if (CallSeaCanvas.CanCallSea)
            //myLoopTimes = AllPoint.LoopTimes;
        //Debug.Log("CanCallSea:" + CallSeaCanvas.CanCallSea);
   
    }

    //造成伤害由按钮来实现
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (HadJump && myLoopTimes > 0)//当正在循环时才会触发
        {
            if (collision.gameObject == GameObject.Find("Spring"))
            {
                DamageEnemys(0);
            }
            if (collision.gameObject == GameObject.Find("Summer"))
            {
                DamageEnemys(1);
            }
            if (collision.gameObject == GameObject.Find("Autumn"))
            {
                DamageEnemys(2);
            }
            if (collision.gameObject == GameObject.Find("Winter"))
            {
                DamageEnemys(3);
            }
            if (collision.gameObject == GameObject.Find("E"))
            {
                DamageEneByEND(0);
            }
            if (collision.gameObject == GameObject.Find("N"))
            {
                DamageEneByEND(1);
            }
            if (collision.gameObject == GameObject.Find("D"))
            {
                DamageEneByEND(2);
            }
        }


    }

    //对范围内的敌人造成伤害的函数
    public float myDamageInPer = 3f;
    //bool once = false;//是否有一个敌人已经被相同季节攻击过了//由Enemy组件来控制
    float ReportDamage = 0;//用于汇总每一次整体循环产生的伤害。用于Debug.Log
    void DamageEnemys(int mySeason)//参数用来判断季节是否相符，是否增加伤害量
    {
        for (int i = 0; i < PlayerState.Instance.EnemysCo.Length; i++)
        {
            Enemy enemy = PlayerState.Instance.EnemysCo[i].gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (enemy.mySeason == mySeason || enemy.isMySeason)//当受到相同季节的攻击时，进入此处
                {
                    enemy.isMySeason = true;//收到了来自相同季节的攻击
                    if(!enemy.once)
                    {
                        //AllPoint.DamageInPer *= myDamageInPer;//影响所有攻击的加成
                        enemy.DamageBasePer *= myDamageInPer;
                        enemy.once = true;
                    }
                    //enemy.changeHP(Damage * AllPoint.DamageInPer); Debug.Log("有" + PlayerState.Instance.EnemysCo.Length + "个Enemy");
                    enemy.changeHP(Damage);//伤害加成由Enemy组件完成

                    //Debug.Log("对" + PlayerState.Instance.EnemysCo[i].gameObject.name + "造成" + Damage * AllPoint.DamageInPer + "伤害");ReportDamage += Damage * AllPoint.DamageInPer;
                }
                else
                {
                    enemy.changeHP(Damage);//获取敌人的enemy组件，依次造成伤害

                    //Debug.Log("对" + PlayerState.Instance.EnemysCo[i].gameObject.name + "造成" + Damage + "伤害");ReportDamage += Damage;
                }

            }
        }

    }
    void DamageEneByEND(int end)
    {
        if(end == 0)
        {
            PlayerState.radius = 6.5f;
            circle.transform.localScale = Vector3.one * 13;
            AllPoint.DamageInPer = 0.8f;
        }
        if(end == 1)
        {
            PlayerState.radius = 5;
            circle.transform.localScale = Vector3.one * 10;
            AllPoint.DamageInPer = 1.3f;
        }
        if(end == 2)
        {
            PlayerState.radius = 3;
            circle.transform.localScale = Vector3.one * 6;
            AllPoint.DamageInPer *= 2;
        }
    }

    //封装一下结束循环时要做的事
    public GameObject seasonCAnvas;
    void EndLoop()
    {
        myLoopTimes = 0;
        AllPoint.DamageInPer = 1;
        Damage = BaseDamage;//重置伤害
        HadJump = false;//结束循环        
        seasonCAnvas.SetActive(false);//结束循环自动关闭seasonCAnvas
        circle.SetActive(false);//自动关闭circle

        //对每一个敌人都除去伤害加成（设置isMySeason,DamageBasePer）
        Enemy[] enemies = GameObject.FindObjectsOfType<Enemy>();
        for(int i = 0; i < enemies.Length; i++)
        {
            enemies[i].isMySeason = false;
            enemies[i].DamageBasePer = 1;
            enemies[i].once = false;//记为每个敌人都没有被相同季节攻击过
        }

        //Debug.Log("这一循环内,四季共计造成了："+ReportDamage);
        Debug.Log("这一循环经过了" + ReportTime + "秒");
        ReportDamage = 0;
    }

}
