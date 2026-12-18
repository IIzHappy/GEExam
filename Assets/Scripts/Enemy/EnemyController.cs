using UnityEngine;

public class EnemyController : MonoBehaviour, CanDamage
{
    public int _maxHp = 2;
    int _curHp;
    public int _score = 100;
    public Vector2 _shootIntervalRange = new Vector2(5, 20);
    float timer;

    public ProjectileSpawner _spawner;
    void Start()
    {
        WaveManager.Instance.AddEnemy(this);
        timer = Random.Range(_shootIntervalRange.x, _shootIntervalRange.y);
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            Shoot();
            timer += Random.Range(_shootIntervalRange.x, _shootIntervalRange.y);
        }
    }

    public void InitEnemy(int hp)
    {
        _maxHp = hp;
        _curHp = _maxHp;
    }

    public void Shoot()
    {
        ProjectileManager.Instance.SpawnProjectile(_spawner, transform.position);
    }

    public void Hit()
    {
        _curHp--;
        if (_curHp <= 0)
        {
            Death();
        }
    }

    void Death()
    {
        WaveManager.Instance.EnemyDeath(this, _score);
        Destroy(gameObject);
    }

    public void MoveUp()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y - .5f, transform.position.z);
    }
}
