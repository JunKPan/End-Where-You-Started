using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    public DialogManager DialogManager;
    public int myTextIndex = 0;
    public float myShowTime = 10;
    void Start()
    {
        DialogManager = FindObjectOfType<DialogManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            DialogManager.Show(myTextIndex,myShowTime);
        }
    }
}
