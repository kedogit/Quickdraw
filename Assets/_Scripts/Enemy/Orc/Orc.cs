using System;
using System.Collections;
using UnityEngine;

public class Orc : EnemyMelee
{
    [Header("Orc")]
    [SerializeField] private float m_swingDamage = 25f;
    [SerializeField] private float m_swingRange = 4f;
    [SerializeField] private float m_slamDamage = 30f;
    [SerializeField] private AudioClip m_swingSFX;

    private void Awake()
    {
        EnemyAttackScript swordScript = GetComponentInChildren<EnemyAttackScript>();
        swordScript.SetAttackDamage(m_swingDamage);

        OrcSlam slamScript = GetComponentInChildren<OrcSlam>();
        slamScript.SetAttackDamage(m_slamDamage);

        m_enemySize = EnemySize.BIG;
    }

    public override void Attack()
    {
        //apply the attack speed to the animator
        m_animator.speed = m_attackSpeed;

        //calculate the flattened distance between the orc and the target
        Vector3 flattenedTargetPos = m_target.position;
        flattenedTargetPos.y = 0;

        Vector3 flattenedOrcPos = transform.position;
        flattenedTargetPos.y = 0;

        if (Vector3.Distance(flattenedTargetPos, flattenedOrcPos) > m_swingRange)
        {
            JumpAttack();
        }
        else
        {
            Swing();
        }
    }

    private void Swing()
    {
        StopRotation();
        m_animator.SetTrigger("Swing");
    }

    private void JumpAttack()
    {
        StopRotation();
        m_animator.SetTrigger("JumpAttack");
    }
}
