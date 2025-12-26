using UnityEngine;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// SubState (Grounded): Karakter diam tidak bergerak.
    /// </summary>
    public class IdleState : BaseState
    {
        public IdleState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = false;
        }
        
        public override void Enter()
        {
            // Stop movement velocity
            stateMachine.Controller.StopMovement();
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
            
            // Check untuk movement
            if (controller.IsMoving)
            {
                if (controller.IsSprinting)
                {
                    SwitchState(factory.Sprint());
                }
                else
                {
                    SwitchState(factory.Walk());
                }
                return;
            }
        }
    }
}
