using UnityEngine;

public class PlayerStateGrappling : BasePlayerState
{
    private const float m_magnitudeSoftCap = 20f;
    private const float m_velocityTaper = 0.95f;

    public PlayerStateGrappling(Player script) : base(script)
    {
    }

    public override void Move()
    {
        //AIN'T NO MOVEMENT WHILE GRAPPLIN' NO MORE
    }
}
