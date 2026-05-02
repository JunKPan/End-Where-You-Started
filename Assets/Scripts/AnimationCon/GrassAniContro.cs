using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrassAniContro : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator =GetComponent<Animator>();
    }

    public float timer = 3;
    void Update()
    {
        if(timer < 0)
        {
            float num = Random.Range(1, 10);
            if (2<= num && num <= 6)
            {
                animator.SetBool("isPlay", true);
            }
            else
            {
                animator.SetBool("isPlay", false);
            }
            timer = 3;
        }
        else
        {
           timer -= Time.deltaTime;
        }
        
    }
}
