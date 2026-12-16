using UnityEngine;

public class EnemyIdle : EnemyState
{
    public EnemyIdle(Enemy enemyScript) : base(enemyScript)
    {
    }

    public override void Execute()
    {
        m_enemyScript.ElapseGrunts();
    }

    public override void OnExit()
    {
    }

    public override void TriggerStart(Collider target)
    {
        m_enemyScript.ChangeState(new EnemyChase(m_enemyScript));
    }
}
