using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour, CanDamage
{
    public static PlayerController instance = null;
    public ProjectileSpawner _projSpawner;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    Rigidbody2D _rb;
    BoxCollider2D _boxCollider;

    public Transform _startPoint;
    public int _lives = 3;
    public TMP_Text _livesText;

    [SerializeField] float _moveSpeed = 8;

    [SerializeField] float _shootDelay = 0.5f;
    float _shootTimer = 0;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        _rb.linearVelocityX = Input.GetAxisRaw("Horizontal") * _moveSpeed;

        _shootTimer += Time.deltaTime;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            if (_shootTimer > _shootDelay)
            {
                ProjectileManager.Instance.SpawnProjectile(_projSpawner, transform.position);
                _shootTimer = 0;
            }
        }
    }

    public void Hit()
    {
        _lives--;
        UIManager.Instance.UpdateLives();
        if (_lives <= 0)
        {
            Debug.Log("Game Over");
            UIManager.Instance.GameOver();
        }
    }

    void InitProjectiles(int projectiles)
    {

    }
}
