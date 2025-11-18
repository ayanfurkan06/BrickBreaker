using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    public Brick basicBrickPrefab;
    public Brick indestructableBrickPrefab;
    public Brick toughBrickPrefab;

    private List<Brick> _bricks = new List<Brick>();

    private FXManager _fxManager;
    private LevelManager _levelManager;

    public Tile tilePrefab;
    private List<Tile> _availabelTiles = new List<Tile>();

    public void StartLevel(LevelManager levelManager)
    {
        _levelManager = levelManager;
        _fxManager = _levelManager.gameDirector.fXManager;
        GenerateAvailableTiles();

        var brickCount = 1;

        if (levelManager.curLevelNo < 11)
        {
            brickCount = _levelManager.curLevelNo;
        }
        else
        {
            var difference = levelManager.curLevelNo - 10;
            brickCount = 10 + difference / 2;
        }
        brickCount = System.Math.Min(brickCount, 20);

        GenerateBricks(brickCount);        
    }

    private void GenerateAvailableTiles()
    {
        var xStep = 1f;
        var yStep = 1f;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                var newTile = Instantiate(tilePrefab, transform);
                newTile.transform.position = new Vector3(-2f + xStep * j, -.5f + i * yStep, 0);
                _availabelTiles.Add(newTile);
            }
        }
    }

    private void GenerateBricks(int brickCount)
    {
        var state = Random.state;
        Random.InitState(_levelManager.curLevelNo);

        var didSpawnTough = false;

        for (int i = 0; i < brickCount; i++)
        {
            var brickPrefab = basicBrickPrefab;

            var randomValue = Random.value;

            if (i > 0 && randomValue < .15f)
            {
                brickPrefab = indestructableBrickPrefab;
            }
            else if (!didSpawnTough && i > 0 && randomValue < .25f)
            {
                brickPrefab = toughBrickPrefab;
                didSpawnTough = true;
            }

                var newBrick = Instantiate(brickPrefab, transform);
            var xPosRandomizer = Random.Range(-1, 2);
            newBrick.transform.localPosition = SelectFromAvailableTiles();

            if (brickPrefab != indestructableBrickPrefab)
            {
                _bricks.Add(newBrick);
            }

            newBrick.StartBrick(this, _levelManager);
        }
        Random.state = state;
    }

    Vector3 SelectFromAvailableTiles()
    {
        var selectedTile = _availabelTiles[Random.Range(0, _availabelTiles.Count)];
        _availabelTiles.Remove(selectedTile);
        return selectedTile.transform.position;
    }

    public void BrickDestroyed(Brick brick)
    {
        _bricks.Remove(brick);
        _fxManager.PlayBrickDestroyedFX(brick.transform.position);
        
        if (_bricks.Count == 0)
        {
            _levelManager.LevelCleard();
        }
        else
        {
            var randomValue = Random.value;
            if (randomValue < .5f)
            {
                _levelManager.gameDirector.coinManager.CreateCoinAtPosition(brick.transform.position);
            }
            else if (randomValue < .6f)
            {
                _levelManager.gameDirector.powerUpManager.SpawnPowerUp(brick.transform.position);
            }
        }
    }

    public void ToughBrickGotHit(Vector3 pos)
    {
        _levelManager.gameDirector.powerUpManager.SpawnPowerUp(pos);
    }
}
