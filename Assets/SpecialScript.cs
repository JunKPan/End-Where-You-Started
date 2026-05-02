using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialScript : MonoBehaviour
{
    public GameObject StartCanvas;
    public GameObject SeasonPart;
    public GameObject ClockCanvas;
    public GameObject NedCanvas;
    public GameObject Notes;
    void Start()
    {
        ReadSave readsve = GetComponent<ReadSave>();
        readsve.LoadBySerialization();
    }

    // Update is called once per frame
    void Update()
    {/*
        if(StartCanvas == null || !StartCanvas.activeSelf)
        {
            Debug.Log("是否捡起四季"+Save.isPickSeason);Debug.Log("是否捡起时钟" + Save.isPickClock);Debug.Log("是否捡起end" + Save.isPickNed);
            if (Save.isPickSeason)
            {
                SeasonPart.SetActive(true);
                Notes.SetActive(true);
            }               

            if (Save.isPickClock)
                ClockCanvas.SetActive(true);

            if (Save.isPickNed)
                NedCanvas.SetActive(true);


            Destroy(gameObject);//自我终结
        }*/
    }
}
