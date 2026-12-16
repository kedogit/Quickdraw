using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    private Transform m_player;

    void Start()
    {
        m_player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    //used for overworld UI elements, mostly
    void Update()
    {
        transform.LookAt(m_player);
    }
}
