using UnityEngine;
using ZeroSum.Player;

namespace ZeroSum.Debugging
{
    /// <summary>
    /// Draw gizmos berdasarkan current state.
    /// Color-coded untuk visual debugging.
    /// </summary>
    public class StateGizmos : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController playerController;
        
        [Header("Gizmo Settings")]
        [SerializeField] private float gizmoRadius = 0.5f;
        [SerializeField] private Vector3 gizmoOffset = new Vector3(0f, 2f, 0f);
        [SerializeField] private bool showInPlayMode = true;
        [SerializeField] private bool showInEditMode = false;
        
        [Header("State Colors")]
        [SerializeField] private Color idleColor = Color.green;
        [SerializeField] private Color walkColor = Color.blue;
        [SerializeField] private Color sprintColor = Color.cyan;
        [SerializeField] private Color jumpColor = Color.yellow;
        [SerializeField] private Color fallColor = new Color(1f, 0.5f, 0f); // Orange
        [SerializeField] private Color attackColor = Color.red;
        [SerializeField] private Color defaultColor = Color.white;
        
        private void Start()
        {
            if (playerController == null)
            {
                playerController = GetComponent<PlayerController>();
            }
        }
        
        private void OnDrawGizmos()
        {
            if (!showInEditMode && !Application.isPlaying) return;
            if (!showInPlayMode && Application.isPlaying) return;
            
            DrawStateGizmo();
        }
        
        private void OnDrawGizmosSelected()
        {
            DrawStateGizmo();
        }
        
        private void DrawStateGizmo()
        {
            if (playerController == null) return;
            
            // Get current state name
            string stateName = playerController.GetCurrentStateName().ToLower();
            
            // Determine color based on state
            Color gizmoColor = GetStateColor(stateName);
            
            // Draw
            Gizmos.color = gizmoColor;
            Vector3 gizmoPosition = transform.position + gizmoOffset;
            Gizmos.DrawWireSphere(gizmoPosition, gizmoRadius);
            
            // Draw filled sphere dengan alpha
            gizmoColor.a = 0.3f;
            Gizmos.color = gizmoColor;
            Gizmos.DrawSphere(gizmoPosition, gizmoRadius * 0.5f);
            
            // Draw ground check
            DrawGroundCheck();
        }
        
        private Color GetStateColor(string stateName)
        {
            // Check untuk substate keywords
            if (stateName.Contains("attack"))
                return attackColor;
            if (stateName.Contains("sprint"))
                return sprintColor;
            if (stateName.Contains("walk"))
                return walkColor;
            if (stateName.Contains("idle"))
                return idleColor;
            if (stateName.Contains("jump"))
                return jumpColor;
            if (stateName.Contains("fall"))
                return fallColor;
            
            // Check untuk superstate
            if (stateName.Contains("grounded"))
                return idleColor;
            if (stateName.Contains("airborne"))
                return jumpColor;
            
            return defaultColor;
        }
        
        private void DrawGroundCheck()
        {
            if (playerController == null) return;
            
            // Ground indicator
            Color groundColor = playerController.IsGrounded ? Color.green : Color.red;
            Gizmos.color = groundColor;
            
            Vector3 groundPos = transform.position + Vector3.down * 0.1f;
            Gizmos.DrawWireCube(groundPos, new Vector3(0.5f, 0.05f, 0.5f));
        }
    }
}
