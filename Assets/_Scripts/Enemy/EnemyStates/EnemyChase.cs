using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : EnemyState
{
    public EnemyChase(Enemy enemyScript) : base(enemyScript)
    {
        enemyScript.Animator.SetBool("isRunning", true);
    }

    public override void Execute()
    {
        NavMeshAgent agent = m_enemyScript.NavAgent;

        //check for transition
        if (agent.remainingDistance <= agent.stoppingDistance && agent.remainingDistance > 0) //check for distance
        {
            if (m_enemyScript.TargetAhead()) //check for facing
            {
                ResetPathing();
                m_enemyScript.ChangeState(new EnemyAttack(m_enemyScript));
            }
        }

        //grunt
        m_enemyScript.ElapseGrunts();

        //move
        agent.SetDestination(m_enemyScript.Target.position);

        //rotate
        Rotate();
    }

    public override void OnExit()
    {
        m_enemyScript.Animator.SetBool("isRunning", false);
    }
}