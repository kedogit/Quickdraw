using UnityEngine;

public abstract class EnemyState
{
    protected Enemy m_enemyScript;

    public EnemyState(Enemy enemyScript)
    {
        m_enemyScript = enemyScript;
    }

    public abstract void Execute();
    public abstract void OnExit();

    public virtual void TriggerStart(Collider target)
    {

    }

    protected void ResetPathing()
    {
        m_enemyScript.NavAgent.ResetPath();
        m_enemyScript.NavAgent.velocity = Vector3.zero;
    }

    protected void Rotate()
    {
        if (m_enemyScript.RotationEnabled)
        {
            Vector3 direction = m_enemyScript.Target.position - m_enemyScript.transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            m_enemyScript.transform.rotation = Quaternion.RotateTowards(m_enemyScript.transform.rotation, targetRotation, m_enemyScript.TurnSpeed * Time.deltaTime);
        }
    }

    public virtual void TriggerEnd()
    {

    }
}
