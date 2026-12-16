using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("References - General")]
    [SerializeField] private Transform m_hookStartPoint;
    [SerializeField] private Transform m_playerBow;
    [SerializeField] private Transform m_playerCamera;
    [SerializeField] private InputActionAsset m_actions;
    [SerializeField] private GameObject m_hookHead;
    [SerializeField] private GameObject m_arrowPrefab;

    [Header("References - Audio")]
    [SerializeField] private AudioClip m_shootBowSFX;
    [SerializeField] private AudioClip m_pullStringSFX;


    [Header("Health")]
    [SerializeField] private float m_maxHP = 100f;
    [SerializeField] private float m_invulnTime = 0.5f;

    [Header("WASD")]
    [SerializeField] private float m_moveSpeed = 5f;
    [SerializeField] private float m_airRotationSpeed = 10f;
    [SerializeField] private float m_airDrag = 0.97f;
    [SerializeField] private float m_grappleAcceleration = 3f;

    [Header("Jump")]
    [SerializeField] private float m_jumpForce = 5f;
    [SerializeField] private float m_doubleJumpUpForce = 2f;
    [SerializeField] private float m_doubleJumpForwardForce = 4f;
    [SerializeField] private float m_stationaryKickstartForce = 5f;
    [SerializeField] private float m_stationaryKickstartThreshold = 0.5f;

    [Header("Dash")]
    [SerializeField] private float m_dashForce = 5f;
    [SerializeField] private float m_dashCooldown = 2f;
    [SerializeField] private float m_dashDecayRate = 0.95f;
    [SerializeField] private float m_dashDuration = 0.3f;

    [Header("Hook")]
    [SerializeField] private float m_hookDrawSpeed = 5f;
    [SerializeField] private float m_hookRange = 20f;
    [SerializeField] private float m_hookAimLeeway = 1.5f;

    [Header("Hook Rope")]
    [SerializeField] private float m_ropeAnimRigidity = 700f;
    [SerializeField] private float m_ropeAnimDamper = 15f;
    [SerializeField] private int m_ropeAnimQuality = 20;
    [SerializeField] private float m_ropeAnimIntensity = 30f;
    [SerializeField] private float m_ropeAnimWaveCount = 3f;
    [SerializeField] private AnimationCurve m_ropeAnimCurve;

    [Header("Hook - Swing")]
    [SerializeField] private float m_grappleKickstartForce = 15f;
    [SerializeField] private float m_jointMinDistance = 0.8f;
    [SerializeField] private float m_jointMaxDistance = 0.25f;
    [SerializeField] private float m_jointSpring = 4.5f;
    [SerializeField] private float m_jointDamper = 7f;
    [SerializeField] private float m_jointMassScale = 4.5f;

    [Header("Hook - Zip")]
    [SerializeField] private float m_zipSpeed = 1.8f;
    [SerializeField] private float m_zipHopHeight = 6f;

    [Header("Bow")]
    [SerializeField] private float m_bowFullChargeTime = 2.0f;
    [SerializeField] private float m_arrowForce = 60f;
    [SerializeField] private float m_bowTargetDistance = 15f;
    [SerializeField] private float m_reloadTime = 1.0f;
    [SerializeField] private float m_arrowDamage = 55f;

    //public getters for player states
    public float GrappleAcceleration => m_grappleAcceleration;
    public float AirRotationSpeed => m_airRotationSpeed;
    public float MoveSpeed => m_moveSpeed;
    public Vector3 MoveVector => m_moveVector;
    public LayerMask GroundLayer => m_groundLayer;
    public float DashDecayRate => m_dashDecayRate;
    public float DashDuration => m_dashDuration;
    public float AirDrag => m_airDrag;
    public float JumpKickstart => m_stationaryKickstartForce;
    public float JumpKickstartThreshold => m_stationaryKickstartThreshold;
    public float JumpForce => m_jumpForce;
    public float BowChargeLevel => m_bowChargeNormalized;


    //input actions
    private InputAction m_move;
    private InputAction m_jump;
    private InputAction m_dash;
    private InputAction m_hook;
    private InputAction m_shoot;
    private InputAction m_interact;

    //components
    private Rigidbody m_body;
    private CapsuleCollider m_collider;

    //hp
    private float m_currentHP;
    private bool m_isInvuln;

    //movement
    private Vector3 m_moveVector;
    private Vector3 m_inputVector;
    private LayerMask m_groundLayer;
    private BasePlayerState m_currentState;

    //jump related
    private bool m_playerHasDoubleJump;
    private int m_jumpCount;

    //dash related
    private float m_dashTimer;
    private bool m_dashReady;

    //camera related
    private Quaternion m_cameraRotation = Quaternion.identity;

    //hook related
    private bool m_playerHasGrapple;
    private bool m_grappleInProgress;
    private float m_drawRopeTimer;
    private Vector3 m_currentHookPosition;
    private Vector3 m_hookAnchor;
    private SpringJoint m_joint;
    private LineRenderer m_hookLineRenderer;
    private Transform m_hookHeadInstance;
    private Action m_grappleAction;
    private Coroutine m_ropeCoroutine;
    private LayerMask m_grappleMask;

    //hook rope related
    private float m_ropeAnimCurrentVelocity;
    private float m_ropeAnimTarget;
    private float m_ropeAnimValue;

    //checkpoint
    private Vector3 m_checkpointPos;

    //bow related
    private Animator m_bowAnimator;
    private AudioSource m_bowAudioSource;
    private const float m_readyToShootThreshold = 3;
    private float m_bowChargeTime;
    private float m_bowChargeNormalized;
    private GameObject m_currentArrow;
    private bool m_readyToFire;
    private Transform m_arrowHolder;

    //cheats
    private bool m_godMode;
    private bool m_instaKill;
    private const float m_instaKillDamage = 999f;

    //interactions
    private List<InteractableObject> m_interactTargets;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeState(new PlayerStateAirborne(this));
        SetActionMaps();
        EnableAllInputs();

        m_body = GetComponent<Rigidbody>();
        m_hookLineRenderer = GetComponent<LineRenderer>();
        m_collider = GetComponent<CapsuleCollider>();
        m_grappleMask = LayerMask.GetMask("Enemy", "Grappleable");

        m_bowAnimator = m_playerBow.GetComponent<Animator>();
        m_bowAudioSource = m_playerBow.GetComponent<AudioSource>();
        m_arrowHolder = m_playerBow.Find("ArrowHolder");

        m_checkpointPos = transform.position;

        m_body.freezeRotation = true;

        m_currentHP = m_maxHP;

        StartCoroutine(LoadArrow());

        m_playerHasGrapple = PlayerPrefs.GetInt("hasGrapple") == 1 ? true : false;

        #region OBSERVER SUBS
        Observer.GetInstance().SubscribeTo(EVENT.ON_LEVEL_COMPLETE, DisableAllInputs);
        Observer.GetInstance().SubscribeTo(EVENT.ON_CHEAT_GODMODE, GodModeToggle);
        Observer.GetInstance().SubscribeTo(EVENT.ON_CHEAT_INSTAKILL, InstakillToggle);
        Observer.GetInstance().SubscribeTo(EVENT.ON_MENU_TOGGLED, TogglePlayerInputs);
        Observer.GetInstance().SubscribeTo(EVENT.ON_INTERACT_NEARBY, SetInteractTarget);
        Observer.GetInstance().SubscribeTo(EVENT.ON_INTERACT_EXIT_RANGE, ClearInteractTarget);
        Observer.GetInstance().SubscribeTo(EVENT.ACQUIRED_ITEM_GRAPPLE, AcquireGrapple);
        #endregion


        m_groundLayer = LayerMask.GetMask("Ground");
        m_interactTargets = new List<InteractableObject>();
    }

    private void OnDestroy()
    {
        #region OBSERVER UNSUBS
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_LEVEL_COMPLETE, DisableAllInputs);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_CHEAT_GODMODE, GodModeToggle);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_CHEAT_INSTAKILL, InstakillToggle);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_MENU_TOGGLED, TogglePlayerInputs);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_INTERACT_NEARBY, SetInteractTarget);
        Observer.GetInstance().UnsubscribeTo(EVENT.ON_INTERACT_EXIT_RANGE, ClearInteractTarget);
        Observer.GetInstance().UnsubscribeTo(EVENT.ACQUIRED_ITEM_GRAPPLE, AcquireGrapple);
        #endregion
    }

    private void SetActionMaps()
    {
        m_jump = m_actions.FindAction("Jump");
        m_dash = m_actions.FindAction("Dash");
        m_move = m_actions.FindAction("Move");
        m_hook = m_actions.FindAction("Hook");
        m_shoot = m_actions.FindAction("Shoot");
        m_interact = m_actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        CalculateVectors();
        FetchCameraRotation();
        JumpHandling();
        Dash();
        Grapple();
        Interact();
        ReadyBow();
        GrappleExitHandling();
        ShootArrow();
    }
    
    void FixedUpdate()
    {
        m_currentState.Move();
        RotateBody();
    }

    public void SetReferences(Transform playerCam, Transform playerBow)
    {
        m_playerCamera = playerCam;
        m_playerBow = playerBow;
    }

    public bool CheckGrounded()
    {
        if (m_currentState is PlayerStateGrounded or PlayerStateDashing)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void FetchCameraRotation()
    {
        Vector3 cameraForward = m_playerCamera.forward;
        cameraForward.y = 0;

        if (cameraForward.sqrMagnitude > 0.01f)
        {
            m_cameraRotation = Quaternion.LookRotation(cameraForward.normalized);
        }
    }

    private void RotateBody()
    {
        m_body.MoveRotation(m_cameraRotation);
    }

    private void SetInteractTarget(Dictionary<string, object> eventParams)
    {
        InteractableObject interactObject = (InteractableObject)eventParams["InteractableObject"];
        m_interactTargets.Insert(0, interactObject);
    }

    private void ClearInteractTarget(Dictionary<string, object> eventParams)
    {
        int id = (int)eventParams["ID"];

        //finds the interact target with the proper ID and removes it from the list
        int targetIndex = m_interactTargets.FindIndex(target => target.interactID == id);
        m_interactTargets.RemoveAt(targetIndex);

        //if no more interact targets, trigger event
        if (m_interactTargets.Count == 0)
        {
            Observer.GetInstance().TriggerEvent(EVENT.ON_INTERACT_TARGETS_CLEARED);
        }
    }

    private void Interact()
    {
        if (m_interact.WasPressedThisFrame())
        {
            if (m_interactTargets.Count > 0)
            {
                float currentClosestDistance = Mathf.Infinity;
                int currentClosestIndex = 0;

                //loops through interact targets and calculates distance. finds the closest one to interact with
                for (int i = 0; i < m_interactTargets.Count; i++)
                {
                    float distance = Vector3.Distance(transform.position, m_interactTargets[i].position);
                    if (distance > currentClosestDistance)
                    {
                        currentClosestDistance = distance;
                        currentClosestIndex = i;
                    }
                }

                m_interactTargets[currentClosestIndex].interactTarget.InteractAction();
            }
        }
    }

    private void GodModeToggle()
    {
        m_godMode = !m_godMode;
    }

    private void InstakillToggle()
    {
        m_instaKill = !m_instaKill;
    }

    public void SetCheckpoint(Vector3 pos)
    {
        m_checkpointPos = pos;
        Debug.Log("checkpoint pos updated, " + m_checkpointPos);
    }

    #region MOVEMENT

    public void ChangeState(BasePlayerState newState)
    {
        m_currentState = newState;
    }

    private void CalculateVectors()
    {
        //get the transforms to gauge current direction
        Vector3 forwardDirection = transform.forward;
        Vector3 sideDirection = transform.right;

        //get the player's inputs
        m_inputVector = m_move.ReadValue<Vector2>();

        //create a movement vector by multiplying the inputs with their directions
        m_moveVector = (forwardDirection * m_inputVector.y + sideDirection * m_inputVector.x);
    }

    private void JumpHandling()
    {
        if (m_jump.WasPressedThisFrame())
        {
            //if on the ground, regular jump
            if ((m_currentState is PlayerStateGrounded || m_currentState is PlayerStateDashing) && m_jumpCount < 1)
            {
                Vector3 up = Vector3.up * m_jumpForce;
                Jump(up);
            }

            //if not on the ground, double jump force (forward force)
            else if (m_jumpCount < 2 && m_playerHasDoubleJump)
            {
                Vector3 upAndForward = Vector3.up * m_doubleJumpUpForce + transform.forward * m_doubleJumpForwardForce;
                Jump(upAndForward);
            }
        }
    }

    private void Jump(Vector3 force)
    {
        //if velocity is negative, set it to 0
        if (m_body.linearVelocity.y < 0)
        {
            ResetVelocity('Y');
        }

        //play sfx
        AudioManager.GetInstance()?.PlaySFX(SFX.PLAYER_JUMP);

        //change state
        ChangeState(new PlayerStateJumping(this));

        //add force
        m_body.AddForce(force, ForceMode.Impulse);
        m_jumpCount++;
    }

    public void ResetJumpCount()
    {
        m_jumpCount = 0;
    }

    private void Dash()
    {
        if (!m_dashReady)
        {
            m_dashTimer += Time.deltaTime;
        }

        if (m_dashTimer >= m_dashCooldown)
        {
            m_dashReady = true;
        }

        if (m_dashReady && m_dash.WasPressedThisFrame() && CheckGrounded())
        {
            //play sfx
            AudioManager.GetInstance()?.PlaySFX(SFX.PLAYER_DASH);

            Vector2 inputVector = m_move.ReadValue<Vector2>();
            Vector3 dashDirection;

            //if not pressing any movement keys, dash forward. otherwise, dash in the input direction
            if (inputVector == Vector2.zero)
            {
                dashDirection = transform.forward;
            }
            else
            {
                dashDirection = m_moveVector;
            }

            //multiply by dash force
            dashDirection *= m_dashForce;

            //change state
            ChangeState(new PlayerStateDashing(this));

            //add the force and reset dash timer
            m_body.AddForce(dashDirection, ForceMode.Impulse);
            m_dashTimer = 0;
            m_dashReady = false;
        }
    }

    //function to reset velocity for the jump and dash functions
    private void ResetVelocity(char axis)
    {
        Vector3 linearVelocity = m_body.linearVelocity;
        switch (axis)
        {
            case 'X':
                linearVelocity.x = 0;
                break;
            case 'Y':
                linearVelocity.y = 0;
                break;
            case 'Z':
                linearVelocity.z = 0;
                break;
        }
        m_body.linearVelocity = linearVelocity;
    }
    #endregion

    #region DAMAGE

    public void Hurt(float damage)
    {
        if (!m_isInvuln && !m_godMode)
        {
            //play sfx
            AudioManager.GetInstance()?.PlaySFX(SFX.PLAYER_HURT);

            //reduce hp and start invuln window
            m_currentHP -= damage;
            StartCoroutine(InvincibilityWindow());

            //trigger hurt event
            Dictionary<string, object> eventParams = new Dictionary<string, object>();
            eventParams.Add("HPPercent", (m_currentHP / m_maxHP) * 100);
            Observer.GetInstance().TriggerEvent(EVENT.ON_PLAYER_HURT, eventParams);

            //trigger the camera effect
            ImpulseManager.GetInstance()?.PlayImpulse(CAMERA_EFFECT.DAMAGE_TAKEN);

            //die if 0 hp, otherwise trigger hurt event
            if (m_currentHP <= 0)
            {
                Die();
            }
        }
    }

    private IEnumerator InvincibilityWindow()
    {
        m_isInvuln = true;
        yield return new WaitForSeconds(m_invulnTime);
        m_isInvuln = false;
    }

    private void Die()
    {
        //trigger death event
        Observer.GetInstance().TriggerEvent(EVENT.ON_PLAYER_DEATH);

        //reloads scene
        TransitionManager.GetInstance()?.ChangeScene("PrototypeLevel");

        //disables player input
        m_actions.FindActionMap("Player").Disable();

        #if UNITY_EDITOR
        SceneManager.LoadScene("PrototypeLevel");
        #endif
    }

    #endregion

    #region BOW

    private void ShootArrow()
    {
        if (m_shoot.WasReleasedThisFrame())
        {
            if (m_readyToFire)
            {
                //play sfx
                m_bowAudioSource.clip = m_shootBowSFX;
                m_bowAudioSource.Play();

                //shake screen
                ImpulseManager.GetInstance()?.PlayImpulse(CAMERA_EFFECT.BOW_RECOIL);

                //find a transform ahead of where the player is looking
                Vector3 target = m_playerCamera.position + m_playerCamera.forward * m_bowTargetDistance;

                //attach a rigidbody to the arrow and add the force to it
                Rigidbody arrowBody = m_currentArrow.AddComponent<Rigidbody>();
                arrowBody.collisionDetectionMode = CollisionDetectionMode.Continuous;

                m_currentArrow.transform.LookAt(target);
                m_currentArrow.transform.parent = null;

                //calculate the direction vector to shoot towards center of screen and add the force to the arrow
                Vector3 arrowDirectionVector = (target - m_currentArrow.transform.position).normalized;
                arrowBody.AddForce(arrowDirectionVector * m_arrowForce * m_bowChargeNormalized, ForceMode.Impulse);

                //enable trail renderer
                m_currentArrow.GetComponent<TrailRenderer>().enabled = true;

                //activate arrow hitbox
                BoxCollider arrowCollider = m_currentArrow.GetComponent<BoxCollider>();
                arrowCollider.enabled = true;

                //feed info to the projectile script
                Projectile arrowScript = m_currentArrow.GetComponent<Projectile>();
                arrowScript.SetActive();

                if (!m_instaKill)
                {
                    m_currentArrow.GetComponent<Projectile>().SetDamage(m_arrowDamage * m_bowChargeNormalized);
                }
                else
                {
                    m_currentArrow.GetComponent<Projectile>().SetDamage(m_instaKillDamage);
                }

                //prepare next shot
                m_currentArrow = null;
                m_bowChargeTime = 0;
                m_bowChargeNormalized = 0;
                m_bowAnimator.SetFloat("BowCharge", 0);
                m_bowAnimator.SetTrigger("Shot");
                m_readyToFire = false;
                StartCoroutine(LoadArrow());
            }
            else
            {
                //if released too early, reset charge
                m_bowChargeTime = 0;
                m_bowChargeNormalized = 0;
                m_bowAnimator.SetFloat("BowCharge", 0);
            }
        }
    }

    private IEnumerator LoadArrow()
    {
        //wait for reload time, then instantiate new arrow
        yield return new WaitForSeconds(m_reloadTime);
        m_currentArrow = Instantiate(m_arrowPrefab, m_arrowHolder.position, m_arrowHolder.rotation, m_arrowHolder);
    }

    private void ReadyBow()
    {
        if (m_shoot.IsPressed() && m_currentArrow != null)
        {
            //at the start of the drawing animation, play the sfx
            if (m_bowChargeTime == 0)
            {
                m_bowAudioSource.clip = m_pullStringSFX;
                m_bowAudioSource.Play();
            }

            //every frame while held, add deltatime to charge time and update the normalized charge var
            m_bowChargeTime += Time.deltaTime;
            m_bowChargeNormalized = Mathf.InverseLerp(0, m_bowFullChargeTime, m_bowChargeTime);
            m_bowAnimator.SetFloat("BowCharge", m_bowChargeNormalized);

            //if charged a certain % of the way, player is ready to fire
            if (m_bowChargeTime >= m_bowFullChargeTime / m_readyToShootThreshold)
            {
                m_readyToFire = true;
            }
        }
    }
    #endregion

    #region GRAPPLE

    private void Grapple()
    {
        if (m_playerHasGrapple)
        {
            if (m_hook.WasPressedThisFrame())
            {
                //send a raycast to find a hit target (ADD LAYERMASK TO THE RAYCAST CALL LATER)
                RaycastHit hit;
                if (Physics.SphereCast(m_playerCamera.position, m_hookAimLeeway, m_playerCamera.forward, out hit, m_hookRange, m_grappleMask))
                {
                    //play throw sfx
                    AudioManager.GetInstance()?.PlaySFX(SFX.GRAPPLING_HOOK_THROW);

                    //detect the target to determine whether it is a swing or zip action and store for later
                    if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                    {
                        m_grappleAction += Zip;
                    }
                    else
                    {
                        m_grappleAction += Swing;
                    }

                    //reset/update grappling variables
                    m_grappleInProgress = true;
                    m_drawRopeTimer = 0;
                    m_hookAnchor = hit.point;

                    //set line renderer parameters and vars to ready it for the drawrope function
                    ResetRopeAnimation(); //
                    m_hookLineRenderer.positionCount = m_ropeAnimQuality + 1; //
                    m_currentHookPosition = m_hookStartPoint.position;

                    //instantiate the hook anchor model
                    m_hookHeadInstance = Instantiate(m_hookHead, m_currentHookPosition, Quaternion.identity).transform;
                    m_hookHeadInstance.LookAt(m_hookAnchor);

                    //start rope coroutine
                    m_ropeCoroutine = StartCoroutine(DrawRope());
                }
            }
        }
    }

    private IEnumerator DrawRope()
    {
        //while rope hasn't reached the anchor point and line renderer is still active, draw the rope gradually
        while (m_drawRopeTimer < m_hookDrawSpeed && m_hookLineRenderer.positionCount > 0)
        {
            //increase the timer
            m_drawRopeTimer += Time.deltaTime;

            //lerp for gradual creation of the line
            m_currentHookPosition = Vector3.Lerp(m_hookStartPoint.position, m_hookAnchor, m_drawRopeTimer / m_hookDrawSpeed);

            //animate the rope
            AnimateRope();

            //set the hook head model to the tip of the rope
            m_hookHeadInstance.position = m_currentHookPosition;
            yield return null;
        }

        //swing/zip
        m_grappleAction.Invoke();
        ChangeState(new PlayerStateGrappling(this));

        //play hook hit sfx
        AudioManager.GetInstance()?.PlaySFX(SFX.GRAPPLING_HOOK_LAND, m_hookHeadInstance.position);

        //m_hookLineRenderer.positionCount = 2;
        //m_hookLineRenderer.SetPosition(1, m_currentHookPosition);

        //keep animating the rope
        while (m_hookLineRenderer.positionCount > 0)
        {
            AnimateRope();
            yield return null;
        }
    }

    private void AnimateRope()
    {
        //advance the curve
        float direction = m_ropeAnimTarget - m_ropeAnimValue >= 0 ? 1f : -1f;
        float force = Mathf.Abs(m_ropeAnimTarget - m_ropeAnimValue) * m_ropeAnimRigidity;
        m_ropeAnimCurrentVelocity += (force * direction - m_ropeAnimCurrentVelocity * m_ropeAnimDamper) * Time.deltaTime;
        m_ropeAnimValue += m_ropeAnimCurrentVelocity * Time.deltaTime;

        //determine the up direction of the rope to orient the animation
        Vector3 ropeUp = Quaternion.LookRotation((m_hookAnchor - m_hookStartPoint.position).normalized) * Vector3.up;

        //create the vertices
        for (int i = 0; i < m_ropeAnimQuality + 1; i++)
        {
            float delta = i / (float)m_ropeAnimQuality;
            Vector3 offset = ropeUp * Mathf.Sin(delta * m_ropeAnimWaveCount * Mathf.PI) * m_ropeAnimValue * m_ropeAnimCurve.Evaluate(delta);
            m_hookLineRenderer.SetPosition(i, Vector3.Lerp(m_hookStartPoint.position, m_currentHookPosition, delta) + offset);
        }
    }

    private void ResetRopeAnimation()
    {
        m_ropeAnimCurrentVelocity = m_ropeAnimIntensity;
        m_ropeAnimValue = 0f;
    }

    private void GrappleExitHandling()
    {
        if (m_hook.WasReleasedThisFrame() && m_playerHasGrapple)
        {
            StopGrapple();
        }
    }

    private void StopGrapple()
    {
        if (m_currentState is PlayerStateGrappling)
        {
            ChangeState(new PlayerStateAirborne(this));
        }

        //stop rope coroutine
        if (m_ropeCoroutine != null)
        {
            StopCoroutine(m_ropeCoroutine);
        }

        //if currently hooking, clean up every grapple variable
        if (m_grappleInProgress)
        {
            m_hookLineRenderer.positionCount = 0;
            Destroy(m_joint);
            Destroy(m_hookHeadInstance.gameObject);
            m_collider.material = null;
            m_grappleAction = null;
            m_grappleInProgress = false;
        }
    }

    private void Swing()
    {
        m_body.AddForce((m_hookAnchor - transform.position) * m_grappleKickstartForce, ForceMode.Impulse);

        //store the point of impact, add a spring joint to the player
        m_joint = gameObject.AddComponent<SpringJoint>();
        m_joint.autoConfigureConnectedAnchor = false;
        m_joint.connectedAnchor = m_hookAnchor;

        //configure component params
        float distanceFromPoint = Vector3.Distance(transform.position, m_hookAnchor);
        m_joint.maxDistance = distanceFromPoint * m_jointMinDistance;
        m_joint.minDistance = distanceFromPoint * m_jointMaxDistance;

        m_joint.spring = m_jointSpring;
        m_joint.damper = m_jointDamper;
        m_joint.massScale = m_jointMassScale;
    }

    private void Zip()
    {
        //shoot player towards hook anchor and automatically end the grapple
        m_body.linearVelocity = Vector3.zero;
        m_body.AddForce((m_hookAnchor - transform.position) * m_zipSpeed + Vector3.up * m_zipHopHeight, ForceMode.Impulse);
        StopGrapple();
    }

    private void AcquireGrapple()
    {
        //allows grapple usage and saves it to playerprefs
        m_playerHasGrapple = true;
        PlayerPrefs.SetInt("hasGrapple", 1);
    }
    #endregion

    public void TogglePlayerInputs(Dictionary<string, object> eventParams)
    {
        if ((bool)eventParams["MenuActive"])
        {
            DisableAllInputs();
        }
        else
        {
            EnableAllInputs();
        }
    }

    private void DisableAllInputs()
    {
        m_actions.FindActionMap("Player").Disable();
        Cursor.lockState = CursorLockMode.Confined;
    }

    private void EnableAllInputs()
    {
        m_actions.FindActionMap("Player").Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }
}
