using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    public TextMeshProUGUI coinTMP;
    public Image coinImage;

    private CanvasGroup _canvasGroup;
    private float _coinTextYPos;
    
    // Objenin Inspector'da ayarladığın ilk boyutunu hafızada tutacağız
    private Vector3 _originalCoinScale; 

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _coinTextYPos = coinTMP.transform.localPosition.y;
        
        // Oyun başlarken senin belirlediğin boyutu kaydediyoruz
        _originalCoinScale = coinImage.transform.localScale;
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _canvasGroup.DOFade(1, .1f);        
    }

    public void UpdateCoinCount(int coinCount)
    {
        coinTMP.text = coinCount.ToString();

        // --- YAZI (TEXT) ANİMASYONU ---
        coinTMP.transform.DOKill(); // Yazının transform animasyonlarını durdur
        coinTMP.DOKill();           // Yazının renk/saydamlık animasyonlarını durdur
        
        // Pozisyon sıfırlama ve zıplama
        coinTMP.transform.localPosition = new Vector3(coinTMP.transform.localPosition.x, _coinTextYPos, 0);
        coinTMP.transform.DOLocalMoveY(coinTMP.transform.localPosition.y + 10, .1f).SetLoops(2, LoopType.Yoyo);
        
        // Yazı Göz Kırpma: Saydamlığı anlık yarıya düşür ve geri getir
        coinTMP.color = new Color(coinTMP.color.r, coinTMP.color.g, coinTMP.color.b, 1f); // Önce görünür yap
        coinTMP.DOFade(0.4f, 0.1f).SetLoops(2, LoopType.Yoyo);


        // --- İKON (IMAGE) ANİMASYONU ---
        coinImage.transform.DOKill();
        coinImage.DOKill();
        
        // İkonu senin belirlediğin orijinal boyuta döndür
        coinImage.transform.localScale = _originalCoinScale;
        
        // Sabit sayılar yerine, orijinal boyutun %30 fazlasına (1.3f) kadar büyüt
        coinImage.transform.DOScale(_originalCoinScale * 1.3f, .1f).SetLoops(2, LoopType.Yoyo);

        // İkon Göz Kırpma: Saydamlığı anlık düşürüp geri getir
        coinImage.color = new Color(coinImage.color.r, coinImage.color.g, coinImage.color.b, 1f); // Önce görünür yap
        coinImage.DOFade(0.4f, 0.1f).SetLoops(2, LoopType.Yoyo);
    }

    public void Hide()
    {
        _canvasGroup.DOFade(0, .1f).OnComplete(() => gameObject.SetActive(false));
    }
}