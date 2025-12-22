# Mobile Gameplay Implementation Guide

## Overview
This multiplayer FPS now fully supports mobile (Android/iOS) gameplay! Mobile clients can join the game with their own on-screen touch controls, while PC clients continue to use keyboard/mouse. The system automatically detects the platform and displays appropriate UI.

---

## Architecture Changes

### 1. **New Components**

#### `MobileInputState.cs` (NEW)
Tracks whether a player is on mobile and syncs across the network:
```csharp
[GhostComponent]
public struct MobileInputState : IComponentData
{
    [GhostField]
    public byte IsMobileDevice;  // 1 = mobile, 0 = PC
}
```
- **Server**: Receives this value from clients via RPC
- **Ghosts**: Replicated to all clients so they know which players are mobile
- **Use Cases**: Display platform-specific UI, adjust network prediction, analytics

#### `InitializeMobileStateSystem.cs` (NEW)
Automatically initializes `MobileInputState` on all player entities:
- On **client**: Sets based on local device platform
- On **server**: Receives from RPC data

---

### 2. **Enhanced Scripts**

#### `GameSettings.cs` - New Properties
```csharp
bool IsCurrentPlayerMobile              // Current player's device type
DisplayStyle MobileControlsVisibility   // Bind to UI to show/hide controls
```

#### `InputSystemManager.cs` - New Public API
```csharp
public static bool IsMobileDevice       // Static property indicating current platform
public static Task<bool> IsMobile       // Async task (existing)
```
Now sets `GameSettings.Instance.IsCurrentPlayerMobile` during initialization.

#### `ClientGameSystem.cs` - Enhanced RPC
```csharp
public struct ClientJoinRequestRpc : IRpcCommand
{
    public FixedString128Bytes PlayerName;
    public bool IsSpectator;
    public byte IsMobileDevice;  // NEW - tells server this player is on mobile
}
```

#### `ServerGameSystem.cs` - Mobile State Handling
Receives `IsMobileDevice` from RPC and applies it to player entities:
```csharp
ecb.SetComponent(playerEntity, new MobileInputState { 
    IsMobileDevice = request.IsMobileDevice 
});
```

#### `TouchScreenBehaviour.cs` - Updated UI Binding
Now binds to `MobileControlsVisibility` instead of generic `InGameUI`:
```csharp
root.SetBinding("style.display", new DataBinding
{
    dataSource = GameSettings.Instance,
    dataSourcePath = new PropertyPath(GameSettings.MobileControlsVisibilityPropertyName),
    bindingMode = BindingMode.ToTarget,
});
```

---

## Input Processing Flow

### Mobile Input Path
```
User Touch → TouchScreenBehaviour → MobileGamepadState 
  → MobileGamepadBehaviour → InputSystem Virtual Device 
  → FirstPersonPlayerInputsSystem → Character Movement
```

### Desktop Input Path
```
User Keyboard/Mouse → InputSystem → FirstPersonPlayerInputsSystem 
  → Character Movement
```

### Key Point
**Both paths feed into the same `FirstPersonPlayerInputsSystem`**, so no gameplay logic changes are needed. The system automatically handles both joysticks (mobile) and mouse/keyboard (desktop).

---

## UI Configuration

### Prerequisites
Your UXML UI document must include the following structure for mobile controls:

```xml
<ui:UXML>
    <!-- Mobile Controls Container -->
    <VisualElement name="MobileControls" class="mobile-controls">
        <!-- Left Joystick (Movement) -->
        <VisualElement name="JoystickMove" class="joystick-container">
            <VisualElement name="Stick" class="stick"/>
        </VisualElement>

        <!-- Right Joystick (Looking) -->
        <VisualElement name="JoystickLook" class="joystick-container">
            <VisualElement name="Stick" class="stick"/>
        </VisualElement>

        <!-- Action Buttons -->
        <PressedButton name="ButtonJump" class="action-button"/>
        <PressedButton name="ButtonShoot" class="action-button"/>
        <Toggle name="ButtonAim" class="toggle-button"/>
        <PressedButton name="ButtonMenu" class="action-button"/>

        <!-- Player-Only Actions (weapon switching) -->
        <VisualElement name="PlayerContainer">
            <PressedButton name="ButtonUp" class="weapon-button"/>
            <PressedButton name="ButtonDown" class="weapon-button"/>
        </VisualElement>

        <!-- Spectator-Only Actions -->
        <VisualElement name="SpectatorContainer">
            <!-- Spectator controls here -->
        </VisualElement>
    </VisualElement>
</ui:UXML>
```

### CSS Styling Example
```css
.mobile-controls {
    display: flex;
    position: absolute;
    width: 100%;
    height: 100%;
    pointer-events: auto;
}

.joystick-container {
    width: 200px;
    height: 200px;
    background-color: rgba(255, 255, 255, 0.2);
    border-radius: 100px;
    position: absolute;
}

.joystick-container .stick {
    width: 60px;
    height: 60px;
    background-color: rgba(255, 255, 255, 0.6);
    border-radius: 30px;
    position: absolute;
    left: 50%;
    top: 50%;
    translate: -50% -50%;
}

.action-button {
    width: 60px;
    height: 60px;
    background-color: rgba(255, 100, 100, 0.7);
    border-radius: 30px;
    position: absolute;
}

.toggle-button {
    width: 60px;
    height: 60px;
    background-color: rgba(100, 100, 255, 0.7);
    border-radius: 30px;
    position: absolute;
}
```

---

## Setup Steps

### 1. **Ensure MobileInputState is Networked**
In your NetworkPrefab Baker for `FirstPersonPlayer`, add `MobileInputState`:

```csharp
[GhostEnabledBit] // Make it enableable if needed
baker.AddComponent(entity, new MobileInputState { IsMobileDevice = 0 });
```

### 2. **Update Main Gameplay Scene**
- Your gameplay scene must have both `MobileGamepadBehaviour` and `TouchScreenBehaviour` scripts attached to the same GameObject with a `UIDocument` component
- Ensure the UXML references match the UI element names in `TouchScreenBehaviour.UIElementNames`

### 3. **Build Variants**
For Android/iOS:
- Define `UNITY_ANDROID` or `UNITY_IOS` preprocessor directives
- The system will automatically detect these and enable mobile mode
- Or use the `ForceMobileInput` toggle in `InputSystemManager` for testing on PC

### 4. **Testing on PC**
To test mobile input on PC:
1. Select the `InputSystemManager` GameObject
2. Enable the `ForceMobileInput` checkbox
3. Play the scene - mobile controls will appear

---

## Mobile Control Mapping

| Mobile Control | Action | PC Equivalent |
|---|---|---|
| Left Joystick | Movement (WASD) | WASD Keys |
| Right Joystick | Look Around | Mouse Delta |
| Jump Button | Jump | Space |
| Shoot Button | Fire Weapon | Left Mouse / LMB Hold |
| Aim Button | Aim Down Sights | Right Mouse / RMB |
| Up Button | Weapon Switch Up | Scroll Up |
| Down Button | Weapon Switch Down | Scroll Down |
| Menu Button | Pause Menu | ESC |

---

## Visibility Logic

Mobile controls are **only visible when:**
1. ✅ Device is mobile (Android/iOS or ForceMobileInput enabled)
2. ✅ GameState is `InGame` (not in menus or loading)
3. ✅ Player is not in a spectator-only UI (they see spectator controls instead)

Controls are **hidden when:**
- ❌ On PC desktop platform
- ❌ In main menu
- ❌ During loading screens
- ❌ Pause menu is open (opacity reduced to 0.5)

### Control Display Properties
```csharp
// Main visibility
GameSettings.MobileControlsVisibilityPropertyName
// → DisplayStyle: Flex (mobile + InGame) or None (else)

// Opacity adjustment
GameSettings.MobileControlsOpacityPropertyName
// → 0.5f (pause menu open) or 1f (normal)

// Player vs Spectator UI
GameSettings.PlayerOnlyStylePropertyName
GameSettings.SpectatorOnlyStylePropertyName
```

---

## Network Flow

### Client Join
```
1. Mobile client starts game
   ↓
2. InputSystemManager detects platform
   ↓
3. GameSettings.IsCurrentPlayerMobile = true
   ↓
4. Client sends ClientJoinRequestRpc with IsMobileDevice = 1
   ↓
5. Server receives RPC, creates player entity with MobileInputState
   ↓
6. Ghost replicates MobileInputState to all clients
   ↓
7. Each client knows: "Player X is on mobile"
```

### Input Processing (Both Desktop & Mobile)
```
1. Mobile: Touch → MobileGamepadState → InputSystem Virtual Device
   Desktop: Keyboard/Mouse → InputSystem
   ↓
2. FirstPersonPlayerInputsSystem reads unified InputSystem
   ↓
3. Character.MoveInput & Character.LookInput populated
   ↓
4. Prediction & Simulation systems use movement data (same for both)
   ↓
5. Server validates, ghosts replicate (same for both)
```

---

## Client-Side Detecting Other Players' Device

To detect if another player is mobile on **your** client:

```csharp
public partial struct ExampleSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var mobileState in SystemAPI.Query<MobileInputState>())
        {
            if (mobileState.IsMobile)
            {
                Debug.Log("This player is on mobile!");
            }
        }
    }
}
```

Or in MonoBehaviour:
```csharp
// Query for remote players
var query = EntityManager.CreateEntityQuery(typeof(MobileInputState), typeof(GhostOwner));
foreach (var entity in query.ToEntityArray(Allocator.Temp))
{
    var mobileState = EntityManager.GetComponentData<MobileInputState>(entity);
    if (mobileState.IsMobile)
    {
        // Mobile player detected
    }
}
```

---

## Troubleshooting

### Mobile Controls Not Appearing
1. Check: Is `GameSettings.IsCurrentPlayerMobile` true?
   ```csharp
   Debug.Log($"Mobile: {GameSettings.Instance.IsCurrentPlayerMobile}");
   ```
2. Check: Is `GameState` set to `InGame`?
   ```csharp
   Debug.Log($"State: {GameSettings.Instance.GameState}");
   ```
3. Check: Does your UXML have all required element names?
   - See `TouchScreenBehaviour.UIElementNames`

### Mobile Input Not Working
1. Verify `InputSystemManager` detected mobile:
   ```csharp
   Debug.Log($"Is Mobile: {InputSystemManager.IsMobileDevice}");
   ```
2. Check `MobileGamepadBehaviour` is on a GameObject with `UIDocument`
3. Verify `FirstPersonPlayerInputsSystem` is reading inputs:
   - Add debug logging to input system

### Network Issues with MobileInputState
1. Ensure `MobileInputState` is added to your NetworkPrefab ghost
2. Verify RPC includes `IsMobileDevice` field
3. Check server-side: `SetComponent(playerEntity, new MobileInputState {...})`

---

## Performance Notes

- **Mobile Input Overhead**: Minimal - just joystick position updates
- **Network**: One additional byte per player join (IsMobileDevice in RPC)
- **UI**: Mobile controls use virtual joystick with efficient touch handling
- **Prediction**: Both desktop & mobile use same prediction system (no overhead difference)

---

## Future Enhancements

Potential improvements:
- Platform-specific input sensitivity profiles
- Device-specific UI scaling
- Haptic feedback on mobile
- Controller detection for mobile (gamepad support)
- Per-player input lag compensation
- Analytics tracking of mobile vs PC performance

