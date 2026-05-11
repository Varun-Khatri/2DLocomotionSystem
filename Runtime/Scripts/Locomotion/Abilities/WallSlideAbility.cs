using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Wall slide ability - combines strategy and settings.
    /// </summary>
    [CreateAssetMenu(fileName = "WallSlideAbility", menuName = "Locomotion/Wall Slide Ability")]
    public class WallSlideAbility : LocomotionAbility
    {
        [Header("Wall Slide Settings")]
        [SerializeField] private float _slideSpeed = 3f;
        [SerializeField] private float _maxFallSpeed = 5f;

        public float SlideSpeed => _slideSpeed;
        public float MaxFallSpeed => _maxFallSpeed;

        protected override void OnInitialize()
        {
            EnterCondition = () => 
                Controller.ApplyGravity && 
                Controller.IsTouchingWall && 
                !Controller.IsGrounded && 
                Controller.GetVelocity().y < 0;
                
            ExitCondition = () => !Controller.IsTouchingWall || Controller.IsGrounded;
        }

        public override void OnUpdate()
        {
            var velocity = Controller.GetVelocity();
            
            // Controlled descent speed
            velocity.y = Mathf.MoveTowards(velocity.y, -_maxFallSpeed, _slideSpeed * Time.deltaTime);
            
            Controller.SetVelocity(velocity);
        }
    }
}