using DG.Tweening;
using TMPro;
using UnityEngine;

public class LevelUI : MonoBehaviour
{
    public TextMeshProUGUI levelTMP;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    // Oyun ilk açýldýðýnda hafýzadaki güncel seviyeyi ekrana basar
    private void Start()
    {
        // GameDirector'daki anahtarýnýn aynýsýný ("LevelNo") kullandýk.
        // Eðer hafýzada kayýt yoksa, varsayýlan olarak 1. seviyeyi getirir.
        int savedLevel = PlayerPrefs.GetInt("LevelNo", 1);

        levelTMP.text = "LEVEL " + savedLevel;
    }

    public void Show(int levelNo)
    {
        gameObject.SetActive(true);
        _canvasGroup.DOFade(1, .1f);
        levelTMP.text = "LEVEL " + levelNo;
    }

    public void Hide()
    {
        _canvasGroup.DOFade(0, .1f).OnComplete(() => gameObject.SetActive(false));
    }
}