using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotGravaty : MonoBehaviour
{
    public Camera MainCamera;
    public GameObject PlotGravity2;
    public GameObject Disappear;

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            MainCamera = Camera.main;
            MainCamera.transform.rotation = Quaternion.Euler(0, 0, 180);//翻转相机

            GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>().gravityScale = 1;//翻转重力
            PlayerState playerState = FindObjectOfType<PlayerState>();
            playerState.PlotFreez = true;//玩家不能控制自己


            Disappear.SetActive(false);

            PlotGravity2.SetActive(true);//激活另一个剧情物体；
        }
    }
}
