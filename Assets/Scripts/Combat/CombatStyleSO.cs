using System.Collections.Generic;
using UnityEngine;

namespace ZeroSum.Combat
{
    /// <summary>
    /// ScriptableObject untuk mendefinisikan combat style.
    /// Berisi daftar moves dan modifier.
    /// </summary>
    [CreateAssetMenu(fileName = "NewCombatStyle", menuName = "Zero Sum/Combat Style")]
    public class CombatStyleSO : ScriptableObject
    {
        [Header("Style Info")]
        [Tooltip("Nama style (e.g., 'Street Brawler', 'Martial Artist')")]
        public string styleName = "Default";
        
        [Header("Moveset")]
        [Tooltip("List of moves dalam combo sequence")]
        public List<MoveDataSO> moveset = new List<MoveDataSO>();
        
        [Header("Modifiers")]
        [Tooltip("Speed modifier untuk style ini (1.0 = normal)")]
        [Range(0.5f, 2.0f)]
        public float baseSpeedModifier = 1f;
        
        [Tooltip("Damage modifier untuk style ini")]
        [Range(0.5f, 2.0f)]
        public float baseDamageModifier = 1f;
        
        /// <summary>
        /// Get move pada combo index tertentu.
        /// </summary>
        public MoveDataSO GetMove(int comboIndex)
        {
            if (moveset == null || moveset.Count == 0)
                return null;
                
            return moveset[comboIndex % moveset.Count];
        }
        
        /// <summary>
        /// Get total combo count.
        /// </summary>
        public int GetComboCount()
        {
            return moveset?.Count ?? 0;
        }
    }
}
