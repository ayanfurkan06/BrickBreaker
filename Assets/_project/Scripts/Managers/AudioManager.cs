using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AudioManager : MonoBehaviour
{
    // Bunlarýn baþýna "List<...>" eklemelisin ve sonuna 's' takýsý koyalým ki karýþmasýn
    public List<TextMeshProUGUI> musicBtnTexts;
    public List<TextMeshProUGUI> sfxBtnTexts;
    // AudioManager.cs içine eklenecekler
    private bool musicMuted = false;
    private bool sfxMuted = false;

    public void ToggleMusic()
    {
        musicMuted = !musicMuted;
        foreach (var m in musicAS) { m.mute = musicMuted; }

        foreach (var txt in musicBtnTexts)
        {
            if (txt != null)
            {
                // 1. Yazýyý Güncelle
                txt.text = musicMuted ? "MUSIC: OFF" : "MUSIC: ON";

                txt.color = Color.black; // Durum ne olursa olsun yazý hep net ve siyah kalacak

                // 3. Butonun Arka Plan Rengini Deðiþtir (Opsiyonel ama çok þýk olur)
                // txt.transform.parent (butonun kendisi) üzerindeki Image komponentine ulaþýr
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null)
                {
                    btnImage.color = musicMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
                }

                // DOTween Animasyonu (Zaten eklemiþtik)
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
                // 1. Yazýyý Güncelle
                txt.text = sfxMuted ? "SFX: OFF" : "SFX: ON";

                txt.color = Color.black; // Durum ne olursa olsun yazý hep net ve siyah kalacak

                // 3. Butonun Arka Plan Rengini Deðiþtir
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null)
                {
                    btnImage.color = sfxMuted ? new Color(1f, 0.3f, 0.3f) : new Color(0.3f, 1f, 0.3f);
                }

                // DOTween Animasyonu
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
    public AudioSource successAS; // Baþarýlý geliþtirme sesini çalacak hoparlör
    public AudioSource uiClickAS; // Tüm UI buton týklamalarý için ortak hoparlör
    public AudioSource levelWinAS; // Bölüm kazanýldýðýnda çalacak kutlama hoparlörü
    public AudioSource powerUpSpawnAS;   // Özel güç tuðladan döküldüðünde çalacak
    public AudioSource powerUpCollectAS; // Özel güç pedalla toplandýðýnda çalacak

    public List<AudioSource> musicAS;

    public void PlayImpactAS()
    {
        impactAS.Play();
    }
    public void PlayExplodeAS()
    {
        explodeAS.Play();
    }
    public void PlayPositiveAS()
    {
        positiveAS.Play();
    }
    public void PlayFailAS()
    {
        failAS.Play();
    }
    public void PlayCoinCollectAS()
    {
        coinCollectAS.Play();
    }
    public void PlayUIClick()
    {
        if (uiClickAS != null)
        {
            uiClickAS.Play();
        }
    }

    public void StartMusic(int levelNo)
    {
        // Hali hazýrda müzik zaten çalýyorsa, baþtan baþlatýp bölüp kesintisi yaratma
        if (musicAS.Count > 0 && musicAS[0].isPlaying)
        {
            return;
        }

        // Eðer tüm müzikler durdurulmuþsa, listedeki o ilk (yeni) müziði çal
        foreach (var m in musicAS)
        {
            m.Stop();
            m.volume = .5f;
        }

        if (musicAS.Count > 0 && musicAS[0] != null)
        {
            musicAS[0].Play(); // Hangi bölümde olursan ol, daima senin seçtiðin ilk müziði çalar!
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
            DontDestroyOnLoad(gameObject); // Ýlk doðan AudioManager ölümsüz olur
        }
        else
        {
            Destroy(gameObject); // Eðer sahnede zaten bir tane varsa, yeni doðaný hemen siler
        }
    }

    void Start()
    {

        // Müzik Butonlarý Baþlangýç
        foreach (var txt in musicBtnTexts)
        {
            if (txt != null)
            {
                txt.text = "MUSIC: ON";
                txt.color = Color.black; // <-- YAZI SÝYAH OLDU
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null) btnImage.color = new Color(0.3f, 1f, 0.3f);
            }
        }

        // SFX Butonlarý Baþlangýç
        foreach (var txt in sfxBtnTexts)
        {
            if (txt != null)
            {
                txt.text = "SFX: ON";
                txt.color = Color.black; // <-- YAZI SÝYAH OLDU
                var btnImage = txt.transform.parent.GetComponent<UnityEngine.UI.Image>();
                if (btnImage != null) btnImage.color = new Color(0.3f, 1f, 0.3f);
            }
        }

    }
}
