using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Wall jump ability - combines strategy and settings.
    /// </summary>
    [CreateAssetMenu(fileName = "WallJumpAbility", menuName = "Locomotion/Wall Jump Ability")]
    public class WallJumpAbility : LocomotionAbility
    {
        [Header("Wall Jump Settings")]
        [SerializeField] private float _jumpForceX = 8f;
        [SerializeField] private float _jumpForceY = 12f;
        [SerializeField] private float _wallPushTime = 0.2f;
        [SerializeField] private bool _disableControlDuringPush = true;

        public float JumpForceX => _jumpForceX;
        public float JumpForceY => _jumpForceY;
        public float WallPushTime => _wallPushTime;
        public bool DisableControlDuringPush => _disableControlDuringPush;

        private float _timer;
        private bool _controlDisabled;

        protected override void OnInitialize()
        {
            EnterCondition = () => 
                Controller.ApplyGravity && 
                Controller.IsTouchingWall && 
                InputHandler.JumpPressedThisFrame;
                
            ExitCondition = () => Controller.IsGrounded || _timer <= 0;
        }

        public override void OnEnter()
        {
            _timer = _wallPushTime;
            _controlDisabled = _disableControlDuringPush;
            
            Controller.ResetCoyoteTime();
            
            // Get wall normal
            Vector2 wallNormal = Controller.GetWallNormal();
            
            var velocity = Controller.GetVelocity();
            velocity.x = wallNormal.x * _jumpForceX;
            velocity.y = _jumpForceY;
            
            Controller.SetVelocity(velocity);
            Controller.SetFacing(wallNormal.x > 0);
        }

        public override void OnUpdate()
        {
            _timer -= Time.deltaTime;
            
            if (_controlDisabled && _timer > 0)
            {
                // Lock horizontal input during wall push
                var velocity = Controller.GetVelocity();
                velocity.x = Controller.FacingRight ? _jumpForceX : -_jumpForceX;
                Controller.SetVelocity(velocity);
            }
        }
    }
}