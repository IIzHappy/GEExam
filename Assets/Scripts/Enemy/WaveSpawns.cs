using UnityEngine;

[CreateAssetMenu(fileName = "WaveSpawns", menuName = "New Wave")]
[System.Serializable]
public class WaveSpawns : ScriptableObject
{
    public GameObject enemy;
    public int _rows = 1;
    public int _columns = 1;
}
