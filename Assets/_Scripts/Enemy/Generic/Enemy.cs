using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum BodyPart
{
    HEAD,
    BODY
}

public enum EnemySize
{
    SMALL,
    BIG
}

public abstract class Enemy : MonoBehaviour
{
    [Header("Stun")]
    [SerializeField] private float m_maxStun = 100f;
    [SerializeField] private float m_stunDuration = 2f;
    [SerializeField] private float m_stunRecoveryDelay = 2f;
    [SerializeField] private float m_stunRecoveryTickRate = 0.2f;
    [SerializeField] private float m_stunRecoveryPerTick = 5f;

    [Header("Stats")]
    [SerializeField] private float m_maxHP = 100f;
    [SerializeField] private float m_turnSpeed = 75f;
    [SerializeField] protected float m_attackSpeed = 1f;
    [SerializeField] private float m_deathCleanupTime = 15f;

    [Header("References")]
    [SerializeField] protected Animator m_animator;
    [SerializeField] private GameObject m_bars;
    [SerializeField] private GameObject m_stunParticles;

    [Header("Sounds")]
    [SerializeField] private ENEMY m_enemyType;
    [SerializeField] private SFX m_hurtSFX;
    [SerializeField] private SFX m_deathSFX;
    [SerializeField] private SFX m_gruntSFX;
    [SerializeField] protected bool m_grunts = false;
    [SerializeField] private float m_gruntsMinDelay = 3f;
    [SerializeField] private float m_gruntsMaxDelay = 10f;

    [Header("Body Parts")]
    [SerializeField] private float m_bodyMultiplier = 1f;
    [SerializeField] private float m_headshotMultiplier = 2f;

    public float AttackSpeed => m_attackSpeed;
    public Transform Target => m_target;
    public ENEMY EnemyType => m_enemyType;
    public NavMeshAgent NavAgent => m_agent;
    public Animator Animator => m_animator;
    public bool RotationEnabled => m_canRotate;
    public float TurnSpeed => m_turnSpeed;

    protected NavMeshAgent m_agent;
    protected AudioSource m_audioSource;
    protected Transform m_target;
    protected int m_targetMask = 0;

    private float m_currStun;
    private bool m_ongoingStunRecovery;
    private bool m_ongoingStunDelay;
    private Coroutine m_stunDelayCoroutine;
    private Coroutine m_stunRecoveryCoroutine;

    private float m_currentHP;
    protected EnemySize m_enemySize;

    private Animator m_hpBarAnimator;
    private Animator m_stunFillAnimator;
    private Animation m_stunFlashAnimator;

    private bool m_canRotate = true;

    private ArenaTrigger m_arenaScript;

    protected Dictionary<BodyPart, float> bodyDamageMultipliers;

    protected EnemyState m_currentState;

    private float m_gruntsElapsed = 0f;
    private float m_gruntsDelay = 0f;
    private const float m_gruntGracePeriod = 2f;

    public abstract void Attack();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        //hide HP bars
        m_bars.SetActive(false);

        if (m_target == null)
        {
            m_currentState = new EnemyIdle(this);
        }
        else
        {
            m_currentState = new EnemyChase(this);
        }

        m_currentHP = m_maxHP;
        m_agent = GetComponent<NavMeshAgent>();
        m_audioSource = GetComponent<AudioSource>();

        //change to consts
        m_hpBarAnimator = m_bars.transform.Find("HPBar/Fill").GetComponent<Animator>();
        m_stunFillAnimator = m_bars.transform.Find("StunBar/Fill").GetComponent<Animator>();
        m_stunFlashAnimator = m_bars.transform.Find("StunBar/Border").GetComponent<Animation>();

        //create the body part dictionary for hurt function
        bodyDamageMultipliers = new Dictionary<BodyPart, float>();
        bodyDamageMultipliers.Add(BodyPart.BODY, m_bodyMultiplier);
        bodyDamageMultipliers.Add(BodyPart.HEAD, m_headshotMultiplier);

        m_gruntsDelay = DetermineNextGruntDelay();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        m_currentState.Execute();
    }

    public void ElapseGrunts()
    {
        //makes the enemy grunt periodically
        if (m_grunts)
        {
            m_gruntsElapsed += Time.deltaTime;

            if (m_gruntsElapsed >= m_gruntsDelay)
            {
                Grunt();
                DetermineNextGruntDelay();
            }
        }
    }

    //called by states to prevent enemy rotation
    public void StopRotation()
    {
        m_canRotate = false;
    }

    //called by states to resume enemy rotation
    public void ResumeRotation()
    {
        m_canRotate = true;
    }

    //plays the grunt sfx
    protected void Grunt()
    {
        if (m_gruntsElapsed >= m_gruntGracePeriod)
        {
            AudioManager.GetInstance().PlayPitchShiftedSFX(m_gruntSFX, transform.position);
            m_gruntsElapsed = 0;
        }
    }

    //randomizes next grunt time
    private float DetermineNextGruntDelay()
    {
        return Random.Range(m_gruntsMinDelay, m_gruntsMaxDelay);
    }

    public void DecideNextMove()
    {
        if (m_currentState is EnemyAttack)
        {
            //if target is in front, attack
            if (TargetAhead())
            {
                Attack();
            }
            else //otherwise start chasing
            {
                ChangeState(new EnemyChase(this));
            }
        }
    }

    public virtual bool TargetAhead()
    {
        bool targetFound = false;

        //sends a spherecast forward. if hits the target, target is in front.
        if (Physics.SphereCast(transform.position, 1f, transform.forward, out RaycastHit hit, m_agent.stoppingDistance, m_targetMask))
        {
            if (hit.collider.gameObject == m_target.gameObject)
            {
                targetFound = true;
            }
        }

        return targetFound;
    }

    public void SetTarget(Transform target)
    {
        //most importantly used by arena script to target player
        m_target = target;

        //NOTE FOR FUTURE REFERENCE:
        //each individual layer in a bitmask is represented by 0s and 1s starting from the right side of a 32-bit int.
        //layer 7 would be [...]01000000 because it's the 7th number from the right
        //which is why you take 1 and bitshift it by the layer's integer to get a mask containing only that layer
        m_targetMask = 1 << target.gameObject.layer;
    }

    public void SetArenaScript(ArenaTrigger script)
    {
        m_arenaScript = script;
    }

    public void Hurt(float damageAmount, BodyPart partHit)
    {
        if (m_currentState is not EnemyDead)
        {
            //damage result is used to determine hitmarker color
            string damageResult = "Regular";

            //if damage multiplier is equivalent to head or higher, considered a critical hit
            if (bodyDamageMultipliers[partHit] >= bodyDamageMultipliers[BodyPart.HEAD])
            {
                damageResult = "Critical";
            }

            //show bars
            m_bars.SetActive(true);

            //update HP
            UpdateHP(m_currentHP - damageAmount * bodyDamageMultipliers[partHit]);

            //increment stun gauge
            AccumulateStun(damageAmount);

            //if hp at 0, die
            if (m_currentHP <= 0)
            {
                Die();
                damageResult = "Kill";
            }
            else
            {
                //play hurt sfx
                AudioManager.GetInstance()?.PlaySFX(m_hurtSFX, transform.position);

                //needed in case the player hurts an enemy that never spotted them
                if (m_target == null)
                {
                    SetTarget(GameObject.FindGameObjectWithTag("Player").transform);
                }

                //if enemy is not stunned and is small, hurt state. if big, chasing state.
                if (m_currentState is not EnemyStunned)
                {
                    if (m_enemySize == EnemySize.SMALL)
                    {
                        ChangeState(new EnemyHurt(this));
                    }
                    else
                    {
                        ChangeState(new EnemyChase(this));
                    }
                }
            }
            //trigger event for hitmarker
            Dictionary<string, object> hurtEventParams = new Dictionary<string, object>();
            hurtEventParams.Add("HitmarkerType", damageResult);
            Observer.GetInstance().TriggerEvent(EVENT.ON_ENEMY_HURT, hurtEventParams);
        }
    }

    private void UpdateHP(float newHP)
    {
        m_currentHP = newHP;
        m_hpBarAnimator.SetFloat("Fill", m_currentHP / m_maxHP * 100);
    }

    private void UpdateStun(float newStun)
    {
        m_currStun = newStun;
        m_stunFillAnimator.SetFloat("Fill", m_currStun / m_maxStun * 100);
    }

    private void AccumulateStun(float stunAmount)
    {
        //add the stun to the stun gauge
        UpdateStun(m_currStun + stunAmount);

        //stop ongoing stun recovery routines if any
        if (m_ongoingStunDelay)
        {
            StopCoroutine(m_stunDelayCoroutine);
            m_ongoingStunDelay = false;
        }
        if (m_ongoingStunRecovery)
        {
            StopCoroutine(m_stunRecoveryCoroutine);
            m_ongoingStunRecovery = false;
        }

        //if current stun is higher than max, change state to stunned
        if (m_currStun >= m_maxStun)
        {
            m_currStun = m_maxStun;
            StunEnemy();
        }
        //if stun not at max, restart the delay for stun recovery and stop any active recovery
        else
        {
            m_stunDelayCoroutine = StartCoroutine(StunRecoveryDelay());
        }
    }

    private void StunEnemy()
    {
        m_stunParticles.SetActive(true);
        m_stunFlashAnimator.Play();
        ChangeState(new EnemyStunned(this, m_stunDuration));
    }

    private IEnumerator StunRecoveryDelay()
    {
        m_ongoingStunDelay = true;

        yield return new WaitForSeconds(m_stunRecoveryDelay);
        if (!m_ongoingStunRecovery)
        {
            m_stunRecoveryCoroutine = StartCoroutine(StartStunRecovery());
        }

        m_ongoingStunDelay = false;
    }

    private IEnumerator StartStunRecovery()
    {
        m_ongoingStunRecovery = true;

        //initial recovery tick
        m_currStun -= m_stunRecoveryPerTick;

        //while stun is above 0, keep recovering
        while (m_currStun > 0)
        {
            yield return new WaitForSeconds(m_stunRecoveryTickRate);
            m_currStun -= m_stunRecoveryPerTick;
            UpdateStun(m_currStun - m_stunRecoveryPerTick);
        }

        //sets the stun to exactly 0 to make sure it is not a negative number
        ResetStun();
        m_ongoingStunRecovery = false;
    }

    public void ResetStun()
    {
        UpdateStun(0);
        m_stunParticles.SetActive(false);
        m_stunFlashAnimator.Stop();
    }

    private void Die()
    {
        //if stunned, disable stun animation and particles
        m_animator.SetBool("isStunned", false);
        m_stunParticles.SetActive(false);

        //turn off overhead bars
        m_bars.SetActive(false);

        //if arena enemy, tell arena to increment kill count
        m_arenaScript?.RegisterKill();

        //play death sfx
        AudioManager.GetInstance()?.PlaySFX(m_deathSFX, transform.position);

        //change state and disable agent
        ChangeState(new EnemyDead(this, m_deathCleanupTime));
        m_agent.enabled = false;

        //turn off each limb collider
        CapsuleCollider[] colliders = GetComponentsInChildren<CapsuleCollider>();
        foreach (CapsuleCollider collider in colliders)
        {
            collider.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SetTarget(other.transform);
            m_currentState.TriggerStart(other);
        }
    }

    public void ChangeState(EnemyState newState)
    {
        ResumeRotation();
        m_currentState.OnExit();
        m_currentState = newState;
    }
}
