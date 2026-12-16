using UnityEngine;

public class OrcAnimEvent : EnemyAnimationEvent<Orc>
{
    [Header("Slam")]
    [SerializeField] private BoxCollider m_slamHitbox;
    [SerializeField] private SFX m_slamSFX;
    [SerializeField] private float m_slamHitboxDuration = 0.1f;
    [SerializeField] private GameObject m_slamGroundParticles;
    [SerializeField] private GameObject m_slamDebrisParticles;
    [SerializeField] private float m_slamParticleScale = 3f;

    [Header("Sword")]
    [SerializeField] private BoxCollider m_swordHitbox;
    [SerializeField] private SFX m_swingSFX;
    [SerializeField] private TrailRenderer m_swordTrail;
    [SerializeField] private float m_swingHitboxDuration = 0.3f;
    [SerializeField] private float m_swingTrailDuration = 0.4f;

    public void SwingStart()
    {
        m_attackSpeed = m_enemyScript.AttackSpeed;
        m_enemyScript.HandleAttackEffects(m_swingSFX, m_swordHitbox, m_swingHitboxDuration/m_attackSpeed, m_swordTrail, m_swingTrailDuration/m_attackSpeed);
    }

    public void SlamLanding()
    {
        m_attackSpeed = m_enemyScript.AttackSpeed;

        //enable hitbox
        m_enemyScript.HandleAttackEffects(m_slamSFX, m_slamHitbox, m_slamHitboxDuration/m_attackSpeed);

        //spawn particles
        GameObject slamParticles = Instantiate(m_slamGroundParticles, m_slamHitbox.bounds.center, m_slamHitbox.transform.rotation);
        slamParticles.transform.localScale = Vector3.one * m_slamParticleScale;

        GameObject slamDebrisParticles = Instantiate(m_slamDebrisParticles, m_slamHitbox.bounds.center, m_slamHitbox.transform.rotation);
        slamDebrisParticles.transform.localScale = Vector3.one * m_slamParticleScale;

        //shake camera
        ImpulseManager.GetInstance().PlayImpulse(CAMERA_EFFECT.GROUND_QUAKE);
    }

    public void JumpStart()
    {
        m_enemyScript.NavAgent.SetDestination(m_enemyScript.Target.position);
        m_enemyScript.NavAgent.velocity = transform.forward * Vector3.Distance(m_enemyScript.Target.position, transform.position);
    }
}
