using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;

    public float aggroRange = 5f;
    public float moveSpeed = 3f;

    public float idleMoveSpeed = 2f;
    public float randomWalkChangeTime = 1f;
    public float patrolMoveSpeed = 2f;
    public float patrolReachDistance = 0.2f;

    private IIdleBehaviour _idleBehaviour;
    private IReactionBehaviour _reactionBehaviour;

    private bool _isReacting;

    public void Init(IIdleBehaviour idle, IReactionBehaviour reaction, Transform playerTarget)
    {
        _idleBehaviour = idle;
        _reactionBehaviour = reaction;
        player = playerTarget;

        _idleBehaviour.Enter(this);
        _isReacting = false;
    }

    void Update()
    {
        if (player == null) 
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!_isReacting && distance <= aggroRange)
        {
            _isReacting = true;
            _reactionBehaviour.Enter(this);
        }
        else if (_isReacting && distance > aggroRange)
        {
            _isReacting = false;
            _idleBehaviour.Enter(this);
        }

        if (_isReacting)
            _reactionBehaviour.Tick();
        else
            _idleBehaviour.Tick();
    }

}
