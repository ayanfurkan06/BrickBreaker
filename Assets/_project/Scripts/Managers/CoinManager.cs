using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public FXManager fXManager;
    public AudioManager audioManager;
    public CoinUI coinUI;
    public int coinCount;

    public Coin coinPrefab;

    private Coroutine _coinSpawnCoroutine;

    private List<Coin> activeCoins = new List<Coin>();

    [Header("Spawn Ayarları")]
    [Tooltip("Coin'lerin ekran kenarlarından ve üstünden ne kadar içeride doğacağını belirler.")]
    public float coinPaddingX = 0.5f; 
    public float coinPaddingY = 1.0f; // Üst kısımdan pay (Skor tablosunun altına denk gelmesi için)

    public void StartCoinSpawnCoroutine()
    {
        _coinSpawnCoroutine = StartCoroutine(CoinSpawnCoroutine());
    }

    IEnumerator CoinSpawnCoroutine()
    {
        while (true)
        {
            var spawnTime = Random.Range(3f, 6f);

            // 1. Kameranın dinamik boyutlarını hesapla
            float camHeight = Camera.main.orthographicSize;
            float camWidth = camHeight * Camera.main.aspect;

            // 2. Taşmayı önlemek için kenarlardan "padding" (pay) kadar içeriyi al
            float minX = -camWidth + coinPaddingX;
            float maxX = camWidth - coinPaddingX;
            float maxY = camHeight - coinPaddingY;

            // 3. Dinamik koordinatlarda doğur
            var spawnPos = new Vector3(Random.Range(minX, maxX), Random.Range(0, maxY), 0);
            
            yield return new WaitForSeconds(spawnTime);
            CreateCoinAtPosition(spawnPos);
        }
    }

    public void StopCoinSpawnCoroutine()
    {
        if (_coinSpawnCoroutine != null)
        {
            StopCoroutine(_coinSpawnCoroutine);
        }
    }

    public void CreateCoinAtPosition(Vector3 pos)
    {
        var newCoin = Instantiate(coinPrefab);
        newCoin.transform.position = pos;
        newCoin.transform.localScale = Vector3.zero;
        newCoin.transform.DOScale(1, .2f).SetEase(Ease.OutBack);
        activeCoins.Add(newCoin);
    }

    public void CoinCollected(Coin coin)
    {
        coinCount++;
        coinUI.UpdateCoinCount(coinCount);
        audioManager.PlayCoinCollectAS();
        PlayerPrefs.SetInt("CoinCount", coinCount);
        fXManager.PlayCoinCollectPS(coin.transform.position);
        activeCoins.Remove(coin);
    }

    public void SpendCoins(int spendAmount)
    {
        coinCount -= spendAmount;
        coinUI.UpdateCoinCount(coinCount);
        PlayerPrefs.SetInt("CoinCount", coinCount);
    }

    public void DestroyActiveCoins()
    {
        foreach (var c in activeCoins)
        {
            Destroy(c.gameObject);
        }
        activeCoins.Clear();
    }

    public void CoinDestroyed(Coin coin)
    {
        activeCoins.Remove(coin);
    }

    public void ResetCoinCount()
    {
        coinCount = 0;
    }
}