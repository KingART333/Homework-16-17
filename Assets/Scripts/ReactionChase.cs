using UnityEngine;

public class ReactionChase : IReactionBehaviour
{
    private Enemy _enemy;

    public void Enter(Enemy enemy)
    {
        _enemy = enemy;
    }

    public void Tick()
    {
        if (_enemy.player == null) 
            return;

        _enemy.transform.position = Vector3.MoveTowards(
            _enemy.transform.position,
            _enemy.player.position,
            _enemy.moveSpeed * Time.deltaTime 
        );
    }
}