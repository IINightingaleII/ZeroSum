namespace ZeroSum.StateMachine
{
    /// <summary>
    /// Abstract base class untuk semua state.
    /// Menyediakan common functionality dan reference ke PlayerController.
    /// </summary>
    public abstract class BaseState : IState
    {
        protected PlayerStateMachine stateMachine;
        protected PlayerStateFactory factory;
        
        // Hierarchical state references
        protected BaseState currentSuperState;
        protected BaseState currentSubState;
        
        // State flags
        protected bool isRootState = false;
        
        public BaseState(PlayerStateMachine stateMachine, PlayerStateFactory factory)
        {
            this.stateMachine = stateMachine;
            this.factory = factory;
        }
        
        #region IState Implementation
        
        public abstract void Enter();
        
        public abstract void Exit();
        
        public virtual void LogicUpdate()
        {
            // Propagate ke substate
            currentSubState?.LogicUpdate();
        }
        
        public virtual void PhysicsUpdate()
        {
            // Propagate ke substate
            currentSubState?.PhysicsUpdate();
        }
        
        public virtual void HandleInput()
        {
            // Propagate ke substate
            currentSubState?.HandleInput();
        }
        
        public virtual void InitializeSubState() { }
        
        #endregion
        
        #region State Transition Methods
        
        /// <summary>
        /// Set substate untuk hierarchical state.
        /// </summary>
        protected void SetSubState(BaseState newSubState)
        {
            currentSubState?.Exit();
            currentSubState = newSubState;
            newSubState.SetSuperState(this);
            newSubState.Enter();
        }
        
        /// <summary>
        /// Set reference ke parent state.
        /// </summary>
        protected void SetSuperState(BaseState newSuperState)
        {
            currentSuperState = newSuperState;
        }
        
        /// <summary>
        /// Switch ke state baru pada level yang sama.
        /// </summary>
        protected void SwitchState(BaseState newState)
        {
            // Exit current state
            Exit();
            
            // Enter new state
            newState.Enter();
            
            if (isRootState)
            {
                // Kalau root state, update state machine
                stateMachine.SetCurrentState(newState);
            }
            else if (currentSuperState != null)
            {
                // Kalau substate, update parent's substate
                currentSuperState.SetSubState(newState);
            }
        }
        
        #endregion
        
        #region Utility Methods
        
        /// <summary>
        /// Get nama state untuk debugging.
        /// </summary>
        public virtual string GetStateName()
        {
            return GetType().Name.Replace("State", "");
        }
        
        /// <summary>
        /// Get full hierarchical state name.
        /// </summary>
        public string GetFullStateName()
        {
            string name = GetStateName();
            if (currentSubState != null)
            {
                name += " > " + currentSubState.GetFullStateName();
            }
            return name;
        }
        
        #endregion
    }
}
