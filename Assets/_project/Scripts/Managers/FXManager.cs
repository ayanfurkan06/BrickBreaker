using UnityEngine;

public class FXManager : MonoBehaviour
{
    public CameraShake cameraShake;
    public ParticleSystem brickDestroyPS;
    public ParticleSystem ballImpactPS;
    public ParticleSystem coinCollectPS;

    public float cameraShakeMagnitude;
    public float cameraShakeDuration;

    public void PlayBrickDestroyedFX(Vector3 pos)
    {
        var newPS = Instantiate(brickDestroyPS);
        newPS.transform.position = pos;
        newPS.Play();
        cameraShake.Shake(cameraShakeMagnitude, cameraShakeDuration);
    }

    public void PlayBallImpactPS(Vector3 pos, Vector3 dir, Color color)
    {
        var newPS = Instantiate(ballImpactPS);
        newPS.transform.position = pos;
        newPS.transform.LookAt(pos + dir);
        var main = newPS.main;
        main.startColor = color;
        newPS.Play();
    }
    public void PlayCoinCollectPS(Vector3 pos)
    {
        var newPS = Instantiate(coinCollectPS);
        newPS.transform.position = pos;
        newPS.Play();
    }
}
