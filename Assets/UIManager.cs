using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public Slider xpSlider;
    public TextMeshProUGUI levelText;
    public float animationSpeed = 0.5f;
    public Image avatarDisplay;
    public Sprite[] avatarStages; //karakterin farklý hallerini buraya listele


    private void Start()
    {
        //ilk açýldýðýnda mevcut deðerlere eþitlensin
        PlayerStats stats = GetComponent<PlayerStats>();
        if(stats  != null)
        {
            xpSlider.maxValue = stats.XpToNextLevel;
            xpSlider.value = stats.currentXp;
            levelText.text = "Seviye:" + stats.level;
        }
    }
    private void OnEnable()
    {
        //event sistemini dinle
        LifeEvents.OnTaskCompleted += UpdateXpVisual;
        LifeEvents.OnLevelUp += PlayLevelUpEffect;
    }

    private void OnDisable()
    {
        LifeEvents.OnTaskCompleted -= UpdateXpVisual;
        LifeEvents.OnLevelUp -= PlayLevelUpEffect;
    }

    void UpdateXpVisual(int addedXp)
    {
        //playerStatstan güncel verileri al
        PlayerStats stats = GetComponent<PlayerStats>();

        //sliderý güncelle
        xpSlider.maxValue = stats.XpToNextLevel;
        xpSlider.value = stats.currentXp;

        //Yumþak dolum efekti için corooutine
       StopAllCoroutines();
        StartCoroutine(AnimateBar(stats.currentXp));
        //levelText.text = "LEVEL " + stats.level;
        string rank = "Acemi";
        if (stats.level >= 10) rank = "Efsane";
        else if (stats.level >= 5) rank = "Savaþçý";
        levelText.text =rank + "(Seviye " + stats.level + ")";

        Debug.Log("Bar Deðeri: " + xpSlider.value + "/" + xpSlider.maxValue);
    }

    IEnumerator AnimateBar(int targetValue)
    {
        float current = xpSlider.value;
        float t = 0;

        while(t<1)
        {
            t += Time.deltaTime / animationSpeed;
            xpSlider.value = Mathf.Lerp(current, targetValue, t);
            yield return null;
        }
    }

    void PlayLevelUpEffect()
    {
        Debug.Log("Görsel seviye atlama efekti tetiklendi");
        //konfeti ve patlama eklenecek bub kýsma
        PlayerStats stats = GetComponent<PlayerStats>();
        UpdateAvatar(stats.level);

        //scale büyütüp küçültme
        StopCoroutine("LevelUpAnimation");
        StartCoroutine(LevelUpAnimation());
    }

    void UpdateAvatar(int level)
    {
        if (avatarStages.Length == 0) return;
        //örn level 1 4: 1.görsel, 5-10 arasý:2. görsel, 10-15 arasý 3. görsel vs 
        if (level < 5) avatarDisplay.sprite = avatarStages[0];
        else if (level < 10) avatarDisplay.sprite = avatarStages[1];
        else avatarDisplay.sprite = avatarStages[2];
    }

    IEnumerator LevelUpAnimation()
    {
        //karakter seviye atlayýnca hafifçe büyüyüp küçülsün
        avatarDisplay.transform.localScale = Vector3.one * 1.5f;
        float t = 0;
        while(t < 1)
        {
            t += Time.deltaTime * 2;
            avatarDisplay.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, t);
            yield return null;
        }
    }
}
