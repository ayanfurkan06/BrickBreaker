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

    private void Awake()
    {
        ConfigureFrameRate();
    }

    private void ConfigureFrameRate()
    {
        // targetFrameRate'in çalışması için VSync kapalı olmalı
        QualitySettings.vSyncCount = 0;

        // Cihazın ekran yenileme hızını al (ör. 60, 90, 120, 144)
        double refreshRate = Screen.currentResolution.refreshRateRatio.value;
        int targetFps = refreshRate > 0 ? Mathf.RoundToInt((float)refreshRate) : 60;

        // Bazı cihazlarda 0 veya negatif dönebilirse güvenli bir üst sınır/fallback kullan
        targetFps = Mathf.Clamp(targetFps, 60, 120);

        Application.targetFrameRate = targetFps;
    }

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
