using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Wall climb ability - combines strategy and settings.
    /// </summary>
    [CreateAssetMenu(fileName = "WallClimbAbility", menuName = "Locomotion/Wall Climb Ability")]
    public class WallClimbAbility : LocomotionAbility
    {
        [Header("Wall Climb Settings")]
        [SerializeField] private float _climbSpeed = 5f;
        [SerializeField] private float _descentSpeed = 3f;
        [SerializeField] private float _wallStickTime = 0.1f;

        public float ClimbSpeed => _climbSpeed;
        public float DescentSpeed => _descentSpeed;
        public float WallStickTime => _wallStickTime;

        private float _stickTimer;

        protected override void OnInitialize()
        {
            EnterCondition = () => 
                Controller.ApplyGravity && 
                Controller.IsTouchingWall && 
                !Controller.IsGrounded && 
                InputHandler.InteractPressedThisFrame &&
                InputHandler.MovementInput.y > 0;
                
            ExitCondition = () => !Controller.IsTouchingWall || !InputHandler.HoldingInteract;
        }

        public override void OnEnter()
        {
            _stickTimer = _wallStickTime;
            Controller.EnableGravity(false);
        }

        public override void OnUpdate()
        {
            if (_stickTimer > 0)
            {
                _stickTimer -= Time.deltaTime;
                Controller.SetVelocity(Vector2.zero);
                return;
            }

            var input = InputHandler.MovementInput;
            var velocity = Controller.GetVelocity();
            
            velocity.y = input.y * (input.y > 0 ? _climbSpeed : -_descentSpeed);
            
            Controller.SetVelocity(velocity);
        }

        public override void OnExit()
        {
            Controller.EnableGravity(true);
        }
    }
}