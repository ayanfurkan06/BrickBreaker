using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PowerUpManager powerUpManager;
    public CoinManager coinManager;

    [Header("Sınır Ayarları")]
    [Tooltip("Karakterin ekran kenarından taşmaması için gereken pay.")]
    public float playerPadding = 0.8f; 

    // minX ve maxX değişkenlerini sildik, anlık hesaplayacağız.

    public void RestartPlayer()
    {
        transform.position = new Vector3(0, transform.position.y, 0);
    }

    public void MovePlayer(float xPos)
    {
        // 1. Ekranın genişliğini her hareket adımında anlık olarak hesaplıyoruz
        // Bu sayede Simulator'de cihaz değiştirsen bile anında yeni ekrana uyum sağlar
        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;

        // 2. Anlık sınırları belirliyoruz
        float currentMinX = -camWidth + playerPadding;
        float currentMaxX = camWidth - playerPadding;

        // 3. Karakteri bu güncel sınırların dışına çıkamayacak şekilde kilitliyoruz
        xPos = Mathf.Clamp(xPos, currentMinX, currentMaxX);
        
        transform.position = new Vector3(xPos, transform.position.y, 0);
    }

    public void CoinCollected(Coin coin)
    {
        coinManager.CoinCollected(coin);
    }

    public void PowerUpCollected(PowerUp powerUp)
    {
        powerUpManager.PowerUpCollected(powerUp);
    }
}