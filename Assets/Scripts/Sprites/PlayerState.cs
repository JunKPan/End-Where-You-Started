using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerState : MonoBehaviour
{
    GameObject Player;
    public static PlayerState Instance;
    public Collider2D[] EnemysCo;//获取范围内的敌人数组
    public Image HPMask;//从外部填入

    public bool PlotFreez = false;
    public float MaskOriX;
    public static float radius = 5;//攻击范围的半径
    public float HP = 400;
    public float HPMax = 400;    
    public static bool isInvincible = false;//是否处于无敌状态
    public static float InvinTimer = 0.3f;//    
    public bool isDodging = false;//玩家是否不可移动
    public bool FreezFrom03 = false;//Ene03用于使玩家失去速度控制权
    public Vector2 RespawnPosition;
    LayerMask EnemyLayer;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        EnemyLayer = LayerMask.GetMask("Enemy");
        RespawnPosition = transform.position;
        Player = GameObject.FindGameObjectWithTag("Player");

        MaskOriX = HPMask.transform.localScale.x;
    }


    void Update()
    {
        AdjustHPMask();

        EnemysCo = Physics2D.OverlapCircleAll(GameObject.FindGameObjectWithTag("Player").transform.position, radius,EnemyLayer);//获取以玩家为中心的圆内的敌人
    }

    
    //画出玩家的攻击范围
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GameObject.FindGameObjectWithTag("Player").transform.position, radius);
    }
    

    public void changeHP(float deltaHP)
    {
        if (!isInvincible)       
             HP += deltaHP;
        else if(deltaHP >= 0)//处于无敌状态，但是加血
            HP += deltaHP;
        if(HP <= 0)
        {           
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);//可能下面两条代码都不会执行了
            Player.transform.position = RespawnPosition;
            HP = HPMax;
        }
    }

    public void AdjustHPMask()//调整血条遮罩层
    {
        float value = HP / HPMax;
        HPMask.transform.localScale = new Vector3(value * MaskOriX, HPMask.transform.localScale.y, HPMask.transform.localScale.z);
    }
}
