using System;
using UnityEngine;

public class IncrementalManager : MonoBehaviour
{
    public CoinManager coinManager;
    private int _damageUpgradeCount;



   /* private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            ResetDamageUpgrade();
            coinManager.ResetCoinCount();
        }
    }*/

    public void DamageUpgradeButtonPressed()
    {
        int cost = GetDamageUpgradeCost();

        // 1. Kontrol: Para yeterli mi?
        if (coinManager.coinCount >= cost)
        {
            // --- PARA YETERLÝ ---
            coinManager.SpendCoins(cost);
            UpgradeDamage();

            // Yeni Eklenen Kýsým: Baþarý sesini AudioManager üzerinden tetikliyoruz
            if (coinManager != null && coinManager.audioManager != null && coinManager.audioManager.successAS != null)
            {
                coinManager.audioManager.successAS.Play();
            }
        }
        else
        {
            // --- YETERSÝZ BAKÝYE ---
            if (coinManager != null && coinManager.audioManager != null && coinManager.audioManager.errorAS != null)
            {
                coinManager.audioManager.errorAS.Play();
            }

            Debug.Log("Bakiye yetersiz! Ses AudioManager üzerinden tetiklendi.");
        }
    }

    public int GetDamageUpgradeCost()
    {
        return 100 + _damageUpgradeCount * 100;
    }

    private void ResetDamageUpgrade()
    {
        PlayerPrefs.SetInt("DamageUpgrade", 0);
        _damageUpgradeCount = 0;
    }

    public void UpgradeDamage()
    {
        _damageUpgradeCount++;
        PlayerPrefs.SetInt("DamageUpgrade", _damageUpgradeCount);
    }

    public void LoadPersistanceData()
    {
        _damageUpgradeCount = PlayerPrefs.GetInt("DamageUpgrade");
    }

    public int GetDamageUpgradeCount()
    {
        return _damageUpgradeCount;
    }
}