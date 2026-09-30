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

    [Header("Dinamik Grid (Izgara) Ayarları")]
    [Tooltip("Yan yana kaç tuğla olacak?")]
    public int columns = 5; 
    [Tooltip("Alt alta kaç satır olacak?")]
    public int rows = 5;
    [Tooltip("Ekranın sağ ve sol kenarından ne kadar içeride başlasın?")]
    public float screenMarginX = 0.6f; 
    [Tooltip("İlk satırın Y eksenindeki başlangıç noktası (Aşağı/Yukarı kaydırmak için)")]
    public float startYOffset = -0.5f; 
    [Tooltip("Satırlar arasındaki dikey boşluk (Y Step)")]
    public float yStep = 1f; 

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
        // 1. Ekranın genişliğini ve yüksekliğini kameradan dinamik olarak al
        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;

        // 2. Ekranın sol kenarından margin (pay) kadar içeriden başla
        float startX = -camWidth + screenMarginX;

        // 3. Kullanılabilir toplam genişliği hesapla (Toplam genişlik eksi sağ/sol paylar)
        float availableWidth = (camWidth * 2) - (screenMarginX * 2);

        // 4. Tuğlalar arasındaki yatay boşluğu dinamik olarak hesapla (Sütunlara böl)
        // Eğer tek sütun varsa bölme hatasını önlemek için 1'e bölüyoruz
        float dynamicXStep = availableWidth / (columns > 1 ? (columns - 1) : 1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                var newTile = Instantiate(tilePrefab, transform);
                
                // Artık xStep ve startX tamamen cihazın ekran genişliğine göre çalışıyor
                newTile.transform.position = new Vector3(startX + (dynamicXStep * j), startYOffset + (i * yStep), 0);
                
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
            
            // Seçilen Tile'ın pozisyonuna yerleştir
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