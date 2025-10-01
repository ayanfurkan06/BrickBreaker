using System;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public LevelManager levelManager;
    public BrickManager brickManager;
    public Player player;

    public UIManager uIManager;

    private void Update()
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
    }

    private void Start()
    {
        uIManager.GameStarted();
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
        print("Restart Level");

        levelManager.RestartLevelManager();
        brickManager.RestartBrickManager();
        player.RestartPlayer();
    }

    public void Win()
    {
        levelManager.SetBallDirection(Vector3.zero);
        levelManager.HideBall();
        uIManager.LevelCompleted();
    }

    public void Lose()
    {
        levelManager.SetBallDirection(Vector3.zero);
        Invoke(nameof(RestartLevel), 1f);
    }
}
