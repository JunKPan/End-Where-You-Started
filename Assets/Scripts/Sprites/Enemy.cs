using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public static Enemy instance;
    public GameObject HPMask;//从外部填入
    public GameObject TextCollider;//从外部填入//可能可以自动填入
    Text[] myText;
    bool isShowDamage = false;//是否显示怪物受到的伤害数值

    public bool once = false;//是否有被相同的季节攻击过（由Pointer.cs控制）
    public int mySeason;
    public bool isMySeason = false;//如果受到的攻击的季节和自己的季节相同，就为true
    public bool isAlarmed = false;//敌人是否受惊
    public float DamageBasePer = 1;//自己当下受到的伤害加成

    public float HP;
    public float HPMax;
    float MaskOriX;//遮罩层的原始长度
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        if(HPMask != null)
            MaskOriX = HPMask.transform.localScale.x;
        myText = GetComponentsInChildren<Text>();
        TextManager(mySeason);

        TextCollider = Resources.Load("Collider") as GameObject;

        myText[1].text = "";//啥都不显示
    }

    // Update is called once per frame
    void Update()
    {
        if (HPMask != null)
            AdjustHPMask();
        ShowDamage();
    }

    public void changeHP(float deltaHP)
    {
        HP += deltaHP * DamageBasePer * AllPoint.DamageInPer;//受到的基础伤害，乘以受到的伤害加成

        myText[1].text = (deltaHP * DamageBasePer * AllPoint.DamageInPer).ToString();
        /*
        GameObject textCollider = Instantiate(TextCollider, new Vector3(transform.position.x, transform.position.y+0.2f, transform.position.z), Quaternion.identity); ;
        textCollider.GetComponentInChildren<Text>().text = (deltaHP * DamageBasePer).ToString();
        textCollider.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 10);
        */
        
        isShowDamage = true;//触发ShowDamage函数的实际内容

        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void changeHP(float deltaHP,int i)//i=0表示伤害来自时钟
    {
        HP += deltaHP * DamageBasePer * AllPoint.DamageInPer;//受到的基础伤害，乘以受到的伤害加成

        GameObject textCollider = Instantiate(TextCollider, new Vector3(transform.position.x, transform.position.y + 0.2f, transform.position.z), Quaternion.identity); ;
        textCollider.GetComponentInChildren<Text>().text = (deltaHP * DamageBasePer * AllPoint.DamageInPer).ToString();
        textCollider.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 10);

        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }
    float timer = 0.3f;//展示数值的时间
    float mytimer = 1;
    void ShowDamage()//本质上是个关闭显示的计时器
    {
        if(isShowDamage)
        {
            mytimer -= Time.deltaTime;
            if (mytimer <= 0)
            {
                myText[1].text = "";

                mytimer = timer;
                isShowDamage=false;
            }    
        }
    }

    public void AdjustHPMask()//调整血条遮罩层
    {
        float value = HP / HPMax;        
        HPMask.transform.localScale = new Vector3(value * MaskOriX, HPMask.transform.localScale.y, HPMask.transform.localScale.z);
    }
    public Vector2 GetEPVector2(GameObject self)
    {
        Vector2 v = GameObject.FindGameObjectWithTag("Player").transform.position - self.transform.position;
        v.Normalize();
        return v;
    }
    public void TextManager(int mySeason)
    {
        switch(mySeason)
        {
            case 0:
                myText[0].color =new Color(0.87f,0.9f,0.5f);//黄绿色
                myText[0].text = "春";
                break;
            case 1:
                myText[0].color =Color.green;//绿色
                myText[0].text = "夏";
                break;
            case 2:
                myText[0].color =Color.yellow;//黄色
                myText[0].text = "秋";
                break;
            case 3:
                myText[0].color =Color.white;//白色
                myText[0].text = "冬";
                break;
        }
        
    }
}
