using UnityEngine;

namespace ZeroSum.Combat
{
    /// <summary>
    /// ScriptableObject untuk single move/attack data.
    /// </summary>
    [CreateAssetMenu(fileName = "NewMove", menuName = "Zero Sum/Move Data")]
    public class MoveDataSO : ScriptableObject
    {
        [Header("Move Info")]
        [Tooltip("Nama move (e.g., 'Jab', 'Hook', 'Uppercut')")]
        public string moveName = "Basic Attack";
        
        [Tooltip("Deskripsi move")]
        [TextArea(2, 4)]
        public string description;
        
        [Header("Combat Stats")]
        [Tooltip("Base damage untuk move ini")]
        [Range(1, 100)]
        public int damage = 10;
        
        [Tooltip("Stagger/hitstun yang diapply ke enemy")]
        [Range(0f, 2f)]
        public float hitstun = 0.3f;
        
        [Header("Hitbox")]
        [Tooltip("Ukuran hitbox (local space)")]
        public Vector3 hitboxSize = new Vector3(1f, 1f, 1f);
        
        [Tooltip("Offset hitbox dari character center")]
        public Vector3 hitboxOffset = new Vector3(0.5f, 0f, 0f);
        
        [Header("Animation")]
        [Tooltip("Nama animation clip (atau hash ID)")]
        public string animationClipName;
        
        [Header("Frame Data (V0.2)")]
        [Tooltip("Frames sebelum hitbox aktif")]
        [Range(0, 60)]
        public int startupFrames = 5;
        
        [Tooltip("Frames hitbox aktif")]
        [Range(1, 30)]
        public int activeFrames = 3;
        
        [Tooltip("Frames recovery setelah attack")]
        [Range(0, 60)]
        public int recoveryFrames = 10;
        
        /// <summary>
        /// Get total duration dalam frames.
        /// </summary>
        public int GetTotalFrames()
        {
            return startupFrames + activeFrames + recoveryFrames;
        }
        
        /// <summary>
        /// Get duration dalam seconds (assuming 60 FPS).
        /// </summary>
        public float GetDurationSeconds()
        {
            return GetTotalFrames() / 60f;
        }
    }
}
