using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGM : MonoBehaviour
{

    void Awake()
    {
        if(SceneManager.GetActiveScene().buildIndex == 0)
            Destroy(gameObject);//如果在主界面，就销毁自己

        //Instantiate(gameObject);
        GameObject[] objs = GameObject.FindGameObjectsWithTag("BGM"); Debug.Log("BGM有" + objs.Length);



        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }
}
