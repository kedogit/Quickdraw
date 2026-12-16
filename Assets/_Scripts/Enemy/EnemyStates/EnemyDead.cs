using UnityEngine;
using UnityEngine.AI;

public class EnemyDead : EnemyState
{
    private float m_elapsed;
    private float m_cleanupTime;

    public EnemyDead(Enemy enemyScript, float cleanupTime) : base(enemyScript)
    {
        m_cleanupTime = cleanupTime;
        m_elapsed = 0f;
        ResetPathing();

        enemyScript.Animator.SetTrigger("Death");
    }

    public override void Execute()
    {
        m_elapsed += Time.deltaTime;
        if (m_elapsed >= m_cleanupTime)
        {
            MonoBehaviour.Destroy(m_enemyScript.gameObject);
        }
    }

    public override void OnExit()
    {
    }
}
