using UnityEngine;
using TMPro;
using DG.Tweening; // DOTween kütüphanemizi ekledik

public class UIJuiceEffect : MonoBehaviour
{
    [Header("Nefes Alma Efekti (Scale)")]
    [SerializeField] private bool usePulse = true;
    [SerializeField] private float pulseScale = 1.1f; // Ne kadar büyüyecek (1.1 = %10 büyür)
    [SerializeField] private float pulseDuration = 1.5f; // Büyüme hýzý (Saniye)

    [Header("Hafif Sallanma Efekti (Rotation)")]
    [SerializeField] private bool useWobble = false;
    [SerializeField] private float wobbleZAngle = 5f; // Saða sola kaç derece dönecek
    [SerializeField] private float wobbleDuration = 2f; // Sallanma hýzý (Saniye)

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // Efektleri baþlat
        if (usePulse) StartPulse();
        if (useWobble) StartWobble();
    }

    private void StartPulse()
    {
        // Baþlangýç boyutunu al ve pulseScale deðerine kadar büyüt/küçült
        rectTransform.DOScale(pulseScale, pulseDuration)
            .SetEase(Ease.InOutQuad) // Yumuþak giriþ çýkýþ yapmasý için
            .SetLoops(-1, LoopType.Yoyo); // -1 sonsuz döngü, Yoyo ise büyüyüp geri küçülmesini saðlar
    }

    private void StartWobble()
    {
        // Önce hafif sola döndürerek baþla
        rectTransform.localRotation = Quaternion.Euler(0, 0, -wobbleZAngle / 2f);

        // Belirlenen açýya doðru salla
        rectTransform.DOLocalRotate(new Vector3(0, 0, wobbleZAngle), wobbleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        // Obje silinirse veya sahne deðiþirse DOTween animasyonlarýný durdur (Hafýza dostu)
        rectTransform.DOKill();
    }
}