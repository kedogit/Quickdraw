using UnityEngine;

public class EnemyAttack : EnemyState
{
    public EnemyAttack(Enemy enemyScript) : base(enemyScript)
    {
        //simply calls the enemy's attack function once to allow it to do whatever special/unique attack behavior it has
        m_enemyScript.Attack();
    }

    public override void Execute()
    {
        Rotate();
    }

    public override void OnExit()
    {
        m_enemyScript.ResumeRotation();
        m_enemyScript.Animator.speed = 1f;
    }
}
