using System.Collections.Generic;
using UnityEngine;

public class IdlePatrol : IIdleBehaviour
{
    private Enemy _enemy;
    private List<Transform> _points;
    private int _index;

    public IdlePatrol(List<Transform> points)
    {
        _points = points;
    }

    public void Enter(Enemy enemy)
    {
        _enemy = enemy;
    }

    public void Tick()
    {
        if (_points == null || _points.Count == 0) 
            return;

        Transform target = _points[_index];

        _enemy.transform.position = Vector3.MoveTowards(
            _enemy.transform.position,
            target.position,
            _enemy.patrolMoveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(_enemy.transform.position, target.position) < _enemy.patrolReachDistance)
        {
            _index = (_index + 1) % _points.Count;
        }
    }
}