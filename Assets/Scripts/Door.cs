using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public GameObject[] Targets;
    Animator animator;
    BoxCollider2D boxCollider;
    void Start()
    {
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Detect();
    }

    int counter = 0;
    void Detect()
    {
        for (int i = 0; i < Targets.Length; i++)
        {
            if (Targets[i] != null)//如果存在目标，counter+1
                counter++;
        }
        if (counter == 0)//如果不存在目标，counter=0
        {
            animator.SetBool("isOpen", true);
            boxCollider.enabled = false;
        }
        counter = 0;//把counter归0后，再从头执行一遍整个函数
    }

   
}
