
public class IdleStand : IIdleBehaviour
{
    private Enemy _enemy;

    public void Enter(Enemy enemy)
    {
        _enemy = enemy;
    }

    public void Tick()
    {

    }
}