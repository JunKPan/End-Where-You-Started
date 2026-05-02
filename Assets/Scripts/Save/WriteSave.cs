using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WriteSave : MonoBehaviour
{
    
    public Save CreatSave()
    {
        Save save = new Save();
        save.PlayerPositionX = GameObject.FindGameObjectWithTag("Player").transform.position.x;//记录玩家的当前位置
        save.PlayerPositionY = GameObject.FindGameObjectWithTag("Player").transform.position.y;//记录玩家的当前位置
        save.SceneIndex = SceneManager.GetActiveScene().buildIndex;//记录玩家当前的场景索引
        //Debug.Log("在CreatSave中检查Save.isPickSeason" + Save.isPickSeason);
        return save;
    }
    
    public void SaveBySerialization()
    {
        Save save = CreatSave();
        //Save save = new Save();
        FileStream fs = File.Create(Application.dataPath + "/saveData.yj");
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(fs,save);
        fs.Close();
    }
    public void Quit()
    {
        SaveBySerialization();
        Application.Quit();
    }
    public void NewGame()
    {
        Save save = new Save();
        save.PlayerPositionX = 0;
        save.PlayerPositionY = 0;
        save.SceneIndex = 1;
        Save.isPickClock = false;
        Save.isPickSeason = false;
        Save.isPickNed = false;

        FileStream fs = File.Create(Application.dataPath + "/saveData.yj");
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(fs, save);
        fs.Close();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
