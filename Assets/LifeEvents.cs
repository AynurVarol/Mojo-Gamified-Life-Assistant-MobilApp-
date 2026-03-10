using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public static class LifeEvents 
{
    //bir görev tamamlanýnca tetiklenecek olan olay 
    //int parametresi kazanýlan xp miktarýný taþýyor

    public static Action<int> OnTaskCompleted;

    //seviye atlanýnca tetiklenecek olay 
    public static Action OnLevelUp;
}
