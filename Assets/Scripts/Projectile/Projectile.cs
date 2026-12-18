using UnityEngine;

public class Projectile : MonoBehaviour, CanDamage
{
    public bool _inUse = false;
    public float _lifeSpan = 2;
    float _timer = 0;

    Rigidbody2D _rb;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _lifeSpan)
        {
            Despawn();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<CanDamage>() != null) {
            collision.gameObject.GetComponent<CanDamage>().Hit();
                }
        Hit();
    }

    public void Activate(float speed)
    {
        _timer = 0;
        _inUse = true;
        _rb.linearVelocityY = speed;
    }

    public void Despawn()
    {
        _inUse = false;
        ProjectileManager.Instance.DespawnProjectile(gameObject);
        gameObject.SetActive(false);
    }

    public void Hit()
    {
        //Despawn();
    }
}
