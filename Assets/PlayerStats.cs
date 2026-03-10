using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int currentXp = 0;
    public int level = 1;
    public int XpToNextLevel = 100;

    private void OnEnable()
    {
        //olayý anla
        LifeEvents.OnTaskCompleted += AddXP;

    }
    private void OnDisable()
    {
        //bellek sýzýntýsýný önlemek için anlamayý býrak
        LifeEvents.OnTaskCompleted -= AddXP;
    }

    void AddXP(int amount)
    {
        currentXp += amount;
        Debug.Log($"XP kazandýn! Mevcut XP: {currentXp}");

        if(currentXp >= XpToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        currentXp -= XpToNextLevel;
        XpToNextLevel = Mathf.RoundToInt(XpToNextLevel * 1.2f); //bir sonraki seviye þu kadar zor olsun
        LifeEvents.OnLevelUp?.Invoke(); //seviye atlama olayýný yay
        Debug.Log("TEBRÝKLER SEVÝYE ATLADIN: " + level);
    }
}
