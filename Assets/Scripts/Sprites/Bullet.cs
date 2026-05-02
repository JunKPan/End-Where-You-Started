using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Damage = -5;//一枚子弹能造成的伤害
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            PlayerState playerState = FindObjectOfType<PlayerState>();
            playerState.changeHP(Damage); Destroy(gameObject);//摧毁就完事了
        }
        if(collision.gameObject.GetComponent<Enemy>() != null && collision.gameObject.GetComponent<Ene02>() == null)
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();       /*搞下事情*/
            enemy.changeHP(Damage);
            Destroy(gameObject);//摧毁就完事了
        }

    }

    float timer = 3;
    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)                  /*防止上面那个函数没发生*/
            Destroy(gameObject);
    }
}
