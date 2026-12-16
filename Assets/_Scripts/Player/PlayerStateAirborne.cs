using UnityEngine;

public class PlayerStateAirborne : BasePlayerState
{
    private float m_airRotationSpeed;
    private const float m_rayDistance = 2.2f;

    public PlayerStateAirborne(Player script) : base(script)
    {
        m_airRotationSpeed = m_playerScript.AirRotationSpeed;
    }

    public override void Move()
    {
        DampenUpwardsMomentum();

        if (Physics.Raycast(m_playerScript.transform.position, Vector3.down, m_rayDistance, m_playerScript.GroundLayer))
        {
            m_playerScript.ChangeState(new PlayerStateGrounded(m_playerScript));
        }

        //fetches the planar movement vector of the player
        Vector3 currentVectorPlanar = GetPlanarSpeedVector();

        //fetches the planar input vector of the player
        Vector3 moveVectorPlanar = GetPlanarInputVector();

        AddJumpKickstart(currentVectorPlanar.magnitude, moveVectorPlanar);

        //rotates the player's current movement towards the input without changing the magnitude
        currentVectorPlanar = Vector3.RotateTowards(currentVectorPlanar, moveVectorPlanar, m_airRotationSpeed * Time.deltaTime, 0f);

        //applies the rotation to the rigidbody
        currentVectorPlanar.y = m_body.linearVelocity.y;
        m_body.linearVelocity = currentVectorPlanar;
    }
}
