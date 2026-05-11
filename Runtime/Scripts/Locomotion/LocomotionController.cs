using System;
using System.Collections.Generic;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Central controller for 2D locomotion using unified abilities.
    /// Each ability contains both behavior (strategy) and configuration (settings).
    /// </summary>
    public class LocomotionController : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("List of locomotion abilities")]
        [SerializeField] private List<LocomotionAbility> _abilities;

        [Tooltip("Default ability when no other ability is active")]
        [SerializeField] private LocomotionAbility _defaultAbility;

        [SerializeField] private LocomotionSettings _locomotionSettings;
        [SerializeField] private InputHandler _inputHandler;
        [SerializeField] private bool _applyGravity = true;
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private bool _facingRight = true;
        [SerializeField] private bool _enableGizmos;

        [SerializeField] private bool _enableDebugLogs;

        // Ability management - Dictionary for O(1) lookups
        private Dictionary<Type, LocomotionAbility> _abilityMap = new();
        private LocomotionAbility _currentAbility;

        // Physics state
        private Rigidbody2D _rb;
        private bool _isGrounded;
        private bool _isTouchingWall;
        private bool _inCoyoteTime;
        private float _coyoteTimeCounter;
        private bool _cachedApplyGravity;

        // Properties
        public bool ApplyGravity => _applyGravity;
        public bool IsGrounded => _isGrounded;
        public bool IsTouchingWall => _isTouchingWall;
        public bool InCoyoteTime => _inCoyoteTime;
        public bool FacingRight => _facingRight;
        public LocomotionSettings LocomotionSettings => _locomotionSettings;
        public LocomotionAbility CurrentAbility => _currentAbility;
        
        public bool IsDashing => _currentAbility is DashAbility;
        public bool IsClimbing => _currentAbility is WallClimbAbility;
        
        public Quaternion PlayerRotation => transform.rotation;

        public event Action<LocomotionAbility> OnAbilityChanged;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _facingRight = true;
            InitializeAbilities();
            ApplyGravitySettings();
        }

        private void InitializeAbilities()
        {
            if (_abilities == null || _abilities.Count == 0)
            {
                Debug.LogWarning("[LocomotionController] No abilities configured!");
                return;
            }

            foreach (var ability in _abilities)
            {
                if (ability == null) continue;
                
                ability.Initialize(this, _inputHandler);
                _abilityMap[ability.GetType()] = ability;
            }

            // Set default ability
            if (_defaultAbility != null)
            {
                SetAbility(_defaultAbility);
            }
            else if (_abilities.Count > 0)
            {
                SetAbility(_abilities[0]);
            }
        }

        private void Update()
        {
            // Apply gravity settings if changed
            if (_cachedApplyGravity != _applyGravity)
            {
                _cachedApplyGravity = _applyGravity;
                ApplyGravitySettings();
            }

            // Ground and wall checks
            if (_applyGravity)
            {
                CheckGrounded();
                CheckWallTouch();
                UpdateCoyoteTime();
            }

            // State machine: check for ability transitions
            if (_currentAbility != null && _currentAbility.Enabled)
            {
                // Check exit condition
                if (_currentAbility.ExitCondition != null && _currentAbility.ExitCondition())
                {
                    TryTransitionAbility();
                }
            }

            // Execute current ability
            _currentAbility?.OnUpdate();
        }

        private void FixedUpdate()
        {
            _currentAbility?.OnFixedUpdate();
        }

        private void TryTransitionAbility()
        {
            // Find highest priority ability that can enter
            LocomotionAbility bestAbility = null;
            int bestPriority = -1;

            foreach (var ability in _abilities)
            {
                if (ability == null || !ability.Enabled) continue;
                if (ability == _currentAbility) continue;
                if (ability.EnterCondition == null) continue;
                
                if (ability.EnterCondition() && ability.Priority > bestPriority)
                {
                    bestAbility = ability;
                    bestPriority = ability.Priority;
                }
            }

            if (bestAbility != null)
            {
                SetAbility(bestAbility);
            }
        }

        private void SetAbility(LocomotionAbility ability)
        {
            if (ability == _currentAbility) return;

            _currentAbility?.SetActive(false);
            _currentAbility = ability;
            _currentAbility.SetActive(true);

            if (_enableDebugLogs)
            {
                Debug.Log($"[Locomotion] Ability changed to: {ability.GetType().Name}");
            }

            OnAbilityChanged?.Invoke(ability);
        }

        private void ApplyGravitySettings()
        {
            if (_rb != null)
            {
                _rb.gravityScale = _applyGravity ? _locomotionSettings?.gravityScale ?? 30f : 0f;
            }
        }

        private void UpdateCoyoteTime()
        {
            if (_isGrounded)
            {
                _coyoteTimeCounter = _locomotionSettings?.coyoteTime ?? 0.2f;
                _inCoyoteTime = true;
            }
            else if (_inCoyoteTime)
            {
                _coyoteTimeCounter -= Time.deltaTime;
                _inCoyoteTime = _coyoteTimeCounter > 0;
            }
        }

        public void ResetCoyoteTime()
        {
            _coyoteTimeCounter = 0f;
            _inCoyoteTime = false;
        }

        private void CheckGrounded()
        {
            if (_groundCheck == null || _locomotionSettings == null) return;

            _isGrounded = Physics2D.OverlapCircle(
                _groundCheck.position,
                _locomotionSettings.groundCheckRadius,
                _locomotionSettings.groundLayer
            );
        }

        private void CheckWallTouch()
        {
            if (_locomotionSettings == null) return;

            float direction = transform.localScale.x;
            Vector2 origin = transform.position;
            Vector2 checkDir = transform.right * direction;

            _isTouchingWall = Physics2D.Raycast(
                origin,
                checkDir,
                _locomotionSettings.wallCheckDistance,
                _locomotionSettings.wallLayer
            );
        }

        // Public API
        public void AddForce(Vector2 force, ForceMode2D forceMode = ForceMode2D.Force)
        {
            _rb?.AddForce(force, forceMode);
        }

        public void SetVelocityY(float value)
        {
            if (_rb != null) _rb.linearVelocityY = value;
        }

        public void SetVelocityX(float value)
        {
            if (_rb != null) _rb.linearVelocityX = value;
        }

        public void SetVelocity(Vector2 velocity)
        {
            if (_rb != null) _rb.linearVelocity = velocity;
        }

        public Vector2 GetVelocity()
        {
            return _rb?.linearVelocity ?? Vector2.zero;
        }

        public void SetRotation(Quaternion rotation) => transform.rotation = rotation;

        public void SetFacing(bool facingRight) => _facingRight = facingRight;

        public void EnableGravity(bool value)
        {
            _applyGravity = value;
        }

        public T GetAbility<T>() where T : LocomotionAbility
        {
            if (_abilityMap.TryGetValue(typeof(T), out var ability))
            {
                return ability as T;
            }
            return null;
        }

        public bool IsActive<T>() where T : LocomotionAbility
        {
            return _currentAbility is T;
        }

        public Vector2 GetWallNormal()
        {
            if (_locomotionSettings == null) return Vector2.zero;

            float direction = transform.localScale.x;
            Vector2 origin = transform.position;
            Vector2 checkDir = transform.right * direction;

            RaycastHit2D hit = Physics2D.Raycast(origin, checkDir, _locomotionSettings.wallCheckDistance, _locomotionSettings.wallLayer);
            return hit.normal;
        }

        public void UpdatePlayerRotation(Vector2 direction)
        {
            if (direction == Vector2.zero) return;

            if (!_applyGravity)
            {
                // Full 360-degree rotation
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                SetRotation(Quaternion.Euler(0, 0, angle));
                SetFacing(angle > -90 && angle < 90);
            }
            else
            {
                // Horizontal-only rotation
                bool facingRight = direction.x > 0;
                SetRotation(facingRight ? Quaternion.identity : Quaternion.Euler(0, 180, 0));
                SetFacing(facingRight);
            }
        }

        private void OnDrawGizmos()
        {
            if (!_enableGizmos) return;
            if (_groundCheck == null || _locomotionSettings == null) return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_groundCheck.position, _locomotionSettings.groundCheckRadius);

            Gizmos.color = Color.blue;
            Vector3 wallEnd = transform.position + (transform.right * transform.localScale.x * _locomotionSettings.wallCheckDistance);
            Gizmos.DrawLine(transform.position, wallEnd);
        }
    }
}