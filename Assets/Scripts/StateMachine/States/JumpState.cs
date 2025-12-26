using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SubState (Airborne): Initial jump dengan velocity.
    /// Transisi ke Fall setelah apex (velocity negatif).
    /// </summary>
    public class JumpState : BaseState
    {
        private bool hasAppliedJumpForce = false;
        
        public JumpState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = false;
        }
        
        public override void Enter()
        {
            hasAppliedJumpForce = false;
            
            // Apply initial jump velocity
            stateMachine.Controller.PerformJump();
            hasAppliedJumpForce = true;
        }
        
        public override void Exit()
        {
            hasAppliedJumpForce = false;
        }
        
        public override void HandleInput()
        {
            base.HandleInput();
        }
        
        public override void LogicUpdate()
        {
            base.LogicUpdate();
            CheckTransitions();
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
        }
        
        private void CheckTransitions()
        {
            var controller = stateMachine.Controller;
            
            // Transisi ke Fall saat mencapai apex (velocity negatif)
            if (hasAppliedJumpForce && controller.VerticalVelocity <= 0)
            {
                SwitchState(factory.Fall());
                return;
            }
        }
    }
}
