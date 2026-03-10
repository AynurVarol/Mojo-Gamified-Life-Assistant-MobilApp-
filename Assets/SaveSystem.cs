using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;


//BU SINIF SADECE VERÝLERÝ TUTACAK
[System.Serializable]
public class UserData
{
    public int Level;
    public int CurrentXp;
    public List<string> SavedTasks = new List<string>(); //görev isimerini liste olarak tutar

}

/// <summary>
/// bu sýnýf kaydetme/yükleme iþini yapar
/// </summary>
public static class SaveManager
{
    //dosyanýn kaydedileceði yer
    private static string path = Application.persistentDataPath + "/save.json";

    public static void Save(int level, int xp, List<string>tasks)
    {
        UserData data = new UserData { Level = level, CurrentXp = xp, SavedTasks = tasks };
        string json = JsonUtility.ToJson(data); //veriyi okunabilir bir metne çevir
        File.WriteAllText(path, json); //metni dosyaya yaz
        Debug.Log("Veriler kaydedildi: " + path);
    }

    public static UserData Load()
    {
        if(File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<UserData>(json); // metni tekrar verite çevir
        }
        return null; //dosya yoksa boþ döndür
    }

        
}


