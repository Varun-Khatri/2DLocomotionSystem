using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Idle ability - combines strategy and settings.
    /// Activates when no movement input and character is grounded.
    /// </summary>
    [CreateAssetMenu(fileName = "IdleAbility", menuName = "Locomotion/Idle Ability")]
    public class IdleAbility : LocomotionAbility
    {
        [Header("Movement")]
        [Tooltip("Deceleration rate when stopping")]
        [SerializeField] private float _deceleration = 60f;

        public float Deceleration => _deceleration;

        protected override void OnInitialize()
        {
            EnterCondition = () => Controller.ApplyGravity 
                ? Controller.IsGrounded && InputHandler.MovementInput.x == 0
                : InputHandler.MovementInput == Vector2.zero;
                
            ExitCondition = () => Controller.ApplyGravity 
                ? InputHandler.MovementInput.x != 0
                : InputHandler.MovementInput != Vector2.zero;
        }

        public override void OnEnter()
        {
            Controller.ResetCoyoteTime();
        }

        public override void OnUpdate()
        {
            // Apply deceleration to velocity
            var velocity = Controller.GetVelocity();
            var dt = Time.deltaTime;
            
            if (Controller.ApplyGravity)
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0, _deceleration * dt);
            }
            else
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0, _deceleration * dt);
                velocity.y = Mathf.MoveTowards(velocity.y, 0, _deceleration * dt);
            }
            
            Controller.SetVelocity(velocity);
        }
    }
}