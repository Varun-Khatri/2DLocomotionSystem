using System;
using System.Collections.Generic;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Unified ability for character movement - combines strategy behavior and settings.
    /// Handles horizontal and vertical movement with acceleration/deceleration.
    /// </summary>
    [CreateAssetMenu(fileName = "MoveAbility", menuName = "Locomotion/Move Ability")]
    public class MoveAbility : LocomotionAbility
    {
        [Header("Horizontal Movement")]
        [SerializeField] private float _maxSpeed = 8f;
        [SerializeField] private float _acceleration = 80f;
        [SerializeField] private float _deceleration = 80f;
        [SerializeField] private float _turnAccelerationMultiplier = 0.5f;
        [SerializeField] private float _turnDeceleration = 120f;

        [Header("Vertical Movement")]
        [Tooltip("Enable vertical movement (when gravity is disabled)")]
        [SerializeField] private bool _enableVerticalMovement = true;

        [Header("Advanced")]
        [SerializeField] private float _verticalMaxSpeed = 8f;
        [SerializeField] private float _verticalAcceleration = 80f;
        [SerializeField] private float _verticalDeceleration = 80f;

        // Read-only properties
        public float MaxSpeed => _maxSpeed;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;
        public float TurnAccelerationMultiplier => _turnAccelerationMultiplier;
        public float TurnDeceleration => _turnDeceleration;
        public bool EnableVerticalMovement => _enableVerticalMovement;
        public float VerticalMaxSpeed => _verticalMaxSpeed;
        public float VerticalAcceleration => _verticalAcceleration;
        public float VerticalDeceleration => _verticalDeceleration;

        // Runtime state
        private Vector2 _velocity;
        private bool _isChangingDirectionX;
        private bool _isChangingDirectionY;

        protected override void OnInitialize()
        {
            // Enter when: has movement input
            EnterCondition = () => Controller.ApplyGravity 
                ? InputHandler.MovementInput.x != 0
                : InputHandler.MovementInput != Vector2.zero;

            // Exit when: no movement input
            ExitCondition = () => Controller.ApplyGravity 
                ? InputHandler.MovementInput.x == 0
                : InputHandler.MovementInput == Vector2.zero;
        }

        public override void OnEnter()
        {
            _velocity = Controller.GetVelocity();
            _isChangingDirectionX = false;
            _isChangingDirectionY = false;
        }

        public override void OnUpdate()
        {
            Vector2 input = InputHandler.MovementInput;
            float dt = Time.deltaTime;

            // === Horizontal Movement ===
            bool shouldTurnX = ShouldTurn(Controller.GetVelocity().x, input.x);
            
            if (input.x != 0)
            {
                if (shouldTurnX)
                {
                    // Turn deceleration
                    _velocity.x = Mathf.MoveTowards(_velocity.x, 0, _turnDeceleration * dt);
                }
                else
                {
                    // Normal acceleration
                    float accel = _acceleration * (ShouldTurn(_velocity.x, input.x) ? _turnAccelerationMultiplier : 1f);
                    _velocity.x = Mathf.MoveTowards(_velocity.x, input.x * _maxSpeed, accel * dt);
                }
            }
            else
            {
                // Deceleration when no input
                _velocity.x = Mathf.MoveTowards(_velocity.x, 0, _deceleration * dt);
            }

            // === Vertical Movement (when gravity disabled) ===
            if (!Controller.ApplyGravity && _enableVerticalMovement)
            {
                bool shouldTurnY = ShouldTurn(_velocity.y, input.y);
                
                if (input.y != 0)
                {
                    if (shouldTurnY)
                    {
                        _velocity.y = Mathf.MoveTowards(_velocity.y, 0, _turnDeceleration * dt);
                    }
                    else
                    {
                        float accelY = _verticalAcceleration * (shouldTurnY ? _turnAccelerationMultiplier : 1f);
                        _velocity.y = Mathf.MoveTowards(_velocity.y, input.y * _verticalMaxSpeed, accelY * dt);
                    }
                }
                else
                {
                    _velocity.y = Mathf.MoveTowards(_velocity.y, 0, _verticalDeceleration * dt);
                }
            }

            // Update player facing direction
            if (input != Vector2.zero)
            {
                Controller.UpdatePlayerRotation(input);
            }
        }

        public override void OnFixedUpdate()
        {
            // Preserve vertical velocity when gravity enabled (falls through from other abilities)
            if (Controller.ApplyGravity)
            {
                _velocity.y = Controller.GetVelocity().y;
            }

            // Reset Y when grounded and gravity enabled
            if (Controller.ApplyGravity && Controller.IsGrounded)
            {
                _velocity.y = 0;
            }

            Controller.SetVelocity(_velocity);
        }

        private bool ShouldTurn(float currentVelocity, float input)
        {
            return Math.Abs(input) > 0.01f &&
                   Mathf.Sign(currentVelocity) != Mathf.Sign(input) &&
                   Math.Abs(currentVelocity) > 0.1f;
        }
    }
}