using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointTime : MonoBehaviour
{
    public static PointTime Instance;

    public float RotateSpeed = 360;//一秒转多少度
    public float Damage = -3;
    public float Damage2 = -20;
    float z;
    float OriginalZ;//这玩意儿是用来计算指针旋转了多少度的，即OriginalZ - z
    bool HadRotate = false;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        z = 0;
        OriginalZ = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Rotate();
    }

    //按钮被点击时，调用这个函数(查看引用)
    public void OnClickRotate(int myOClock)
    {
        transform.rotation = Quaternion.Euler(0,0,-myOClock * 30);
        z = transform.rotation.eulerAngles.z;//记录点击按钮后，指针的角度
        OriginalZ = z;
        Debug.Log("z是" + z);
    }

    void Rotate()
    {
        if(Input.GetButtonDown("Jump"))
            HadRotate = true;
        if(HadRotate)
        {
            z -= Time.deltaTime * RotateSpeed;//一秒转RotateSpeed度
            transform.rotation = Quaternion.AngleAxis(z, Vector3.forward);
            if(OriginalZ - z >= 720)//只转两圈
            {
                z = OriginalZ;
                HadRotate = false;
            }
        }
            
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(Pointer.HadJump)
        {
            SortClockButton scb = collision.GetComponentInParent<SortClockButton>();//获得其父对象中的SortClockButton组件
            DamageEnemys(scb.myOClock);//获取碰撞按钮的SortClockButton组件,再获取其myOClock 
        }             
    }


    void DamageEnemys(int myOCLock)//参数用来判断钟点是否相符，是否增加伤害量
    {
        for (int i = 0; i < PlayerState.Instance.EnemysCo.Length; i++)
        {
            Enemy enemy = PlayerState.Instance.EnemysCo[i].gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                Debug.Log("myOClock" + myOCLock);
                if(myOCLock == 1 || myOCLock == 2 || myOCLock == 3)
                {
                    enemy.changeHP(Damage2,0);//获取敌人的enemy组件，依次造成伤害    
                    Debug.Log("时间指针对" + PlayerState.Instance.EnemysCo[i].gameObject.name + "造成" + Damage2 + "伤害");
                }
                else
                {
                    enemy.changeHP(Damage,0);//获取敌人的enemy组件，依次造成伤害    
                    Debug.Log("时间指针对" + PlayerState.Instance.EnemysCo[i].gameObject.name + "造成" + Damage + "伤害");
                }
            }
        }

    }
}
