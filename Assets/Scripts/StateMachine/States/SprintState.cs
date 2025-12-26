using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SubState (Grounded): Karakter berlari dengan akselerasi tinggi.
    /// Turn rate lebih lambat dibanding walk.
    /// </summary>
    public class SprintState : BaseState
    {
        public SprintState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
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
            CheckTransitions();
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            
            // Apply sprint movement
            stateMachine.Controller.ApplySprintMovement();
        }
        
        private void CheckTransitions()
        {
            var controller = stateMachine.Controller;
            
            // Check untuk attack
            if (controller.AttackTriggered)
            {
                SwitchState(factory.Attack());
                return;
            }
            
            // Check untuk idle (no input)
            if (!controller.IsMoving)
            {
                SwitchState(factory.Idle());
                return;
            }
            
            // Check untuk walk (sprint released)
            if (!controller.IsSprinting)
            {
                SwitchState(factory.Walk());
                return;
            }
        }
    }
}
