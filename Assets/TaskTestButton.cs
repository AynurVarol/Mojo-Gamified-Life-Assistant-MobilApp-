using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskTestButton : MonoBehaviour
{
    //butona her basýldýðýnda verilecek xp miktarý
    public int testXpAmount = 20;

    public void CompleteTaskTest()
    {
        LifeEvents.OnTaskCompleted?.Invoke(testXpAmount);
    }
}
