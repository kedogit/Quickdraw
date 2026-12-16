using UnityEngine;
using UnityEngine.AI;

public class EnemyHurt : EnemyState
{
    public float m_elapsed;
    public const float m_staggerTime = 0.5f;
    public EnemyHurt(Enemy enemyScript) : base(enemyScript)
    {
        ResetPathing();
        enemyScript.Animator.SetTrigger("Hurt");
    }

    public override void Execute()
    {
        m_elapsed += Time.deltaTime;
        if (m_elapsed > m_staggerTime)
        {
            m_enemyScript.ChangeState(new EnemyChase(m_enemyScript));
        }
    }

    public override void OnExit()
    {
    }
}
