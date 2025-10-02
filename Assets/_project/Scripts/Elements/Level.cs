using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    private List<Brick> _bricks;

    private FXManager _fxManager;
    private LevelManager _levelManager;

    public void StartLevel(LevelManager levelManager)
    {
        _levelManager = levelManager;
        _fxManager = _levelManager.gameDirector.fXManager;
        _bricks = GetComponentsInChildren<Brick>().ToList();
        foreach (var brick in _bricks)
        {
            brick.StartBrick(this, _levelManager);
        }
    }

    public void BrickDestroyed(Brick brick)
    {
        _bricks.Remove(brick);
        _fxManager.PlayBrickDestroyedParticles(brick.transform.position);
        if (_bricks.Count == 0)
        {
            _levelManager.LevelCleard();
        }
    }
}
