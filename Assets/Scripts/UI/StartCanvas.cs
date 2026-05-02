using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartCanvas : MonoBehaviour
{
    public Image image;
    public Text[] texts;
    public GameObject HPCanvas;//从外部填入[划掉]
    public GameObject HP;
    public GameObject Notification;
    /*
    public float timer1 = 1;//文字淡入时间
    public float timerText = 7;//文字显示时间
    public float timerImage = 5;//图像显示时间            /*在第四秒的时候Image淡出*//*
    public float timer2 = 1;//图像淡出时间
    public float timer3 = 1;//文字淡出时间
    */
    public float AllTimer = 0;//总显示时长
    void Start()
    {
        HPCanvas = GameObject.FindGameObjectWithTag("Notes");
        HP = GameObject.FindGameObjectWithTag("HP");
        //Notification = GameObject.FindGameObjectWithTag("Notification");
        //Notification.SetActive(false);
        if(HPCanvas != null)
            HPCanvas.SetActive(false);
        HP.SetActive(false);
        

        //image = GetComponentInChildren<Image>();
        //texts = GetComponentsInChildren<Text>();

        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].color = new Color(0,0,0,0);         /*text[0]是影子，text[1]是本体*/
        }
    }

    float alpha1 = 0;
    float alpha2 = 1;
    float alpha3 = 1;
    void Update()
    {
        AllTimer += Time.deltaTime;

        alpha1 += Time.deltaTime;
        texts[0].color = new Color(0, 0, 0, alpha1);
        texts[1].color = new Color(225,225,225,alpha1);

        if(AllTimer >= 4)
        {
            alpha2 -= Time.deltaTime;
            image.color = Color.black * alpha2;
        }

        if(AllTimer >= 6)
        {
            alpha3 -= Time.deltaTime;
            texts[0].color = new Color(0, 0, 0, alpha3);
            texts[1].color = new Color(225, 225, 225, alpha3);
        }

        if (AllTimer >= 7)
        {
            //if(SceneManager.GetActiveScene().name != "Scene1")//Scene1里，玩家开局没有这个
            if(HPCanvas != null)
                HPCanvas.SetActive(true);
            HP.SetActive(true);
            //Notification.SetActive(true);
            Destroy(gameObject);
        }
            
    }
}
