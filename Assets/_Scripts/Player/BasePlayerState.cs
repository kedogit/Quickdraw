using UnityEngine;

public abstract class BasePlayerState
{
    protected Player m_playerScript;
    protected Rigidbody m_body;

    public BasePlayerState(Player script)
    {
        m_playerScript = script;
        m_body = script.GetComponent<Rigidbody>();
    }

    public abstract void Move();

    protected virtual void DampenUpwardsMomentum()
    {
        //if player's upward velocity exceeds jump force, dampen it
        if (m_body.linearVelocity.y > m_playerScript.JumpForce)
        {
            Vector3 linearVelocity = m_body.linearVelocity;
            linearVelocity.y *= m_playerScript.AirDrag;
            m_body.linearVelocity = linearVelocity;
        }
    }

    protected virtual void AddJumpKickstart(float currentMagnitude, Vector2 moveVector)
    {
        //if player is not moving, add a little bit of force in the input direction
        if (currentMagnitude <= m_playerScript.JumpKickstartThreshold)
        {
            m_body.AddForce(moveVector * m_playerScript.JumpKickstart, ForceMode.Impulse);
        }
    }

    protected virtual Vector3 GetPlanarSpeedVector()
    {
        //fetches the planar movement vector of the player
        Vector3 currentVectorPlanar = m_body.linearVelocity;
        currentVectorPlanar.y = 0;

        return currentVectorPlanar;
    }

    protected virtual Vector3 GetPlanarInputVector()
    {
        //fetches the planar input vector of the player
        Vector3 moveVectorPlanar = m_playerScript.MoveVector;
        moveVectorPlanar.y = 0;

        return moveVectorPlanar;
    }
}
