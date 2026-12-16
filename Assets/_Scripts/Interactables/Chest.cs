using System.Collections;
using UnityEngine;

public class Chest : Interactable
{
    [SerializeField] private Animation m_textAnimation;
    [SerializeField] private float m_textDelay = 0.5f;

    private Animation m_animator;

    override protected void Start()
    {
        base.Start();
        m_animator = GetComponent<Animation>();
    }
    public override void InteractAction()
    {
        //give the player the grapple, play the animation and disable the interactable (parent func)
        Observer.GetInstance().TriggerEvent(EVENT.ACQUIRED_ITEM_GRAPPLE);
        m_animator.Play();
        StartCoroutine(StartTextAnimation());
        AudioManager.GetInstance().PlaySFX(SFX.CHEST_OPEN, transform.position);
        AudioManager.GetInstance().PlaySFX(SFX.ITEM_ACQUIRED, transform.position);
        DisableInteractable();
    }

    private IEnumerator StartTextAnimation()
    {
        yield return new WaitForSeconds(m_textDelay);
        m_textAnimation.Play();
    }
}
