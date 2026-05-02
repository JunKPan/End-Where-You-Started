using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlotEndSign : MonoBehaviour
{
    public Image image;
    public Text text;
    PlayerState playerState;
    public GameObject EndCAnvas;

    public float timer = 10;
    bool CountDown = false;
    void Start()
    {
        image.color = new Color(0, 0, 0, 0);//开始不显示
        text.color = new Color(0, 0, 0, 0);

        playerState = FindObjectOfType<PlayerState>();

        EndCAnvas.SetActive(false);
    }

    float Alpha = 0;
    float Alpha2 = 1;
    float timer2 = 3;
    void Update()
    {
        if(CountDown)
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                Alpha += Time.deltaTime * 0.3f;
                image.color = new Color(0, 0, 0, Alpha);//图像渐黑
                text.color = new Color(225, 225, 225, Alpha);
                if(Alpha >= 1)
                {
                    timer2 -= Time.deltaTime;
                    if(timer2 <= 0)
                    {
                        Alpha2 -= Time.deltaTime * 0.3f;
                        text.color = new Color(225, 225, 225, Alpha2);
                    }
                    if(Alpha2 <= -0.3f)
                    {
                        SceneManager.LoadScene(0);//结束游戏啦
                    }
                }
            }
        }
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            EndCAnvas.SetActive(true);

            CountDown = true;

            playerState.FreezFrom03 = true;
            playerState.isDodging = true;
            GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);

            GameObject.Find("Notes").SetActive(false);//关闭notes
            GameObject.Find("HP").SetActive(false);//关闭notes
        }
    }
}
