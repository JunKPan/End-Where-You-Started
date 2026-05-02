using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllPoint : MonoBehaviour
{
    public static AllPoint Instance;

    public static int LoopTimes = 2;//表示循环的次数
    public static float DamageInPer = 1;

    private void Awake()
    {
        Instance = this;
    }

}
