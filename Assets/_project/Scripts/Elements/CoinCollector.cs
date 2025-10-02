using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public Player player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            player.CoinCollected();
            Destroy(collision.gameObject);
        }
    }
}
