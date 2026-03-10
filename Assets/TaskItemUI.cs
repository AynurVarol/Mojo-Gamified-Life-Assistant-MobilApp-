using System.Collections;

using UnityEngine;
using TMPro;

public class TaskItemUI : MonoBehaviour
{
    public TextMeshProUGUI taskNameText;
    private int xpAmount;
    public GameObject chcekmarkImage;

    public void SetUp(string name, int xp)
    {
        taskNameText.text = name;
        xpAmount = xp;
        if (chcekmarkImage != null) chcekmarkImage.SetActive(false);
    }

    public void OnCompleteButtonClicked()
    {



        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(CompleteRoutine());
        }
        
        
    }

    //sil butonuna baðlanacak fonksiyom
    public void OnDeleteButtonClicked()
    {
        Destroy(gameObject);
        //sildikten sonra listeyi kaydet
        FindObjectOfType<AppManager>()?.SaveAllData();
    }

    IEnumerator CompleteRoutine()
    {
        //1. xp ver
        LifeEvents.OnTaskCompleted?.Invoke(xpAmount);

        //2. görsel geri bildirim
        if (chcekmarkImage != null) chcekmarkImage.SetActive(true);
        taskNameText.fontStyle = FontStyles.Strikethrough; //yazýnýn üstünü çiz
        taskNameText.color = Color.gray;

        //3.yarým sanite bekle
        yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);

        //listenin son halini kaydetmek için bekle destroy tamamlansýn
        yield return new WaitForEndOfFrame();
        FindObjectOfType<AppManager>()?.SaveAllData();
    }
    IEnumerator SaveAfterDestroy()
    {
        yield return new WaitForEndOfFrame();
        FindObjectOfType<AppManager>()?.SaveAllData();
    }
        

}
