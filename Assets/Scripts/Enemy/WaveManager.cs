using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public int _score = 0;
    public int _highScore = 0;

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

    private void Update()
    {
        _moveTimer += Time.deltaTime;
        if (_moveTimer > _moveUpInterval)
        {
            MoveUp();
            _moveTimer -= _moveUpInterval;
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
            _highScore = score;
        }
        UIManager.Instance.UpdateScore();
    }

    void MoveUp()
    {
        foreach (EnemyController enemy in _enemies)
        {
            enemy.MoveUp();
        }
    }
}
