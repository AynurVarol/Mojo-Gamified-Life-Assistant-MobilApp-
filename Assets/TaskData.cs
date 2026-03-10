using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class TaskData 
{
    public string TaskName;
    public int XpReward;
    public bool IsCompleted;

    public TaskData(string name, int xp)
    {
        TaskName = name;
        XpReward = xp;
        IsCompleted = false;
    }
   
}
