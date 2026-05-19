using System;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public LevelManager levelManager;
    public IncrementalManager incrementalManager;
    public FXManager fXManager;
    public AudioManager audioManager;
    public CoinManager coinManager;
    public PowerUpManager powerUpManager;
    public Player player;

    public UIManager uIManager;

   /* private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            LoadNextLevel();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LoadPreviousLevel();
        }
    }*/

    private void Start()
    {
        LoadPersistanceData();
        uIManager.GameStarted();        
    }

    private void LoadPersistanceData()
    {
        var levelNo = Math.Max(PlayerPrefs.GetInt("LevelNo"), 1);
        levelManager.curLevelNo = levelNo;
        coinManager.coinCount = PlayerPrefs.GetInt("CoinCount");
        incrementalManager.LoadPersistanceData();
    }

    public void LoadNextLevel()
    {
        levelManager.curLevelNo += 1;
        RestartLevel();
    }

    private void LoadPreviousLevel()
    {
        levelManager.curLevelNo = Mathf.Max(levelManager.curLevelNo - 1, 1);
        RestartLevel();
    }

    public void RestartLevel()
    {
        coinManager.StopCoinSpawnCoroutine();
        levelManager.RestartLevelManager();
        player.RestartPlayer();
        uIManager.ShowInGameUI(levelManager.curLevelNo);
        coinManager.StartCoinSpawnCoroutine();
        audioManager.StartMusic(levelManager.curLevelNo);
        fXManager.ChangeBGImage(levelManager.curLevelNo);
    }

    public void Win()
    {
        PlayerPrefs.SetInt("LevelNo", levelManager.curLevelNo + 1);
        levelManager.SetBallsDirection(Vector3.zero);
        levelManager.HideBalls();
        uIManager.LevelCompleted();
        coinManager.StopCoinSpawnCoroutine();
        coinManager.DestroyActiveCoins();
        powerUpManager.DestroyActivePowerUps();
        //audioManager.StopMusic();
    }

    public void Lose()
    {
        audioManager.PlayFailAS();
        levelManager.SetBallsDirection(Vector3.zero);
        levelManager.HideBalls();
        uIManager.LevelFailed();
        coinManager.StopCoinSpawnCoroutine();
        coinManager.DestroyActiveCoins();
        powerUpManager.DestroyActivePowerUps();
        //audioManager.StopMusic();
    }
}
