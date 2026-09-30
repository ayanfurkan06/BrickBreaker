using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public bool clickToMove;
    
    [Header("Oyun Durumu")]
    public bool isGameStarted = false; // Oyunun başlayıp başlamadığını tutan değişken

    private Player _player;
    private Camera _mainCamera;

    private void Start()
    {
        _player = GetComponent<Player>();
        _mainCamera = Camera.main; // Performans için kamerayı baştan hafızaya alıyoruz
    }

    private void Update()
    {
        // EĞER OYUN BAŞLAMADIYSA AŞAĞIDAKİ KODLARI OKUMA, DİREKT ÇIK!
        if (!isGameStarted) 
        {
            return; 
        }

        if (clickToMove)
        {
            if (Input.GetMouseButtonDown(0)) DragStarted();
            if (Input.GetMouseButton(0)) Dragged();
            if (Input.GetMouseButtonUp(0)) DragStopped();
        }
        else
        {
            Dragged();
        }
    }

    public void EnableMovement()
    {
        isGameStarted = true;
    }

    public void DisableMovement()
    {
        isGameStarted = false;
    }

    void DragStarted()
    {
        
    }
    
    void Dragged()
    {
        // Ekrandaki dokunma noktasını direkt dünya koordinatlarına çeviriyoruz.
        // Cihazın ekranı ne kadar uzun/kısa olursa olsun bu metot asla şaşmaz.
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        
        _player.MovePlayer(worldPos.x);
    }
    
    void DragStopped()
    {

    }
}