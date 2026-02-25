using UnityEngine;

public class GameplayFactory : MonoBehaviour
{
    public static GameplayFactory I;

    public Bullet bulletPrefab;
    public Enemy enemyPrefab;
    public ExplosionFX explosionPrefab;

    private ObjectPool<Bullet> bulletPool;
    private ObjectPool<Enemy> enemyPool;
    private ObjectPool<ExplosionFX> explosionPool;

    void Awake()
    {
        I = this;
        bulletPool = new ObjectPool<Bullet>(bulletPrefab, 20, transform);
        enemyPool = new ObjectPool<Enemy>(enemyPrefab, 10, transform);
        explosionPool = new ObjectPool<ExplosionFX>(explosionPrefab, 10, transform);
    }

    public Bullet SpawnBullet(Vector3 pos, Quaternion rot) => bulletPool.Get(pos, rot);
    public Enemy SpawnEnemy(Vector3 pos, Quaternion rot) { var e = enemyPool.Get(pos, rot); e.ResetEnemy(); return e; }
    public ExplosionFX SpawnExplosion(Vector3 pos) => explosionPool.Get(pos, Quaternion.identity);

    public void ReleaseBullet(Bullet b) => bulletPool.Release(b);
    public void ReleaseEnemy(Enemy e) => enemyPool.Release(e);
    public void ReleaseExplosion(ExplosionFX fx) => explosionPool.Release(fx);
}
