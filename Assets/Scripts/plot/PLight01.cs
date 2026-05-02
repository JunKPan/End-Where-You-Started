using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLight01 : MonoBehaviour
{
    public GameObject SeasonPart;
    public GameObject Pointer;
    public GameObject Note;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == GameObject.FindGameObjectWithTag("Player"))
        {
            SeasonPart.SetActive(true);
            Pointer.SetActive(true);
            Note.SetActive(true);
            Save.isPickSeason = true;Debug.Log("ÊÇ·ñÊ°ÆðËÄ¼¾"+Save.isPickSeason);

            WriteSave writeSave = GetComponent<WriteSave>();
            writeSave.SaveBySerialization();

            Destroy(gameObject);
        }
    }
}
