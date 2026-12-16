using TMPro;
using UnityEngine;

public class OverworldTutorials : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_tutorialText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            m_tutorialText.text = "";
        }
    }
}
