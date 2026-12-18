using UnityEngine;

public class EnemyController : MonoBehaviour
{
    int _maxHp = 2;
    int _curHp;

    void Start()
    {
        
    }

    public void InitEnemy(int hp)
    {
        _maxHp = hp;
        _curHp = _maxHp;
    }

    public void Shoot()
    {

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
        //notify observers

    }
}
