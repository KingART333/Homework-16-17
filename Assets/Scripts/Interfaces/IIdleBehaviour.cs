using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IIdleBehaviour
{
    void Enter(Enemy enemy);
    void Tick();
}
