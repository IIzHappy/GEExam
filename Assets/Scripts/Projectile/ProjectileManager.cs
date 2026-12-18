using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    public static ProjectileManager Instance = null;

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

    public void SpawnProjectile(ProjectileSpawner spawner, Vector3 spawn)
    {
        GameObject proj;
        if (_available.Count > 0)
        {
            proj = _available[0];
            _available.Remove(proj);
            spawner.RespawnProjectile(proj, spawn);
        }
        else
        {
            proj = spawner.SpawnProjectile(spawn);
            _pool.Add(proj);
        }
    }

    public void DespawnProjectile(GameObject projectile)
    {
        _available.Add(projectile);
    }
}
