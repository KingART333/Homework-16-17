using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    public GameObject enemyPrefab;

    public IdleType idleType;
    public ReactionType reactionType;

    public List<Transform> patrolPoints;

    public Transform player;

    void Start()
    {
        GameObject enemyObj = Instantiate(enemyPrefab, transform.position, Quaternion.identity);

        Enemy enemy = enemyObj.GetComponent<Enemy>();

        IIdleBehaviour idle = CreateIdle();
        IReactionBehaviour reaction = CreateReaction();

        enemy.Init(idle, reaction, player);
    }

    IIdleBehaviour CreateIdle()
    {
        switch (idleType)
        {
            case IdleType.Stand:
                return new IdleStand();

            case IdleType.Patrol:
                return new IdlePatrol(patrolPoints);

            case IdleType.RandomWalk:
                return new IdleRandomWalk();

            default:
                return new IdleStand();
        }
    }

    IReactionBehaviour CreateReaction()
    {
        switch (reactionType)
        {
            case ReactionType.Chase:
                return new ReactionChase();

            case ReactionType.RunAway:
                return new ReactionRunAway();

            case ReactionType.Die:
                return new ReactionDie();

            default:
                return new ReactionChase();
        }
    }
}
