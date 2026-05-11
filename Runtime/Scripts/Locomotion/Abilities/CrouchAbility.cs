using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Crouch ability - combines strategy and settings.
    /// </summary>
    [CreateAssetMenu(fileName = "CrouchAbility", menuName = "Locomotion/Crouch Ability")]
    public class CrouchAbility : LocomotionAbility
    {
        [Header("Crouch Settings")]
        [SerializeField] private float _crouchSpeed = 4f;
        [SerializeField] private float _deceleration = 80f;

        public float CrouchSpeed => _crouchSpeed;
        public float Deceleration => _deceleration;

        protected override void OnInitialize()
        {
            EnterCondition = () => 
                Controller.ApplyGravity && 
                Controller.IsGrounded && 
                InputHandler.CrouchHeld;
                
            ExitCondition = () => !InputHandler.CrouchHeld;
        }

        public override void OnUpdate()
        {
            var input = InputHandler.MovementInput;
            var velocity = Controller.GetVelocity();
            var dt = Time.deltaTime;
            
            // Horizontal movement while crouching
            if (input.x != 0)
            {
                velocity.x = Mathf.MoveTowards(velocity.x, input.x * _crouchSpeed, _deceleration * dt);
            }
            else
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0, _deceleration * dt);
            }
            
            Controller.SetVelocity(velocity);
        }
    }
}