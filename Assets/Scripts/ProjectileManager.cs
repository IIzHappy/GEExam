using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    public static ProjectileManager Instance;
    public GameObject _projectile;

    [SerializeField] int _poolSize = 10;
    List<GameObject> _pool = new List<GameObject>();
    List<GameObject> _available = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    void Start()
    {
        InitPool();
    }

    void InitPool()
    {
        for (int i = 0; i < _poolSize; ++i)
        {
            GameObject proj = Instantiate(_projectile, transform.position, Quaternion.identity, transform);
            proj.SetActive(false);
            _pool.Add(proj);
            _available.Add(proj);
        }
    }

    public GameObject SpawnProjectile()
    {
        GameObject proj;
        if (_available.Count > 0)
        {
            proj = _available[0];
            _available.Remove(proj);
        }
        else
        {
            proj = Instantiate(_projectile, transform.position, Quaternion.identity, transform);
            _pool.Add(proj);
        }
        proj.SetActive(true);
        proj.transform.position = PlayerController.instance.transform.position;

        return proj;
    }

    public void SpawnProjectilePlayer()
    {
        GameObject proj = SpawnProjectile();
        proj.layer = 7; //set to player projectile layer
    }

    public void SpawnProjectileEnemy()
    {
        GameObject proj = SpawnProjectile();
        proj.layer = 8;
    }

    public void DespawnProjectile(GameObject projectile)
    {
        _available.Add(projectile);
    }
}
