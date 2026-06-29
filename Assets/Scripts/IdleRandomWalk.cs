using UnityEngine;

public class IdleRandomWalk : IIdleBehaviour
{
    private Enemy _enemy;
    private Vector3 _direction;
    private float _timer;

    public void Enter(Enemy enemy)
    {
        _enemy = enemy;
        PickDirection();
    }

    public void Tick()
    {
        _timer += Time.deltaTime;

        if (_timer >= _enemy.randomWalkChangeTime)
        {
            PickDirection();
            _timer = 0;
        }

        _enemy.transform.position += _direction * Time.deltaTime * _enemy.idleMoveSpeed;
    }

    void PickDirection()
    {
        _direction = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
    }
}