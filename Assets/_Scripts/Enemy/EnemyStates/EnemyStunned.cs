using UnityEngine;
using UnityEngine.AI;

public class EnemyStunned : EnemyState
{
    private float m_elapsed;
    private float m_stunDuration;

    public EnemyStunned(Enemy enemyScript, float stunDuration) : base(enemyScript)
    {
        ResetPathing();
        m_stunDuration = stunDuration;
        enemyScript.Animator.SetBool("isStunned", true);
    }

    public override void Execute()
    {
        m_elapsed += Time.deltaTime;
        if (m_elapsed > m_stunDuration)
        {
            m_enemyScript.ChangeState(new EnemyChase(m_enemyScript));
        }
    }

    public override void OnExit()
    {
        m_enemyScript.Animator.SetBool("isStunned", false);
        m_enemyScript.ResetStun();
    }
}
