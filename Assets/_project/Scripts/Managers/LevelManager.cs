using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameDirector gameDirector;

    public List<Level> levels;
    public Ball ballPrefab;

    public int curLevelNo;

    private Level _curLevel;

    private List<Ball> _activeBalls = new List<Ball>();

    public void RestartLevelManager()
    {
        DeletePreviousLevel();
        CreateNewLevel();
        DeletePreviousBalls();
        CreateNewBall(new Vector3(0,-3,0));
    }

    private void CreateNewBall(Vector3 pos)
    {
        var newBall = Instantiate(ballPrefab);
        newBall.transform.position = pos;
        newBall.StartBall(this, new Vector3(Random.Range(-1f, 1f), 1, 0));
        _activeBalls.Add(newBall);
    }

    private void DeletePreviousBalls()
    {
        foreach (var b in _activeBalls)
        {
            Destroy(b.gameObject);
        }
        _activeBalls.Clear();
    }
    private void CreateNewLevel()
    {
        var normalizedLevelNo = (curLevelNo-1) % levels.Count;
        _curLevel = Instantiate(levels[normalizedLevelNo]);
        _curLevel.transform.position = Vector3.zero;
        _curLevel.StartLevel(this);
    }
    private void DeletePreviousLevel()
    {
        if (_curLevel != null)
        {
            Destroy(_curLevel.gameObject);
        }
    }

    public void LevelCleard()
    {
        // Eski hatalý döngüyü temizledik, gameDirector'a kazanma emrini veriyoruz
        gameDirector.Win();

        // Bölüm kazanýldýðýnda coþkulu zafer sesini tetikliyoruz
        // 'FindObjectOfType' yerine 'FindFirstObjectByType' yazýyoruz
        var audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null && audioManager.levelWinAS != null)
        {
            audioManager.levelWinAS.Play();
        }
    }

    public void SetBallsDirection(Vector3 zero)
    {
        foreach (var b in _activeBalls)
        {
            b.SetBallDirection(Vector3.zero);
        }
    }

    public void HideBalls()
    {
        foreach (var b in _activeBalls)
        {
            b.transform.DOScale(0, .2f).SetEase(Ease.InBack).OnComplete(()=>Destroy(b.gameObject));
        }
        _activeBalls.Clear();
    }

    public void PowerUpCollected(Vector3 pos)
    {
        CreateNewBall(pos);
    }

    public void BallDestroyed(Ball ball)
    {
        _activeBalls.Remove(ball);
        if (_activeBalls.Count <= 0)
        {
            gameDirector.Lose();
        }
    }
}
