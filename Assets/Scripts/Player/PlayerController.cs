using UnityEngine;
using UnityEngine.InputSystem;
using ZeroSum.StateMachine;
using ZeroSum.Combat;

namespace ZeroSum.Player
{
    /// <summary>
    /// Main player controller MonoBehaviour.
    /// Bridge antara Unity systems (Input, Physics) dan State Machine logic.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 10f;
        [SerializeField] private float walkAcceleration = 10f;
        [SerializeField] private float sprintAcceleration = 15f;
        [SerializeField] private float walkSmoothTime = 0.1f;
        [SerializeField] private float sprintSmoothTime = 0.15f;
        [SerializeField] private float airControlMultiplier = 0.5f;
        
        [Header("Jump Settings")]
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedGravity = -2f;
        [SerializeField] private float fallMultiplier = 2f;
        
        [Header("Ground Check")]
        [SerializeField] private float groundCheckDistance = 0.2f;
        [SerializeField] private LayerMask groundMask = ~0;
        
        [Header("Combat")]
        [SerializeField] private CombatStyleSO combatStyle;
        
        [Header("Input Actions")]
        [SerializeField] private InputActionAsset inputActions;
        
        #endregion
        
        #region Private Fields
        
        // Components
        private CharacterController characterController;
        private PlayerStateMachine stateMachine;
        
        // Input
        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private InputAction attackAction;
        
        // Movement
        private Vector2 moveInput;
        private Vector3 currentVelocity;
        private Vector3 horizontalVelocity;
        private Vector3 smoothVelocity;
        private float verticalVelocity;
        
        // State flags
        private bool jumpTriggered;
        private bool attackTriggered;
        private bool isSprintHeld;
        
        #endregion
        
        #region Properties
        
        public bool IsGrounded => characterController != null && characterController.isGrounded;
        public bool IsMoving => moveInput.sqrMagnitude > 0.01f;
        public bool IsSprinting => isSprintHeld && IsMoving;
        public bool JumpTriggered => jumpTriggered;
        public bool AttackTriggered => attackTriggered;
        public float VerticalVelocity => verticalVelocity;
        public CombatStyleSO CombatStyle => combatStyle;
        public PlayerStateMachine StateMachine => stateMachine;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            stateMachine = new PlayerStateMachine(this);
            
            SetupInput();
        }
        
        private void OnEnable()
        {
            EnableInput();
        }
        
        private void OnDisable()
        {
            DisableInput();
        }
        
        private void Start()
        {
            stateMachine.Initialize();
        }
        
        private void Update()
        {
            ReadInput();
            stateMachine.LogicUpdate();
            
            // Reset one-shot triggers setelah state machine process
            ResetTriggers();
        }
        
        private void FixedUpdate()
        {
            stateMachine.PhysicsUpdate();
            ApplyMovement();
        }
        
        #endregion
        
        #region Input Setup
        
        private void SetupInput()
        {
            if (inputActions == null)
            {
                Debug.LogWarning("[PlayerController] InputActionAsset belum di-assign!");
                return;
            }
            
            var playerMap = inputActions.FindActionMap("Player");
            if (playerMap == null)
            {
                Debug.LogError("[PlayerController] Action Map 'Player' tidak ditemukan!");
                return;
            }
            
            moveAction = playerMap.FindAction("Move");
            jumpAction = playerMap.FindAction("Jump");
            sprintAction = playerMap.FindAction("Sprint");
            attackAction = playerMap.FindAction("Attack");
        }
        
        private void EnableInput()
        {
            if (inputActions != null)
            {
                inputActions.Enable();
            }
            
            // Subscribe to discrete events
            if (jumpAction != null)
                jumpAction.performed += OnJumpPerformed;
            
            if (attackAction != null)
                attackAction.performed += OnAttackPerformed;
        }
        
        private void DisableInput()
        {
            if (inputActions != null)
            {
                inputActions.Disable();
            }
            
            // Unsubscribe
            if (jumpAction != null)
                jumpAction.performed -= OnJumpPerformed;
            
            if (attackAction != null)
                attackAction.performed -= OnAttackPerformed;
        }
        
        private void ReadInput()
        {
            // Polling untuk continuous input
            if (moveAction != null)
                moveInput = moveAction.ReadValue<Vector2>();
            
            if (sprintAction != null)
                isSprintHeld = sprintAction.IsPressed();
        }
        
        private void ResetTriggers()
        {
            jumpTriggered = false;
            attackTriggered = false;
        }
        
        // Event callbacks untuk discrete actions
        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpTriggered = true;
        }
        
        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            attackTriggered = true;
        }
        
        #endregion
        
        #region Movement Methods (Called by States)
        
        /// <summary>
        /// Stop horizontal movement.
        /// </summary>
        public void StopMovement()
        {
            horizontalVelocity = Vector3.zero;
            smoothVelocity = Vector3.zero;
        }
        
        /// <summary>
        /// Apply walk movement dengan SmoothDamp.
        /// </summary>
        public void ApplyWalkMovement()
        {
            Vector3 targetVelocity = GetMoveDirection() * walkSpeed;
            horizontalVelocity = Vector3.SmoothDamp(
                horizontalVelocity, 
                targetVelocity, 
                ref smoothVelocity, 
                walkSmoothTime
            );
        }
        
        /// <summary>
        /// Apply sprint movement dengan SmoothDamp.
        /// </summary>
        public void ApplySprintMovement()
        {
            Vector3 targetVelocity = GetMoveDirection() * sprintSpeed;
            horizontalVelocity = Vector3.SmoothDamp(
                horizontalVelocity, 
                targetVelocity, 
                ref smoothVelocity, 
                sprintSmoothTime
            );
        }
        
        /// <summary>
        /// Apply limited air movement.
        /// </summary>
        public void ApplyAirMovement()
        {
            Vector3 targetVelocity = GetMoveDirection() * walkSpeed * airControlMultiplier;
            horizontalVelocity = Vector3.SmoothDamp(
                horizontalVelocity, 
                targetVelocity, 
                ref smoothVelocity, 
                walkSmoothTime * 2f // Slower response in air
            );
        }
        
        /// <summary>
        /// Get movement direction berdasarkan input dan camera.
        /// </summary>
        private Vector3 GetMoveDirection()
        {
            // Untuk side-scroller, hanya gunakan X axis
            // Untuk 3D, perlu transform direction berdasarkan camera
            return new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        }
        
        #endregion
        
        #region Jump & Gravity Methods
        
        /// <summary>
        /// Perform jump dengan initial velocity.
        /// </summary>
        public void PerformJump()
        {
            // Calculate velocity untuk mencapai jumpHeight
            // v = sqrt(2 * g * h)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        /// <summary>
        /// Apply gravity saat di udara.
        /// </summary>
        public void ApplyGravity()
        {
            // Apply fall multiplier untuk responsiveness
            float gravityMultiplier = verticalVelocity < 0 ? fallMultiplier : 1f;
            verticalVelocity += gravity * gravityMultiplier * Time.fixedDeltaTime;
        }
        
        /// <summary>
        /// Apply minimal gravity saat grounded.
        /// </summary>
        public void ApplyGroundedGravity()
        {
            if (IsGrounded && verticalVelocity < 0)
            {
                verticalVelocity = groundedGravity;
            }
        }
        
        #endregion
        
        #region Final Movement Application
        
        /// <summary>
        /// Apply final combined velocity ke CharacterController.
        /// </summary>
        private void ApplyMovement()
        {
            currentVelocity = horizontalVelocity + Vector3.up * verticalVelocity;
            characterController.Move(currentVelocity * Time.fixedDeltaTime);
            
            // Rotate character ke arah movement (untuk 3D)
            if (horizontalVelocity.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(horizontalVelocity);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.fixedDeltaTime);
            }
        }
        
        #endregion
        
        #region Debug
        
        /// <summary>
        /// Get current state name untuk debug UI.
        /// </summary>
        public string GetCurrentStateName()
        {
            return stateMachine?.GetCurrentStateName() ?? "Not Initialized";
        }
        
        private void OnDrawGizmosSelected()
        {
            // Skip if not initialized
            if (characterController == null) return;
            
            // Ground check visualization
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Vector3 groundCheckPos = transform.position + Vector3.down * groundCheckDistance;
            Gizmos.DrawWireSphere(groundCheckPos, 0.1f);
        }
        
        #endregion
    }
}
