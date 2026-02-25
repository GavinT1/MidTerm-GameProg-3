using UnityEngine;

public class ExplosionFX : MonoBehaviour
{
    public float duration = 1f;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= duration)
        {
            GameplayFactory.I.ReleaseExplosion(this);
        }
    }
}
