using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SubState (Airborne): Jatuh dengan gravity.
    /// Allow limited air control.
    /// </summary>
    public class FallState : BaseState
    {
        public FallState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = false;
        }
        
        public override void Enter()
        {
        }
        
        public override void Exit()
        {
        }
        
        public override void HandleInput()
        {
            base.HandleInput();
        }
        
        public override void LogicUpdate()
        {
            base.LogicUpdate();
            // Transitions handled by AirborneState (landing check)
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            // Gravity handled by AirborneState
        }
    }
}
