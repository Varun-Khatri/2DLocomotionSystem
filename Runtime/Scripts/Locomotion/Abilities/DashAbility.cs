using System;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Dash ability - combines strategy and settings.
    /// </summary>
    [CreateAssetMenu(fileName = "DashAbility", menuName = "Locomotion/Dash Ability")]
    public class DashAbility : LocomotionAbility
    {
        [Header("Dash Settings")]
        [SerializeField] private float _dashSpeed = 15f;
        [SerializeField] private float _dashDuration = 0.15f;
        [SerializeField] private float _cooldown = 0.5f;
        [SerializeField] private bool _disableGravity = true;
        [SerializeField] private bool _resetHorizontalVelocity = true;

        public float DashSpeed => _dashSpeed;
        public float DashDuration => _dashDuration;
        public float Cooldown => _cooldown;
        public bool DisableGravity => _disableGravity;
        public bool ResetHorizontalVelocity => _resetHorizontalVelocity;

        private float _timer;
        private float _cooldownTimer;
        private Vector2 _dashDirection;

        protected override void OnInitialize()
        {
            EnterCondition = () => InputHandler.DashPressedThisFrame && _cooldownTimer <= 0;
            ExitCondition = () => _timer <= 0;
        }

        public override void OnEnter()
        {
            _timer = _dashDuration;
            _cooldownTimer = _cooldown;
            
            if (_disableGravity)
            {
                Controller.EnableGravity(false);
            }

            // Get dash direction
            Vector2 input = InputHandler.MovementInput;
            if (input == Vector2.zero)
            {
                _dashDirection = Controller.FacingRight ? Vector2.right : Vector2.left;
            }
            else
            {
                _dashDirection = input.normalized;
            }
            
            if (_resetHorizontalVelocity)
            {
                Controller.SetVelocity(_dashDirection * _dashSpeed);
            }
        }

        public override void OnUpdate()
        {
            _timer -= Time.deltaTime;
            _cooldownTimer -= Time.deltaTime;
            
            if (_timer > 0)
            {
                Controller.SetVelocity(_dashDirection * _dashSpeed);
            }
        }

        public override void OnExit()
        {
            if (_disableGravity)
            {
                Controller.EnableGravity(true);
            }
            _cooldownTimer = _cooldown;
        }
    }
}