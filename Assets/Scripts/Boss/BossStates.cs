using UnityEngine;

public class BossNormalState : IBossState
{
    public void Enter(Boss2 boss)
    {
        boss.StartPhaseAttacks(1f);
        Debug.Log("Boss: Fase normal");
    }

    public void Update(Boss2 boss)
    {
        if (boss.HealthPercentage <= 0.5f)
            boss.ChangeState(new BossAggressiveState());
    }

    public void Exit(Boss2 boss)
    {
        boss.StopAttacks();
    }
}

public class BossAggressiveState : IBossState
{
    public void Enter(Boss2 boss)
    {
        boss.StartPhaseAttacks(1.25f);
        boss.SetBossColor(new Color(1f, 0.5f, 0f));
        Debug.Log("Boss: Fase agresiva");
    }

    public void Update(Boss2 boss)
    {
        if (boss.HealthPercentage <= 0.25f)
            boss.ChangeState(new BossCriticalState());
    }

    public void Exit(Boss2 boss)
    {
        boss.StopAttacks();
    }
}

public class BossCriticalState : IBossState
{
    public void Enter(Boss2 boss)
    {
        boss.StartPhaseAttacks(1.6f);
        boss.SetBossColor(Color.red);
        Debug.Log("Boss: Fase critica");
    }

    public void Update(Boss2 boss)
    {
    }

    public void Exit(Boss2 boss)
    {
        boss.StopAttacks();
    }
}