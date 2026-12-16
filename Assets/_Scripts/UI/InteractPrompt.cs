using TMPro;
using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_interactPrompt;
    [SerializeField] private string m_promptText = "Press F to interact!";

    void Start()
    {
        Observer.GetInstance().SubscribeTo(EVENT.ON_INTERACT_NEARBY, ShowInteractPrompt);
        Observer.GetInstance().SubscribeTo(EVENT.ON_INTERACT_TARGETS_CLEARED, HideInteractPrompt);
    }

    private void OnDisable()
    {
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_INTERACT_NEARBY, ShowInteractPrompt);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_INTERACT_TARGETS_CLEARED, HideInteractPrompt);
    }

    private void ShowInteractPrompt()
    {
        m_interactPrompt.text = m_promptText;
    }

    private void HideInteractPrompt()
    {
        m_interactPrompt.text = "";
    }
}
