namespace ZeroSum.StateMachine
{
    /// <summary>
    /// Interface dasar untuk semua state dalam Hierarchical State Machine.
    /// Logic terpisah dari MonoBehaviour untuk performa dan testability.
    /// </summary>
    public interface IState
    {
        /// <summary>
        /// Dipanggil saat state pertama kali dimasuki.
        /// </summary>
        void Enter();

        /// <summary>
        /// Dipanggil saat keluar dari state.
        /// </summary>
        void Exit();

        /// <summary>
        /// Logic update per frame (dipanggil dari Update).
        /// </summary>
        void LogicUpdate();

        /// <summary>
        /// Physics update (dipanggil dari FixedUpdate).
        /// </summary>
        void PhysicsUpdate();

        /// <summary>
        /// Handle input processing.
        /// </summary>
        void HandleInput();

        /// <summary>
        /// Check dan set sub-state yang sesuai.
        /// </summary>
        void InitializeSubState();
    }
}
