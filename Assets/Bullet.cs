using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    private float life = 2.5f;
    private float timer;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        timer = 0f;
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed; // give bullet forward velocity
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= life)
        {
            GameplayFactory.I.ReleaseBullet(this);
        }
    }

    void OnCollisionEnter(Collision c)
    {
        GameplayFactory.I.SpawnExplosion(transform.position);
        GameplayFactory.I.ReleaseBullet(this);
    }
}
