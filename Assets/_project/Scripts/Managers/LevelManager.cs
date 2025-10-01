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
    private Ball _curBall;
    public void RestartLevelManager()
    {
        DeletePreviousLevel();
        CreateNewLevel();
        DeletePreviousBall();
        CreateNewBall();
    }

    private void CreateNewBall()
    {
        _curBall = Instantiate(ballPrefab);
        _curBall.transform.position = new Vector3(0,-3f,0);
        _curBall.StartBall(this, new Vector3(Random.Range(-1f, 1f), 1, 0));
    }

    private void DeletePreviousBall()
    {
        if (_curBall != null)
        {
            Destroy(_curBall.gameObject);
        }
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
        _curBall.SetBallDirection(Vector3.zero);
        gameDirector.Win();
    }

    public void SetBallDirection(Vector3 zero)
    {
        _curBall.SetBallDirection(Vector3.zero);
    }

    public void HideBall()
    {
        _curBall.transform.DOScale(0, .2f).SetEase(Ease.InBack);
    }
}
