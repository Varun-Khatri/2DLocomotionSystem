using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Unified ability for jumping - combines strategy behavior and settings.
    /// Handles variable jump height, coyote time, and gravity control.
    /// </summary>
    [CreateAssetMenu(fileName = "JumpAbility", menuName = "Locomotion/Jump Ability")]
    public class JumpAbility : LocomotionAbility
    {
        [Header("Jump Parameters")]
        [SerializeField] private float _jumpHeight = 4f;
        [SerializeField] private float _timeToApex = 0.4f;
        [SerializeField] private float _maxHorizontalSpeed = 8f;
        [SerializeField] private float _horizontalAcceleration = 80f;

        [Header("Gravity Control")]
        [SerializeField] private float _fallMultiplier = 2.5f;
        [SerializeField] private float _lowJumpMultiplier = 2f;
        [SerializeField] private float _maxFallSpeed = 15f;

        [Header("Input Buffer")]
        [SerializeField] private float _inputBufferTime = 0.1f;

        // Read-only properties
        public float JumpHeight => _jumpHeight;
        public float TimeToApex => _timeToApex;
        public float MaxHorizontalSpeed => _maxHorizontalSpeed;
        public float HorizontalAcceleration => _horizontalAcceleration;
        public float FallMultiplier => _fallMultiplier;
        public float LowJumpMultiplier => _lowJumpMultiplier;
        public float MaxFallSpeed => _maxFallSpeed;
        public float InputBufferTime => _inputBufferTime;

        // Runtime state
        private Vector2 _velocity;
        private bool _hasReachedApex;
        private bool _jumpComplete;
        private float _baseGravity;
        private float _jumpBufferCounter;
        private bool _jumpWasBuffered;

        protected override void OnInitialize()
        {
            // Enter when: grounded or in coyote time, jump pressed (or buffered)
            EnterCondition = () => 
            {
                if (!Controller.ApplyGravity) return false;
                
                bool groundedOrCoyote = Controller.IsGrounded || Controller.InCoyoteTime;
                bool jumpInput = InputHandler.JumpPressedThisFrame || _jumpBufferCounter > 0;
                
                return groundedOrCoyote && jumpInput;
            };

            // Exit when: grounded and reached apex + no upward momentum
            ExitCondition = () => Controller.IsGrounded && _hasReachedApex && _jumpComplete;
        }

        public override void OnEnter()
        {
            // Check for buffered jump input
            bool canJump = _jumpBufferCounter > 0 && Controller.InCoyoteTime;
            _jumpBufferCounter = 0;

            _hasReachedApex = false;
            _jumpComplete = false;
            
            Controller.ResetCoyoteTime();
            _velocity = Controller.GetVelocity();
            
            // Apply jump force
            _baseGravity = (2 * _jumpHeight) / Mathf.Pow(_timeToApex, 2);
            float jumpVelocity = Mathf.Sqrt(2 * _baseGravity * _jumpHeight);
            _velocity.y = jumpVelocity;
            
            Controller.SetVelocity(_velocity);
        }

        public override void OnUpdate()
        {
            // Handle input buffering
            if (InputHandler.JumpPressedThisFrame)
            {
                _jumpBufferCounter = _inputBufferTime;
            }
            
            if (_jumpBufferCounter > 0)
            {
                _jumpBufferCounter -= Time.deltaTime;
            }

            Vector2 currentVel = Controller.GetVelocity();

            // Calculate gravity
            float gravity = _baseGravity;
            if (currentVel.y > 0 && !InputHandler.HoldingJump)
            {
                gravity *= _lowJumpMultiplier;
            }
            else if (currentVel.y < 0)
            {
                gravity *= _fallMultiplier;
            }

            // Apply gravity
            currentVel.y -= gravity * Time.deltaTime;

            // Horizontal control
            float targetX = InputHandler.MovementInput.x * _maxHorizontalSpeed;
            currentVel.x = Mathf.MoveTowards(currentVel.x, targetX, _horizontalAcceleration * Time.deltaTime);

            // Clamp fall speed
            currentVel.y = Mathf.Max(currentVel.y, -_maxFallSpeed);

            // Update velocity
            Controller.SetVelocity(currentVel);
            _velocity = currentVel;

            // Apex detection
            if (!_hasReachedApex && currentVel.y <= 0)
            {
                _hasReachedApex = true;
            }

            // Jump completion - started descending and below start height
            if (_hasReachedApex && Controller.transform.position.y < Controller.transform.position.y)
            {
                _jumpComplete = true;
            }
        }

        public override void OnFixedUpdate()
        {
            // All physics already applied in OnUpdate
        }
    }
}