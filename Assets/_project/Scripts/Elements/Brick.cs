using DG.Tweening;
using System;
using UnityEngine;

public class Brick : MonoBehaviour
{
    private AudioManager _audioManager;
    private Level _level;
    private IncrementalManager _incrementalManager;

    public int startHealth;
    private int _currentHealth;
    private Color _stepValue;

    public SpriteRenderer sprite;

    public float colorStep;

    public void StartBrick(Level level, LevelManager levelManager)
    {
        if (levelManager.curLevelNo > 20 && levelManager.curLevelNo < 31)
        {
            startHealth += 1;
        }
        else if (levelManager.curLevelNo > 30)
        {
            startHealth += 2;
        }
        _level = level;
        _audioManager = levelManager.gameDirector.audioManager;
        _incrementalManager = levelManager.gameDirector.incrementalManager;
        _currentHealth = startHealth;
        sprite.color = new Color(1, 1 - _currentHealth * colorStep, 1 - _currentHealth * colorStep, 1);        
    }

    public void GetHit()
    {
        var totalDamage = 1 + _incrementalManager.GetDamageUpgradeCount();
        _currentHealth -= totalDamage;
        PlayVisualFX();
        if (_currentHealth <= 0)
        {
            DestroyBrick();
        }
    }

    private void PlayVisualFX()
    {
        sprite.transform.DOKill();
        sprite.transform.localScale = .2f * Vector3.one;
        sprite.transform.localPosition = Vector3.zero;
        sprite.transform.DOScale(.23f, .05f).SetLoops(2, LoopType.Yoyo);
        sprite.DOColor(new Color(1, 1 - _currentHealth * colorStep, 1 - _currentHealth * colorStep, 1), .1f);
        sprite.transform.DOPunchPosition(Vector3.one * .1f, .1f, 100);
    }

    private void DestroyBrick()
    {
        gameObject.SetActive(false);
        _level.BrickDestroyed(this);
        _audioManager.PlayExplodeAS();
    }
    private void OnDestroy()
    {
        sprite.transform.DOKill();
        sprite.DOKill();
    }
}
