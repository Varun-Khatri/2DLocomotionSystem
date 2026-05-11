# 2D Locomotion System

A Unity 2D character locomotion framework using unified abilities that combine both behavior and configuration.

## Features

- **Unified Abilities**: Each movement ability contains both logic (strategy) and settings in a single file
- **State Machine**: Priority-based ability transitions
- **ScriptableObject Based**: Easy configuration via Unity's inspector
- **Extensible**: Add new abilities by extending `LocomotionAbility`

## Installation

### Package Manager

```
1. Open Unity Package Manager
2. Add package from git URL: https://github.com/Varun-Khatri/2DLocomotionSystem.git
3. Or download and import the .unitypackage
```

## Quick Start

### 1. Setup

Add a `Rigidbody2D` and `BoxCollider2D` to your character, then add the `LocomotionController` component.

### 2. Create Abilities

Create ability assets via `Assets > Create > Locomotion`:

- Move Ability
- Jump Ability  
- Idle Ability
- Fall Ability
- Dash Ability
- Wall Slide Ability
- Wall Jump Ability
- Wall Climb Ability
- Crouch Ability

### 3. Configure

Assign abilities to the `LocomotionController` in the inspector:

```
Abilities: [IdleAbility, MoveAbility, JumpAbility, FallAbility, DashAbility]
Default Ability: IdleAbility
```

### 4. Input

The system requires `VK.Input.InputHandler`. Configure your input system to provide:
- `MovementInput` (Vector2)
- `JumpPressedThisFrame`
- `HoldingJump`
- `DashPressedThisFrame`
- `InteractPressedThisFrame`
- `CrouchHeld`

## Architecture

### Unified Abilities

Each ability is a `ScriptableObject` that contains:

```csharp
public class MoveAbility : LocomotionAbility
{
    // Settings (serialized fields)
    [SerializeField] private float _maxSpeed = 8f;
    
    // Read-only properties
    public float MaxSpeed => _maxSpeed;
    
    // Condition setup
    protected override void OnInitialize()
    {
        EnterCondition = () => InputHandler.MovementInput.x != 0;
    }
    
    // Frame logic
    public override void OnUpdate() { ... }
    
    // Physics logic  
    public override void OnFixedUpdate() { ... }
}
```

### LocomotionController

Central state machine that manages ability transitions.

- Uses Dictionary for O(1) ability lookups
- Priority-based transitions
- Automatic ground/wall detection

## Available Abilities

| Ability | Description |
|---------|------------|
| IdleAbility | Standing still (deceleration) |
| MoveAbility | Horizontal/vertical movement |
| JumpAbility | Variable jump height, coyote time |
| FallAbility | Air descent |
| DashAbility | Quick burst movement |
| WallSlideAbility | Wall descent |
| WallJumpAbility | Wall jump off |
| WallClimbAbility | Climb up walls |
| CrouchAbility | Crouch movement |

## Extending

Create a custom ability:

```csharp
[CreateAssetMenu(fileName = "MyAbility", menuName = "Locomotion/My Ability")]
public class MyAbility : LocomotionAbility
{
    [SerializeField] private float _mySetting = 5f;
    public float MySetting => _mySetting;
    
    protected override void OnInitialize()
    {
        // Enter when this ability activates
        EnterCondition = () => /* conditions */;
        
        // Exit when this ability deactivates
        ExitCondition = () => /* conditions */;
    }
    
    public override void OnEnter() { }  // One-time setup
    public override void OnExit() { }    // One-time cleanup
    public override void OnUpdate() { }   // Per-frame logic
    public override void OnFixedUpdate() { } // Per-physics-frame logic
}
```

## API

### LocomotionController Properties

```csharp
controller.ApplyGravity    // Is gravity applied?
controller.IsGrounded    // Is character on ground?
controller.IsTouchingWall // Is character touching wall?
controller.InCoyoteTime  // Is character in coyote time?
controller.FacingRight  // Which way is character facing?
controller.IsDashing    // Is dashing?
controller.IsClimbing   // Is climbing walls?
```

### LocomotionController Methods

```csharp
controller.SetVelocity(Vector2)  // Set velocity
controller.GetVelocity()          // Get velocity
controller.EnableGravity(bool)     // Toggle gravity
controller.ResetCoyoteTime()       // Reset coyote time
controller.GetAbility<T>()        // Get ability by type
controller.IsActive<T>()          // Check if ability is active
```

## Requirements

- Unity 2019.1+
- com.vk.inputsystem (input handling)

## License

MIT License - See LICENSE.md

## Author

Varun Khatri - varun.khatri18@gmail.com