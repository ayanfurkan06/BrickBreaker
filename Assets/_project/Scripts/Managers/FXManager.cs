using UnityEngine;

public class FXManager : MonoBehaviour
{
    public ParticleSystem brickDestroyPS;
    public ParticleSystem ballImpactPS;
    public ParticleSystem coinCollectPS;

    public void PlayBrickDestroyedParticles(Vector3 pos)
    {
        var newPS = Instantiate(brickDestroyPS);
        newPS.transform.position = pos;
        newPS.Play();
    }

    public void PlayBallImpactPS(Vector3 pos, Vector3 dir)
    {
        var newPS = Instantiate(ballImpactPS);
        newPS.transform.position = pos;
        newPS.transform.LookAt(pos + dir);
        newPS.Play();
    }
    public void PlayCoinCollectPS(Vector3 pos)
    {
        var newPS = Instantiate(coinCollectPS);
        newPS.transform.position = pos;
        newPS.Play();
    }
}
