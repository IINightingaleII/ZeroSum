using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ZeroSum.Player;

namespace ZeroSum.Debugging
{
    /// <summary>
    /// Debug UI untuk menampilkan state saat ini.
    /// </summary>
    public class DebugUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private TextMeshProUGUI stateText;
        [SerializeField] private Text legacyStateText; // Fallback jika TMP tidak ada
        
        [Header("Display Settings")]
        [SerializeField] private bool showFPS = true;
        [SerializeField] private bool showVelocity = true;
        [SerializeField] private bool showGroundedStatus = true;
        
        private float deltaTime = 0f;
        
        private void Start()
        {
            // Auto-find player jika belum di-assign
            if (playerController == null)
            {
                playerController = FindObjectOfType<PlayerController>();
            }
        }
        
        private void Update()
        {
            if (playerController == null) return;
            
            // FPS calculation
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            
            // Build debug text
            string debugText = BuildDebugText();
            
            // Display
            if (stateText != null)
            {
                stateText.text = debugText;
            }
            else if (legacyStateText != null)
            {
                legacyStateText.text = debugText;
            }
        }
        
        private string BuildDebugText()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            
            // State
            sb.AppendLine($"<color=cyan>STATE:</color> {playerController.GetCurrentStateName()}");
            
            // Grounded
            if (showGroundedStatus)
            {
                string groundedColor = playerController.IsGrounded ? "green" : "red";
                sb.AppendLine($"<color={groundedColor}>GROUNDED:</color> {playerController.IsGrounded}");
            }
            
            // Velocity
            if (showVelocity)
            {
                sb.AppendLine($"<color=yellow>V-VELOCITY:</color> {playerController.VerticalVelocity:F2}");
            }
            
            // FPS
            if (showFPS)
            {
                float fps = 1.0f / deltaTime;
                sb.AppendLine($"<color=white>FPS:</color> {fps:F0}");
            }
            
            return sb.ToString();
        }
        
        /// <summary>
        /// Setup canvas dan UI elements secara otomatis.
        /// </summary>
        [ContextMenu("Auto Setup Debug Canvas")]
        private void AutoSetupCanvas()
        {
            // Create canvas jika belum ada
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;
            }
            
            // Add CanvasScaler
            if (GetComponent<CanvasScaler>() == null)
            {
                var scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
            }
            
            // Add GraphicRaycaster
            if (GetComponent<GraphicRaycaster>() == null)
            {
                gameObject.AddComponent<GraphicRaycaster>();
            }
            
            UnityEngine.Debug.Log("[DebugUI] Canvas setup complete. Add TextMeshPro text element manually.");
        }
    }
}
