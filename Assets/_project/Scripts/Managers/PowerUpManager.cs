using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public FXManager fxManager;
    public LevelManager levelManager;
    public PowerUp powerUpPrefab;

    private List<PowerUp> activePowerUps = new List<PowerUp>();

    public void SpawnPowerUp(Vector3 pos)
    {
        var newPowerUp = Instantiate(powerUpPrefab);
        newPowerUp.transform.position = pos;
        activePowerUps.Add(newPowerUp);
    }

    public void PowerUpCollected(PowerUp powerUp)
    {
        levelManager.PowerUpCollected(powerUp.transform.position);
        fxManager.PlayCoinCollectPS(powerUp.transform.position);
        activePowerUps.Remove(powerUp);
    }

    public void DestroyActivePowerUps()
    {
        foreach (var p in activePowerUps)
        {
            Destroy(p.gameObject);
        }
        activePowerUps.Clear();
    }

    public void PowerUpDestroyed(PowerUp powerUp)
    {
        activePowerUps.Remove(powerUp);
    }
}
