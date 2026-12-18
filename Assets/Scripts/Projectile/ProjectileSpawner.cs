using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSpawner", menuName = "New Proj Spawner")]
[System.Serializable]
public class ProjectileSpawner : ScriptableObject
{
    public static GameObject _projectile;
    public int _layer = 7;
    public float _speed = 1;
    public GameObject SpawnProjectile(Vector3 _spawn)
    {
        GameObject proj = Instantiate(_projectile, Vector3.zero, Quaternion.identity, ProjectileManager.Instance.gameObject.transform);
        proj.SetActive(false);
        return proj;
    }

    public void RespawnProjectile(GameObject proj, Vector3 _spawn)
    {
        proj.layer = _layer;
        proj.transform.position = _spawn;
        proj.GetComponent<Projectile>()._speed = _speed;
        proj.SetActive(true);
    }
}
