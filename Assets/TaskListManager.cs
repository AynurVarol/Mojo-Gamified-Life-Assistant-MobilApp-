using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TaskListManager : MonoBehaviour
{
    public GameObject taskPrefab;
    public Transform contentParent; //vertical layout group
    public TMP_InputField taskInputField; //yeni görev adý yazýlý olan yer

    private void Start() //uygulama açýldýðýnda eski verileri çek
    {
        UserData data = SaveManager.Load();
        if(data != null)
        {
            //1.istatistikleir güncelle
            PlayerStats stats = GetComponent<PlayerStats>();
            stats.level = data.Level;
            stats.currentXp = data.CurrentXp;

            //2.kayýtlý görevleri ekrana tekrar oluþtur
            foreach(string tName in data.SavedTasks)
            {
                CreateTaskItem(tName, 20); 
            }
            Debug.Log("Veriler geri yüklendi.");
        }
    }
    public void AddNewTaskFromInput()
    {
        if (string.IsNullOrEmpty(taskInputField.text)) return;
        CreateTaskItem(taskInputField.text, 20); //þimdilik sabit 20 xp
        taskInputField.text = ""; //kutuyu temizle
    }
   public void CreateTaskItem(string name, int xp)
    {
        GameObject newItem = Instantiate(taskPrefab, contentParent);
        newItem.GetComponent<TaskItemUI>().SetUp(name, xp);
    }

    public List<string> GetAllTaskNames()
    {
        List<string> names = new List<string>();
        foreach(Transform child in contentParent)
        {
            //her görev prefabýnýn içindeki texti al
            var taskUI = child.GetComponent<TaskItemUI>();
            if(taskUI != null)
            {
                names.Add(taskUI.taskNameText.text);

            }
        }
        return names;
    }
}
