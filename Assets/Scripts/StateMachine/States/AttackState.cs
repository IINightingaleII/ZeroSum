using UnityEngine;
using ZeroSum.Combat;

namespace ZeroSum.StateMachine
{
    /// <summary>
    /// Action State: Basic attack.
    /// Bisa dipanggil dari Grounded substates.
    /// Supports chain combo: Light 1 -> Light 2 -> Light 3 -> Reset
    /// </summary>
    public class AttackState : BaseState
    {
        private int currentComboIndex = 0;
        private float attackTimer = 0f;
        private float comboWindowTimer = 0f;
        private bool canChain = false;
        private bool chainRequested = false;
        
        // Attack timing (akan diambil dari MoveDataSO di V0.2)
        private const float ATTACK_DURATION = 0.4f;
        private const float COMBO_WINDOW = 0.3f;
        private const int MAX_COMBO = 3;
        
        public AttackState(PlayerStateMachine stateMachine, PlayerStateFactory factory) 
            : base(stateMachine, factory)
        {
            isRootState = false;
        }
        
        public override void Enter()
        {
            // Reset state
            canChain = false;
            chainRequested = false;
            attackTimer = 0f;
            comboWindowTimer = 0f;
            
            // Trigger attack
            PerformAttack();
        }
        
        public override void Exit()
        {
            // Reset combo jika exit tanpa chain
            if (!chainRequested)
            {
                currentComboIndex = 0;
            }
        }
        
        public override void HandleInput()
        {
            base.HandleInput();
            
            // Check untuk chain input saat window terbuka
            if (canChain && stateMachine.Controller.AttackTriggered)
            {
                chainRequested = true;
            }
        }
        
        public override void LogicUpdate()
        {
            base.LogicUpdate();
            
            attackTimer += Time.deltaTime;
            
            // Buka combo window di akhir attack
            if (!canChain && attackTimer >= ATTACK_DURATION * 0.7f)
            {
                canChain = true;
            }
            
            CheckTransitions();
        }
        
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            
            // Stop movement saat attack
            stateMachine.Controller.StopMovement();
        }
        
        private void PerformAttack()
        {
            var controller = stateMachine.Controller;
            var combatStyle = controller.CombatStyle;
            
            if (combatStyle != null && combatStyle.moveset != null && combatStyle.moveset.Count > 0)
            {
                // Get current combo move
                int moveIndex = currentComboIndex % combatStyle.moveset.Count;
                var move = combatStyle.moveset[moveIndex];
                
                // Log attack untuk debug
                Debug.Log($"[Attack] {combatStyle.styleName}: {move.moveName} (Combo {currentComboIndex + 1}/{MAX_COMBO}) - Damage: {move.damage}");
                
                // TODO: Trigger animation, spawn hitbox, etc.
            }
            else
            {
                Debug.Log($"[Attack] Basic Attack (Combo {currentComboIndex + 1}/{MAX_COMBO})");
            }
        }
        
        private void CheckTransitions()
        {
            // Attack selesai
            if (attackTimer >= ATTACK_DURATION)
            {
                // Check untuk chain
                if (chainRequested && currentComboIndex < MAX_COMBO - 1)
                {
                    // Continue combo
                    currentComboIndex++;
                    
                    // Reset untuk attack berikutnya
                    attackTimer = 0f;
                    canChain = false;
                    chainRequested = false;
                    
                    PerformAttack();
                }
                else
                {
                    // Combo window
                    comboWindowTimer += Time.deltaTime;
                    
                    if (comboWindowTimer >= COMBO_WINDOW)
                    {
                        // Reset combo dan kembali ke Idle
                        currentComboIndex = 0;
                        SwitchState(factory.Idle());
                        return;
                    }
                    
                    // Masih dalam combo window, check input
                    if (stateMachine.Controller.AttackTriggered)
                    {
                        if (currentComboIndex < MAX_COMBO - 1)
                        {
                            currentComboIndex++;
                        }
                        else
                        {
                            currentComboIndex = 0; // Reset setelah max combo
                        }
                        
                        attackTimer = 0f;
                        canChain = false;
                        chainRequested = false;
                        comboWindowTimer = 0f;
                        
                        PerformAttack();
                    }
                }
            }
        }
    }
}
