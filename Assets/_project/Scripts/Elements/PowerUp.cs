using UnityEngine;

public class PowerUp : MonoBehaviour
{
    private void Start()
    {
        // 1. ÖZEL GÜÇ DÜÞTÜÐÜNDE: Kapsül tuðladan çýkýp sahnede doðduðu an bu ses çalacak
        var audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null && audioManager.powerUpSpawnAS != null)
        {
            audioManager.powerUpSpawnAS.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pedalýnýn tag'i "Player" ise içeri girecek
        if (other.CompareTag("Player"))
        {
            // 2. ÖZEL GÜÇ TOPLANDIÐINDA: Kapsül pedala deðdiði an bu ses çalacak
            var audioManager = FindFirstObjectByType<AudioManager>();
            if (audioManager != null && audioManager.powerUpCollectAS != null)
            {
                audioManager.powerUpCollectAS.Play();
            }

            // Kapsül iþini bitirdiði için kendini yok edecek
            Destroy(gameObject);
        }
    }
}