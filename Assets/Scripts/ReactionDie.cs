using UnityEngine;

public class ReactionDie : IReactionBehaviour
{
    public void Enter(Enemy enemy)
    {
        GameObject.Destroy(enemy.gameObject);
    }

    public void Tick()
    {
        
    }
}