using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AudioManager : MonoBehaviour
{
    public List<TextMeshProUGUI> musicBtnTexts;
    public List<TextMeshProUGUI> sfxBtnTexts;
    
    private bool musicMuted = false;
    private bool sfxMuted = false;

    public void ToggleMusic()
    {
        musicMuted = !musicMuted;
        
        // --- PLAYERPREFS KAYIT İŞLEMİ ---
        // bool değerini int olarak kaydediyoruz (0 = false/açık, 1 = true/kapalı)
        PlayerPrefs.SetInt("MusicMuted", musicMuted ? 1 : 0);
        PlayerPrefs.Save();
        
        foreach (var m in musicAS) { m.mute = musicMuted; }

        foreach (var txt in musicBtnTexts)
        {
            if (txt != null)
            {
                txt.text = musicMuted ? "MUSIC: OFF" : "MUSIC: ON";
                txt.color = Color.black; 

                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null)
                {
                    btnImage.color = musicMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
                }

                if (txt.transform.parent.gameObject.activeInHierarchy)
                {
                    txt.transform.parent.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f);
                }
            }
        }
    }

    public void ToggleSFX()
    {
        sfxMuted = !sfxMuted;
        
        // --- PLAYERPREFS KAYIT İŞLEMİ ---
        PlayerPrefs.SetInt("SFXMuted", sfxMuted ? 1 : 0);
        PlayerPrefs.Save();

        // Tüm SFX kaynaklarını sustur veya aç
        if (impactAS != null) impactAS.mute = sfxMuted;
        if (explodeAS != null) explodeAS.mute = sfxMuted;
        if (positiveAS != null) positiveAS.mute = sfxMuted;
        if (failAS != null) failAS.mute = sfxMuted;
        if (coinCollectAS != null) coinCollectAS.mute = sfxMuted;
        if (errorAS != null) errorAS.mute = sfxMuted;
        if (successAS != null) successAS.mute = sfxMuted;
        if (uiClickAS != null) uiClickAS.mute = sfxMuted;
        if (levelWinAS != null) levelWinAS.mute = sfxMuted;
        if (powerUpSpawnAS != null) powerUpSpawnAS.mute = sfxMuted;
        if (powerUpCollectAS != null) powerUpCollectAS.mute = sfxMuted;

        foreach (var txt in sfxBtnTexts)
        {
            if (txt != null)
            {
                txt.text = sfxMuted ? "SFX: OFF" : "SFX: ON";
                txt.color = Color.black; 

                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null)
                {
                    btnImage.color = sfxMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
                }

                if (txt.transform.parent.gameObject.activeInHierarchy)
                {
                    txt.transform.parent.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f);
                }
            }
        }
    }

    public AudioSource impactAS;
    public AudioSource explodeAS;
    public AudioSource positiveAS;
    public AudioSource failAS;
    public AudioSource coinCollectAS;
    public AudioSource errorAS;
    public AudioSource successAS; 
    public AudioSource uiClickAS; 
    public AudioSource levelWinAS; 
    public AudioSource powerUpSpawnAS;   
    public AudioSource powerUpCollectAS; 

    public List<AudioSource> musicAS;

    public void PlayImpactAS() { impactAS.Play(); }
    public void PlayExplodeAS() { explodeAS.Play(); }
    public void PlayPositiveAS() { positiveAS.Play(); }
    public void PlayFailAS() { failAS.Play(); }
    public void PlayCoinCollectAS() { coinCollectAS.Play(); }
    public void PlayUIClick() { if (uiClickAS != null) uiClickAS.Play(); }

    public void StartMusic(int levelNo)
    {
        if (musicAS.Count > 0 && musicAS[0].isPlaying) return;

        foreach (var m in musicAS)
        {
            m.Stop();
            m.volume = .5f;
        }

        if (musicAS.Count > 0 && musicAS[0] != null)
        {
            musicAS[0].Play(); 
        }
    }

    public void StopMusic()
    {
        foreach (var m in musicAS)
        {
            m.DOFade(0, 1f);
        }
    }

    private static AudioManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    void Start()
    {
        // --- OYUN AÇILDIĞINDA KAYITLARI YÜKLE ---
        // Eğer kayıt yoksa varsayılan olarak 0 (yani ses açık) gelir.
        musicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        sfxMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;

        // Yüklenen değere göre Müzik hoparlörlerini ayarla
        foreach (var m in musicAS) { m.mute = musicMuted; }

        // Yüklenen değere göre SFX hoparlörlerini ayarla
        if (impactAS != null) impactAS.mute = sfxMuted;
        if (explodeAS != null) explodeAS.mute = sfxMuted;
        if (positiveAS != null) positiveAS.mute = sfxMuted;
        if (failAS != null) failAS.mute = sfxMuted;
        if (coinCollectAS != null) coinCollectAS.mute = sfxMuted;
        if (errorAS != null) errorAS.mute = sfxMuted;
        if (successAS != null) successAS.mute = sfxMuted;
        if (uiClickAS != null) uiClickAS.mute = sfxMuted;
        if (levelWinAS != null) levelWinAS.mute = sfxMuted;
        if (powerUpSpawnAS != null) powerUpSpawnAS.mute = sfxMuted;
        if (powerUpCollectAS != null) powerUpCollectAS.mute = sfxMuted;

        // Başlangıçta Müzik Butonlarını Kayıtlı Duruma Göre Renklendir/Yaz
        foreach (var txt in musicBtnTexts)
        {
            if (txt != null)
            {
                txt.text = musicMuted ? "MUSIC: OFF" : "MUSIC: ON";
                txt.color = Color.black; 
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null) btnImage.color = musicMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
            }
        }

        // Başlangıçta SFX Butonlarını Kayıtlı Duruma Göre Renklendir/Yaz
        foreach (var txt in sfxBtnTexts)
        {
            if (txt != null)
            {
                txt.text = sfxMuted ? "SFX: OFF" : "SFX: ON";
                txt.color = Color.black; 
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null) btnImage.color = sfxMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
            }
        }
    }
}