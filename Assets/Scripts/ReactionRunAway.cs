using UnityEngine;

public class ReactionRunAway : IReactionBehaviour
{
    private Enemy _enemy;

    public void Enter(Enemy enemy)
    {
        _enemy = enemy;
    }

    public void Tick()
    {
        if (_enemy == null || _enemy.player == null)
            return;

        Vector3 dir = _enemy.transform.position - _enemy.player.position;

        dir.y = 0f;
        dir = dir.normalized;

        _enemy.transform.position += dir * Time.deltaTime * _enemy.moveSpeed;
    }
}