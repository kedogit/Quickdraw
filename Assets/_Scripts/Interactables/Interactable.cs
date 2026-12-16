using System.Collections.Generic;
using UnityEngine;

public struct InteractableObject
{
    public Interactable interactTarget;
    public Vector3 position;
    public int interactID;
}

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] private int m_interactID = -1;

    private InteractableObject m_interactableObject;

    protected virtual void Start()
    {
        m_interactableObject.interactTarget = this;
        m_interactableObject.position = transform.position;
        m_interactableObject.interactID = m_interactID;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Dictionary<string, object> eventParams = new Dictionary<string,object>();
            eventParams.Add("InteractableObject", m_interactableObject);

            Observer.GetInstance().TriggerEvent(EVENT.ON_INTERACT_NEARBY, eventParams);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerExitRange();
        }
    }

    protected void DisableInteractable()
    {
        //disables collider and removes interact target
        GetComponent<BoxCollider>().enabled = false;
        PlayerExitRange();
        GetComponent<MeshRenderer>().materials[1] = null;
    }

    private void PlayerExitRange()
    {
        Dictionary<string, object> eventParams = new Dictionary<string, object>();
        eventParams.Add("ID", m_interactID);
        Observer.GetInstance().TriggerEvent(EVENT.ON_INTERACT_EXIT_RANGE, eventParams);
    }

    public abstract void InteractAction();
}
