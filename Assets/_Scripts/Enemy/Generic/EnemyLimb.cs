using UnityEngine;

public class EnemyLimb : MonoBehaviour
{
    [SerializeField] private GameObject m_hitParticles;
    [SerializeField] private GameObject m_bloodParticles;
    [SerializeField] private Enemy m_enemyScript;
    [SerializeField] private BodyPart m_bodyPart;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player Projectile"))
        {
            //lodge arrow in body and hurt the enemy
            if (m_hitParticles) { Instantiate(m_hitParticles, other.ClosestPoint(transform.position), transform.rotation); }
            if (m_bloodParticles) { Instantiate(m_bloodParticles, other.ClosestPoint(transform.position), transform.rotation); }
            other.GetComponent<Projectile>().LodgeArrow(GetComponent<CapsuleCollider>().bounds.center, this.transform);
            m_enemyScript.Hurt(other.gameObject.GetComponent<Projectile>().GetDamage(), m_bodyPart);
        }
    }
}
