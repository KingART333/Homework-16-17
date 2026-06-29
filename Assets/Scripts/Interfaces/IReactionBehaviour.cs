using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IReactionBehaviour
{
    void Enter(Enemy enemy);
    void Tick();
}
