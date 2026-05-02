using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Save 
{
    public int SceneIndex;
    public float PlayerPositionX;
    public float PlayerPositionY;
    public static bool isPickSeason = false;
    public static bool isPickClock = false;
    public static bool isPickNed = false;
}
