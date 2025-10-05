using DG.Tweening;
using System.Collections;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public FXManager fXManager;
    public AudioManager audioManager;
    public CoinUI coinUI;
    public int coinCount;

    public Coin coinPrefab;

    private Coroutine _coinSpawnCoroutine;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            for (global::System.Int32 i = 0; i < 100; i++)
            {
                CoinCollected(Vector3.zero);
            }
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            for (global::System.Int32 i = 0; i < 100; i++)
            {
                SpendCoins(100);
            }
        }

    }
    public void StartCoinSpawnCoroutine()
    {
        _coinSpawnCoroutine = StartCoroutine(CoinSpawnCoroutine());
    }

    IEnumerator CoinSpawnCoroutine()
    {
        while (true)
        {
            var spawnTime = Random.Range(3f, 6f);
            var spawnPos = new Vector3(Random.Range(-2.3f, 2.3f), Random.Range(0,4.5f), 0);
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
    }

    public void CoinCollected(Vector3 pos)
    {
        coinCount++;
        coinUI.UpdateCoinCount(coinCount);
        audioManager.PlayCoinCollectAS();
        PlayerPrefs.SetInt("CoinCount", coinCount);
        fXManager.PlayCoinCollectPS(pos);
    }

    public void SpendCoins(int spendAmount)
    {
        coinCount -= spendAmount;
        coinUI.UpdateCoinCount(coinCount);
        PlayerPrefs.SetInt("CoinCount", coinCount);
    }
}
