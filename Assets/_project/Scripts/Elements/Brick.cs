using DG.Tweening;
using TMPro;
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

    public TextMeshPro healthTMP;

    public void StartBrick(Level level, LevelManager levelManager)
    {
        //startHealth = Random.Range(2, 6);
        startHealth = 1;

        var bonusHealth = levelManager.curLevelNo / 5;

        startHealth += bonusHealth;

        _level = level;
        _audioManager = levelManager.gameDirector.audioManager;
        _incrementalManager = levelManager.gameDirector.incrementalManager;
        _currentHealth = startHealth;
        healthTMP.text = _currentHealth.ToString();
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
        else
        {
            healthTMP.text = _currentHealth.ToString();
        }
    }

    private void PlayVisualFX()
    {
        sprite.transform.DOKill();
        sprite.transform.localScale = .45f * Vector3.one;
        sprite.transform.localPosition = Vector3.zero;
        sprite.transform.DOScale(.55f, .1f).SetLoops(2, LoopType.Yoyo);
        healthTMP.DOKill();
        healthTMP.color = Color.white;
        healthTMP.DOColor(Color.red, .1f).SetLoops(2, LoopType.Yoyo);
        //sprite.transform.DOPunchPosition(Vector3.one * .1f, .1f, 100);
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
