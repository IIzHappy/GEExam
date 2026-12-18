using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public int _score = 0;
    public int _highScore = 0;

    int _wave = 0;
    public List<WaveSpawns> _waves = new List<WaveSpawns>();

    public float _moveUpInterval = 5;
    float _moveTimer = 0;

    List<EnemyController> _enemies = new List<EnemyController>();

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
    private void Start()
    {
        SpawnWave();
    }

    private void Update()
    {
        _moveTimer += Time.deltaTime;
        if (_moveTimer > _moveUpInterval)
        {
            MoveUp();
            _moveTimer -= _moveUpInterval;
        }
    }

    void SpawnWave()
    {
        int rows = _waves[_wave]._rows;
        int columns = _waves[_wave]._columns;
        GameObject enemy = _waves[_wave].enemy;
        float posY = transform.position.y;
        float posX = transform.position.x - columns/2;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Instantiate(enemy, new Vector3(posX + j, posY + i, 0), Quaternion.identity);
            }
        }
    }

    public void AddEnemy(EnemyController enemy)
    {
        _enemies.Add(enemy);
    }

    public void EnemyDeath(EnemyController enemy, int score)
    {
        _enemies.Remove(enemy);
        _score += score;
        if (_score >= _highScore)
        {
            _highScore = _score;
        }
        UIManager.Instance.UpdateScore();
        if (_enemies.Count == 0)
        {
            if (_wave >= _waves.Count)
            {
                UIManager.Instance.WinGame();
                Time.timeScale = 0;
            }
            else
            {
                _wave++;
                SpawnWave();
            }
        }
    }

    void MoveUp()
    {
        foreach (EnemyController enemy in _enemies)
        {
            enemy.MoveUp();
        }
    }
}
