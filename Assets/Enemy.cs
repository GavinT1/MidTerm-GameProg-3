using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float hp;
    public float maxHp = 3f;
    public float speed = 3f;
    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public void ResetEnemy()
    {
        hp = maxHp;
        transform.localScale = Vector3.one * Random.Range(0.7f, 1.4f);
    }

    void Update()
    {
        if (GameController.I == null) return;
        if (player == null) return;

        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.LookAt(player.position);

        if (transform.position.y < -50f) transform.position = Vector3.zero;
    }

    void OnCollisionEnter(Collision c)
    {
        Bullet b = c.gameObject.GetComponent<Bullet>();
        if (b != null)
        {
            hp -= 1f;
            if (hp <= 0)
            {
                GameplayFactory.I.SpawnExplosion(transform.position);
                GameplayFactory.I.ReleaseEnemy(this);
            }
        }
    }
}
