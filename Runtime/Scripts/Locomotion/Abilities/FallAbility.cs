using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Fall ability - combines strategy and settings.
    /// Activates when not grounded and falling.
    /// </summary>
    [CreateAssetMenu(fileName = "FallAbility", menuName = "Locomotion/Fall Ability")]
    public class FallAbility : LocomotionAbility
    {
        [Header("Fall Settings")]
        [SerializeField] private float _fallSpeed = 15f;
        [SerializeField] private float _horizontalControl = 80f;
        [SerializeField] private float _maxFallSpeed = 20f;

        public float FallSpeed => _fallSpeed;
        public float HorizontalControl => _horizontalControl;
        public float MaxFallSpeed => _maxFallSpeed;

        protected override void OnInitialize()
        {
            EnterCondition = () => 
                Controller.ApplyGravity && 
                !Controller.IsGrounded && 
                !Controller.IsActive<JumpAbility>();
                
            ExitCondition = () => Controller.IsGrounded;
        }

        public override void OnUpdate()
        {
            var velocity = Controller.GetVelocity();
            var dt = Time.deltaTime;
            var input = InputHandler.MovementInput;

            // Horizontal air control
            float targetX = input.x * _horizontalControl * dt;
            velocity.x = Mathf.MoveTowards(velocity.x, targetX, _horizontalControl * dt);

            // Fall speed with acceleration
            velocity.y = Mathf.MoveTowards(velocity.y, -_maxFallSpeed, _fallSpeed * dt);

            Controller.SetVelocity(velocity);
        }
    }
}