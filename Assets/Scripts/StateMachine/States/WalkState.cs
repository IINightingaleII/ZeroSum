using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SubState (Grounded): Karakter berjalan dengan akselerasi lambat.
    /// </summary>
    public class WalkState : BaseState
    {
        public WalkState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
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
            
            // Apply walk movement dengan SmoothDamp
            stateMachine.Controller.ApplyWalkMovement();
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
            
            // Check untuk sprint
            if (controller.IsSprinting)
            {
                SwitchState(factory.Sprint());
                return;
            }
        }
    }
}
