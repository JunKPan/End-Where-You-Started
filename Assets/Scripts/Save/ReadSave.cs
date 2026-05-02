using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReadSave : MonoBehaviour
{
    public static Save save;
    public void LoadBySerialization()
    {
        if (File.Exists(Application.dataPath + "/saveData.yj"))
        {           
            FileStream fs = File.Open(Application.dataPath + "/saveData.yj", FileMode.Open);
            BinaryFormatter bf = new BinaryFormatter();
            Debug.Log("是否找到了存档文件"+File.Exists(Application.dataPath + "/saveData.yj"));
            save = bf.Deserialize(fs) as Save;


            //接下来把save中的数据写入到游戏中
            if(SceneManager.GetActiveScene().buildIndex == 0)//如果当前场景是主界面，就在按下按钮时来到save里的场景
                SceneManager.LoadScene(save.SceneIndex);
            else//如果当前场景不是主界面，就检测玩家是否持有季节等攻击
            {
                
                Debug.Log(GameObject.Find("SeasonPart"));Debug.Log(GameObject.Find("ClockCanvas"));
                if(Save.isPickSeason)
                    GameObject.Find("SeasonPart").SetActive(true);
           
                if (Save.isPickClock)
                    GameObject.Find("ClockCanvas").SetActive(true);
                                   
                if (Save.isPickNed)
                    GameObject.Find("NedCanvas").SetActive(true);
                
                

            }
            if(SceneManager.GetActiveScene().buildIndex == save.SceneIndex)//如果当前的场景和save里的场景相同的话，就让玩家到这个位置
                GameObject.FindGameObjectWithTag("Player").transform.position = new Vector2(save.PlayerPositionX, save.PlayerPositionY);

            fs.Close();
        }
        else
            Debug.Log("File Not Found");
           
        
        
    }
}
