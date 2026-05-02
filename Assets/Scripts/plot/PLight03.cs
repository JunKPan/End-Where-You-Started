using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLight03 : MonoBehaviour
{

        public GameObject NedCanvas;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            NedCanvas.SetActive(true);
            Save.isPickNed = true;

            WriteSave writeSave = GetComponent<WriteSave>();
            writeSave.SaveBySerialization();

            Destroy(gameObject);
        }
    

}
