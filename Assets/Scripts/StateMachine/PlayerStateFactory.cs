using System.Collections.Generic;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// Factory pattern untuk instantiate dan cache state objects.
    /// Menghindari garbage collection dengan caching.
    /// </summary>
    public class PlayerStateFactory
    {
        private PlayerStateMachine stateMachine;
        private Dictionary<string, BaseState> stateCache;
        
        public PlayerStateFactory(PlayerStateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
            this.stateCache = new Dictionary<string, BaseState>();
        }
        
        #region SuperStates
        
        public BaseState Grounded()
        {
            return GetOrCreateState<GroundedState>("Grounded");
        }
        
        public BaseState Airborne()
        {
            return GetOrCreateState<AirborneState>("Airborne");
        }
        
        #endregion
        
        #region SubStates - Grounded
        
        public BaseState Idle()
        {
            return GetOrCreateState<IdleState>("Idle");
        }
        
        public BaseState Walk()
        {
            return GetOrCreateState<WalkState>("Walk");
        }
        
        public BaseState Sprint()
        {
            return GetOrCreateState<SprintState>("Sprint");
        }
        
        #endregion
        
        #region SubStates - Airborne
        
        public BaseState Jump()
        {
            return GetOrCreateState<JumpState>("Jump");
        }
        
        public BaseState Fall()
        {
            return GetOrCreateState<FallState>("Fall");
        }
        
        #endregion
        
        #region Action States
        
        public BaseState Attack()
        {
            return GetOrCreateState<AttackState>("Attack");
        }
        
        #endregion
        
        #region Cache Helper
        
        private T GetOrCreateState<T>(string key) where T : BaseState
        {
            if (!stateCache.ContainsKey(key))
            {
                // Create new state instance
                var state = (T)System.Activator.CreateInstance(typeof(T), stateMachine, this);
                stateCache[key] = state;
            }
            return (T)stateCache[key];
        }
        
        #endregion
    }
}
