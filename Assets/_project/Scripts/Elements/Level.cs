using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    public Brick brickPrefab;

    private List<Brick> _bricks = new List<Brick>();

    private FXManager _fxManager;
    private LevelManager _levelManager;

    public void StartLevel(LevelManager levelManager)
    {
        _levelManager = levelManager;
        _fxManager = _levelManager.gameDirector.fXManager;

        var state = Random.state;
        Random.InitState(_levelManager.curLevelNo);

        var brickCount = System.Math.Min(_levelManager.curLevelNo, 8);


        GenerateBricks(brickCount);

        Random.state = state;
    }

    private void GenerateBricks(int brickCount)
    {
        for (int i = 0; i < brickCount; i++)
        {
            var newBrick = Instantiate(brickPrefab, transform);
            var xPosRandomizer = Random.Range(-1, 2);
            newBrick.transform.localPosition = new Vector3(xPosRandomizer * 1.5f, i * .6f, 0);
            _bricks.Add(newBrick);
            newBrick.StartBrick(this, _levelManager);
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
