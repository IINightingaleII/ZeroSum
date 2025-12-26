using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SuperState: Menangani logic saat karakter di tanah.
    /// SubStates: Idle, Walk, Sprint
    /// </summary>
    public class GroundedState : BaseState
    {
        public GroundedState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = true;
        }
        
        public override void Enter()
        {
            // Initialize appropriate substate
            InitializeSubState();
        }
        
        public override void Exit()
        {
            // Cleanup jika diperlukan
        }
        
        public override void LogicUpdate()
        {
            base.LogicUpdate();
            CheckTransitions();
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            
            // Apply gravity kecil untuk menjaga grounded
            stateMachine.Controller.ApplyGroundedGravity();
        }
        
        public override void InitializeSubState()
        {
            // Default substate adalah Idle
            var controller = stateMachine.Controller;
            
            if (controller.IsMoving)
            {
                if (controller.IsSprinting)
                {
                    SetSubState(factory.Sprint());
                }
                else
                {
                    SetSubState(factory.Walk());
                }
            }
            else
            {
                SetSubState(factory.Idle());
            }
        }
        
        private void CheckTransitions()
        {
            var controller = stateMachine.Controller;
            
            // Check untuk jump
            if (controller.JumpTriggered && controller.IsGrounded)
            {
                // Switch ke Airborne > Jump
                SwitchState(factory.Airborne());
                return;
            }
            
            // Check jika tidak grounded lagi (jatuh dari edge)
            if (!controller.IsGrounded)
            {
                SwitchState(factory.Airborne());
                return;
            }
        }
    }
}
