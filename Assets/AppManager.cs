using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppManager : MonoBehaviour
{
    public void SaveAllData()
    {
        PlayerStats stats = GetComponent<PlayerStats>();
        TaskListManager taskList = GetComponent<TaskListManager>();

        //verileri save mabager ile kaydet
        SaveManager.Save(stats.level, stats.currentXp, taskList.GetAllTaskNames());
    }
}
