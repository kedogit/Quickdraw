using System.Collections.Generic;
using UnityEngine;

public class PlayerHPBar : MonoBehaviour
{
    [SerializeField] private Animator m_hpBarAnimator;

    private const float m_maxHP = 100f;

    void Start()
    {
        Observer.GetInstance().SubscribeTo(EVENT.ON_PLAYER_HURT, OnHPChange);
        UpdateHPBar(m_maxHP);
    }

    private void OnDisable()
    {
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_PLAYER_HURT, OnHPChange);
    }

    private void OnHPChange(Dictionary<string,object> eventParams)
    {
        float currentHPPercent = (float)eventParams["HPPercent"];
        UpdateHPBar(currentHPPercent);
    }

    private void UpdateHPBar(float hpPercent)
    {
        m_hpBarAnimator.SetFloat("Fill", hpPercent);
    }
}
