using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SuperState: Menangani logic saat karakter di udara.
    /// Termasuk gravity application dan air control.
    /// SubStates: Jump, Fall
    /// </summary>
    public class AirborneState : BaseState
    {
        public AirborneState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = true;
        }
        
        public override void Enter()
        {
            InitializeSubState();
        }
        
        public override void Exit()
        {
            // Reset vertical velocity saat landing
        }
        
        public override void LogicUpdate()
        {
            base.LogicUpdate();
            CheckTransitions();
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            
            // Apply gravity
            stateMachine.Controller.ApplyGravity();
            
            // Air control (limited movement saat di udara)
            stateMachine.Controller.ApplyAirMovement();
        }
        
        public override void InitializeSubState()
        {
            var controller = stateMachine.Controller;
            
            // Jika baru jump, set Jump state
            if (controller.JumpTriggered)
            {
                SetSubState(factory.Jump());
            }
            else
            {
                // Jika jatuh (dari edge misalnya)
                SetSubState(factory.Fall());
            }
        }
        
        private void CheckTransitions()
        {
            var controller = stateMachine.Controller;
            
            // Check untuk landing
            if (controller.IsGrounded && controller.VerticalVelocity <= 0)
            {
                SwitchState(factory.Grounded());
                return;
            }
        }
    }
}
