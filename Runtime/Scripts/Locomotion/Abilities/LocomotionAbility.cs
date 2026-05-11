using System;
using System.Collections.Generic;
using UnityEngine;
using VK.Input;

namespace VK.Locomotion
{
    /// <summary>
    /// Unified class that combines both movement behavior (Strategy) and configuration (Settings).
    /// All locomotion abilities inherit from this base class.
    /// </summary>
    public abstract class LocomotionAbility : ScriptableObject
    {
        [Header("Ability Configuration")]
        [Tooltip("Display name for editor UI")]
        [SerializeField] private string _displayName;
        
        [Tooltip("Abilities this can transition to")]
        [SerializeField] private List<LocomotionAbility> _transitionsTo;
        
        [Tooltip("Priority - higher = checked first (0-100)")]
        [SerializeField] private int _priority = 50;
        
        [Tooltip("Enable this ability")]
        [SerializeField] private bool _enabled = true;

        // Runtime state - not persisted
        private LocomotionController _controller;
        private InputHandler _inputHandler;
        private bool _isActive;

        // Read-only properties
        public string DisplayName => _displayName;
        public List<LocomotionAbility> TransitionsTo => _transitionsTo;
        public int Priority => _priority;
        public bool Enabled => _enabled;
        public LocomotionController Controller => _controller;
        public InputHandler InputHandler => _inputHandler;
        public bool IsActive => _isActive;

        /// <summary>
        /// Initialize with controller and input references.
        /// Called internally when ability is registered.
        /// </summary>
        public void Initialize(LocomotionController controller, InputHandler inputHandler)
        {
            _controller = controller;
            _inputHandler = inputHandler;
            OnInitialize();
        }

        /// <summary>
        /// Called when this ability becomes active.
        /// Override for one-time setup logic.
        /// </summary>
        public virtual void OnEnter() { }

        /// <summary>
        /// Called when this ability becomes inactive.
        /// Override for cleanup logic.
        /// </summary>
        public virtual void OnExit() { }

        /// <summary>
        /// Update loop - called every frame when ability is active.
        /// Override for frame-based logic.
        /// </summary>
        public virtual void OnUpdate() { }

        /// <summary>
        /// FixedUpdate loop - called every physics frame when ability is active.
        /// Override for physics-based logic.
        /// </summary>
        public virtual void OnFixedUpdate() { }

        /// <summary>
        /// Called once during Initialize. Override for custom setup.
        /// </summary>
        protected virtual void OnInitialize() { }

        /// <summary>
        /// Check if this ability should become active.
        /// Override to define activation conditions.
        /// </summary>
        public Func<bool> EnterCondition { get; protected set; }

        /// <summary>
        /// Check if this ability should deactivate.
        /// Override to define exit conditions.
        /// </summary>
        public Func<bool> ExitCondition { get; protected set; }

        public void SetActive(bool active)
        {
            if (_isActive == active) return;
            _isActive = active;
            if (active) OnEnter(); else OnExit();
        }

        /// <summary>
        /// Helper to create enter condition combining multiple checks.
        /// </summary>
        protected Func<bool> CombineConditions(params Func<bool>[] conditions)
        {
            return () =>
            {
                foreach (var condition in conditions)
                {
                    if (condition != null && !condition()) return false;
                }
                return true;
            };
        }

        /// <summary>
        /// Helper to create OR condition.
        /// </summary>
        protected Func<bool> AnyCondition(params Func<bool>[] conditions)
        {
            return () =>
            {
                foreach (var condition in conditions)
                {
                    if (condition != null && condition()) return true;
                }
                return false;
            };
        }

        /// <summary>
        /// Helper to create NOT condition.
        /// </summary>
        protected Func<bool> NotCondition(Func<bool> condition)
        {
            return () => condition == null || !condition();
        }
    }
}