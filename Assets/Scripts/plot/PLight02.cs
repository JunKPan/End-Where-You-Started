using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLight02 : MonoBehaviour
{
    public GameObject ClockCanvas;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            ClockCanvas.SetActive(true);
            Save.isPickClock = true;

            WriteSave writeSave = GetComponent<WriteSave>();
            writeSave.SaveBySerialization();

            Destroy(gameObject);
        }
    }
}
