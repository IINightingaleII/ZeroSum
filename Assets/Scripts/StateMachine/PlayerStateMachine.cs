using UnityEngine;
using ZeroSum.Player;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// State Machine brain class.
    /// Mengatur current state dan propagasi update methods.
    /// </summary>
    public class PlayerStateMachine
    {
        private BaseState currentState;
        private PlayerStateFactory stateFactory;
        
        // Reference ke controller
        private PlayerController controller;
        
        public BaseState CurrentState => currentState;
        public PlayerController Controller => controller;
        
        public PlayerStateMachine(PlayerController controller)
        {
            this.controller = controller;
            this.stateFactory = new PlayerStateFactory(this);
        }
        
        /// <summary>
        /// Initialize state machine dengan default state.
        /// </summary>
        public void Initialize()
        {
            // Start di Grounded state (yang akan set Idle sebagai substate)
            currentState = stateFactory.Grounded();
            currentState.Enter();
        }
        
        /// <summary>
        /// Set current state (dipanggil dari BaseState saat root state switch).
        /// </summary>
        public void SetCurrentState(BaseState newState)
        {
            currentState = newState;
        }
        
        /// <summary>
        /// Dipanggil setiap Update frame.
        /// </summary>
        public void LogicUpdate()
        {
            currentState?.HandleInput();
            currentState?.LogicUpdate();
        }
        
        /// <summary>
        /// Dipanggil setiap FixedUpdate frame.
        /// </summary>
        public void PhysicsUpdate()
        {
            currentState?.PhysicsUpdate();
        }
        
        /// <summary>
        /// Get factory untuk state creation.
        /// </summary>
        public PlayerStateFactory GetFactory()
        {
            return stateFactory;
        }
        
        /// <summary>
        /// Get current state name untuk debugging.
        /// </summary>
        public string GetCurrentStateName()
        {
            return currentState?.GetFullStateName() ?? "None";
        }
    }
}
