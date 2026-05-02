using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotGravity2 : MonoBehaviour
{
    public Camera MainCamera;
    public Vector3 TargrtPosition;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            MainCamera = Camera.main;
            MainCamera.transform.rotation = Quaternion.Euler(0, 0, 0);//翻转相机

            GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>().gravityScale = 0;//恢复重力
            PlayerState playerState = FindObjectOfType<PlayerState>();
            playerState.PlotFreez = false;//玩家可以控制自己

            GameObject.FindGameObjectWithTag("Player").transform.position = TargrtPosition;//转移玩家的位置
            
        }
    }
}
