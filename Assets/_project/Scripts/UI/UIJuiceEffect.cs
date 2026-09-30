using UnityEngine;
using DG.Tweening; // DOTween kütüphanesi

public class UIScaleEffect : MonoBehaviour
{
    [Header("Hedef Obje (Opsiyonel)")]
    [Tooltip("Hangi objenin büyümesini istiyorsan buraya sürükle. Boş bırakırsan scriptin eklendiği objeyi büyütür.")]
    public RectTransform targetToAnimate;

    [Header("Büyüme Ayarları")]
    [Tooltip("Obje orijinal boyutunun kaç katına çıksın? (Örn: 1.1 = %10 daha büyür)")]
    [SerializeField] private float scaleAmount = 1.1f; 
    
    [Tooltip("Büyüme ve küçülme süresi (Saniye cinsinden). Değer küçüldükçe hızlanır.")]
    [SerializeField] private float animationSpeed = 1.0f;

    private Vector3 originalScale;
    private bool isInitialized = false;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;
        
        // Eğer Inspector'dan özel bir obje sürüklenmediyse, kendi objesini hedef olarak ayarla
        if (targetToAnimate == null)
        {
            targetToAnimate = GetComponent<RectTransform>();
        }

        // Hedef objenin orijinal boyutunu hafızaya al
        if (targetToAnimate != null)
        {
            originalScale = targetToAnimate.localScale;
        }
        
        isInitialized = true;
    }

    private void OnEnable()
    {
        Initialize(); 
        StartScaling();
    }

    private void StartScaling()
    {
        // Hedef obje yoksa hata vermemesi için iptal et
        if (targetToAnimate == null) return;

        // 1. Önce üzerinde çalışan eski bir animasyon varsa durdur
        targetToAnimate.DOKill();
        
        // 2. Boyutunu mutlaka baştaki orijinal haline getir
        targetToAnimate.localScale = originalScale;

        // 3. Hedef boyutu hesapla ve animasyonu başlat
        Vector3 targetScale = originalScale * scaleAmount;

        targetToAnimate.DOScale(targetScale, animationSpeed)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDisable()
    {
        if (targetToAnimate != null)
        {
            targetToAnimate.DOKill();
            targetToAnimate.localScale = originalScale;
        }
    }
}