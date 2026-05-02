using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        Object BGM = Resources.Load("BGM");//º”‘ÿBGM
        //Instantiate(BGM);
        SceneManager.LoadScene("Scene1");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void LoadBGM()
    {
        GameObject BGM = Resources.Load("BGM") as GameObject;//º”‘ÿBGM
        DontDestroyOnLoad(BGM);
        //Instantiate(BGM);
    }
}
