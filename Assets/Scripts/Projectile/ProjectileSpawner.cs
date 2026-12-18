using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSpawner", menuName = "New Proj Spawner")]
[System.Serializable]
public class ProjectileSpawner : ScriptableObject
{
    public GameObject _projectile;
    public int _layer = 7;
    public float _speed = 1;
    public string _debugSpawn = "proj spawned";
    public GameObject SpawnProjectile(Vector3 _spawn)
    {
        GameObject proj = Instantiate(_projectile, Vector3.zero, Quaternion.identity, ProjectileManager.Instance.gameObject.transform);
        proj.layer = _layer;
        proj.transform.position = _spawn;
        proj.GetComponent<Projectile>().Activate(_speed);
        Debug.Log(_debugSpawn);
        return proj;
    }

    public void RespawnProjectile(GameObject proj, Vector3 _spawn)
    {
        proj.layer = _layer;
        proj.transform.position = _spawn;
        proj.SetActive(true);
        proj.GetComponent<Projectile>().Activate(_speed);
        Debug.Log(_debugSpawn);
    }
}
