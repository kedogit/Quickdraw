using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    private const float m_playerDamage = 999f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Player>().Hurt(m_playerDamage);
        }
    }
}
