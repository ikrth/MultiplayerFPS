# Mobile Gameplay - Step-by-Step Integration Guide

Follow these steps to fully integrate mobile gameplay into your multiplayer FPS.

---

## Step 1: Verify New Scripts are Compiled ✅

After the code changes, you should have:

- `Assets/Scripts/Gameplay/Client/MobileInputState.cs` ✅
- `Assets/Scripts/Gameplay/Client/InitializeMobileStateSystem.cs` ✅

**Check**: 
- No compilation errors in Unity console
- Both scripts appear in Project window

---

## Step 2: Update GameResources Entity Archetype

You need to ensure player ghost entities include the `MobileInputState` component.

### Option A: Via Baking (Recommended)

In your `FirstPersonPlayer` baker or `PlayerGhostAuthoring`:

```csharp
using Unity.Entities;
using Unity.NetCode;

namespace Unity.Template.CompetitiveActionMultiplayer
{
    public class PlayerGhostAuthoring : MonoBehaviour
    {
        public class Baker : Baker<PlayerGhostAuthoring>
        {
            public override void Bake(PlayerGhostAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                
                // Existing components...
                
                // ADD THIS:
                AddComponent(entity, new MobileInputState 
                { 
                    IsMobileDevice = 0  // Default value
                });
                
                // Register as ghost component
                AddComponent(entity, new GhostComponent());
            }
        }
    }
}
```

### Option B: Runtime Assignment

If using runtime entity creation:
```csharp
entityManager.AddComponentData(playerEntity, new MobileInputState { IsMobileDevice = 0 });
```

**Verify**: Load a scene with a player, inspect entity in Entities Debugger - should have `MobileInputState` component

---

## Step 3: Update Your Gameplay UXML Document

Locate your GameplayUI UXML file (typically in Assets/UI/Gameplay or similar).

### Create Mobile Controls Container

Add this element structure to your UXML (or copy from MOBILE_UI_SETUP.md):

```xml
<!-- Insert into your root VisualElement -->
<ui:VisualElement name="MobileControls" style="position: absolute; width: 100%; height: 100%; pointer-events: auto;">
    
    <!-- LEFT JOYSTICK - Movement -->
    <ui:VisualElement name="JoystickMove" style="position: absolute; left: 20px; bottom: 20px; width: 200px; height: 200px; background-color: rgba(255, 255, 255, 0.2); border-radius: 100px;">
        <ui:VisualElement name="Stick" style="position: absolute; width: 60px; height: 60px; background-color: rgba(255, 255, 255, 0.6); border-radius: 30px; left: 50%; top: 50%; translate: -50% -50%;"/>
    </ui:VisualElement>

    <!-- RIGHT JOYSTICK - Looking -->
    <ui:VisualElement name="JoystickLook" style="position: absolute; right: 20px; bottom: 20px; width: 200px; height: 200px; background-color: rgba(255, 255, 255, 0.2); border-radius: 100px;">
        <ui:VisualElement name="Stick" style="position: absolute; width: 60px; height: 60px; background-color: rgba(255, 255, 255, 0.6); border-radius: 30px; left: 50%; top: 50%; translate: -50% -50%;"/>
    </ui:VisualElement>

    <!-- ACTION BUTTONS -->
    <ui:VisualElement style="position: absolute; right: 20px; top: 50%; translate: 0 -50%; display: flex; flex-direction: column; gap: 20px;">
        <ui:Button name="ButtonJump" text="JUMP" style="width: 70px; height: 70px; background-color: rgba(100, 200, 100, 0.8); border-radius: 35px;"/>
        <ui:Button name="ButtonShoot" text="FIRE" style="width: 70px; height: 70px; background-color: rgba(255, 100, 100, 0.8); border-radius: 35px;"/>
        <ui:Toggle name="ButtonAim" label="AIM" style="width: 70px; height: 70px; background-color: rgba(100, 150, 255, 0.8); border-radius: 35px;"/>
    </ui:VisualElement>

    <!-- WEAPON BUTTONS -->
    <ui:VisualElement name="PlayerContainer" style="position: absolute; left: 50%; top: 20px; translate: -50% 0; display: flex; flex-direction: row; gap: 10px;">
        <ui:Button name="ButtonUp" text="↑" style="width: 50px; height: 50px; background-color: rgba(200, 200, 50, 0.8);"/>
        <ui:Button name="ButtonDown" text="↓" style="width: 50px; height: 50px; background-color: rgba(200, 200, 50, 0.8);"/>
    </ui:VisualElement>

    <!-- MENU BUTTON -->
    <ui:Button name="ButtonMenu" text="MENU" style="position: absolute; left: 20px; top: 20px; width: 60px; height: 60px; background-color: rgba(150, 150, 150, 0.8);"/>

    <!-- SPECTATOR CONTAINER (empty for now) -->
    <ui:VisualElement name="SpectatorContainer" style="position: absolute; display: none;"/>

</ui:VisualElement>
```

**Verify**: 
- All element names match exactly (case-sensitive)
- Each Joystick has a `Stick` child element
- No compilation errors in UXML

---

## Step 4: Attach Scripts to Gameplay UI GameObject

Find the GameObject in your scene that has the `UIDocument` component for gameplay.

### Add Scripts

On this same GameObject, add these two scripts:
1. `MobileGamepadBehaviour` (should already exist)
2. `TouchScreenBehaviour` (should already exist)

**If not present**, create them as shown in the code files or copy from the provided scripts.

### Configure InputSystemManager

Find the `InputSystemManager` script in your scene (usually on a manager GameObject).

In the Inspector:
- Set `ForceMobileInput` = **false** (unless testing on PC)
- Set `Post Processing Volume` = reference to your URP post-processing volume

---

## Step 5: Test PC Gameplay (No Mobile)

### Start the game on PC (Desktop mode)

1. Open Managers/GameBootstrap or start the game normally
2. Enter gameplay
3. Press play button to start game
4. **Verify**:
   - ✅ Mobile controls should NOT be visible
   - ✅ PC keyboard/mouse input should work normally
   - ✅ Character moves with WASD
   - ✅ Camera moves with mouse
   - ✅ Weapons fire with mouse click
   - ✅ No errors in console

---

## Step 6: Test Mobile Simulation (PC with Forced Mobile Input)

### Enable Mobile Input Simulation

1. Select `InputSystemManager` GameObject in hierarchy
2. In Inspector, check `ForceMobileInput` checkbox
3. Play the game

**Verify**:
   - ✅ Mobile controls appear on screen
   - ✅ Left joystick responds to mouse drag (movement)
   - ✅ Right joystick responds to mouse drag (look)
   - ✅ Buttons respond to clicks
   - ✅ Character moves and looks correctly
   - ✅ Jump, shoot, aim work
   - ✅ Weapon switching works

### Disable & Verify PC Input Still Works

1. Uncheck `ForceMobileInput`
2. Play again
3. **Verify**: Mobile controls hidden, keyboard/mouse work

---

## Step 7: Verify Network Sync

### In Editor or Local Testing

1. Enable `CreateClientServer` in GameBootstrap or start with both server/client
2. Join as player 1 (desktop)
3. Join as player 2 (with ForceMobileInput enabled on another client)

**Verify on each client**:
   - ✅ Player 1 sees no mobile controls
   - ✅ Player 2 sees mobile controls
   - ✅ Both players can move and interact
   - ✅ No gameplay differences between platforms

### Check Console Logs

Look for:
```
[ServerGameSystem] Spawning 'Player' (the netcode input wrapper) for NetworkId:1 called 'Player1'!
```

If mobile was sent, the `MobileInputState` component is created server-side.

---

## Step 8: Build for Mobile Platform

### For Android

1. File → Build Settings
2. Select **Android** platform
3. Configure Android settings
4. Build to Android device

**Verify**:
   - ✅ Game builds without errors
   - ✅ On Android device: mobile controls appear automatically
   - ✅ Touch input works
   - ✅ Can connect to server
   - ✅ Gameplay works same as PC

### For iOS

1. File → Build Settings
2. Select **iOS** platform
3. Configure iOS settings
4. Build and deploy to iOS device

**Same verification as Android**

---

## Step 9: Test Crossplay (Mobile + Desktop)

### Setup

- **Server**: PC or cloud
- **Client 1**: PC desktop
- **Client 2**: Mobile device or PC with `ForceMobileInput`

### Gameplay Test

1. Both clients connect to server
2. Desktop client: enters gameplay
3. Mobile client: enters gameplay
4. **Verify**:
   - ✅ Both see each other
   - ✅ Desktop uses keyboard/mouse (no mobile UI)
   - ✅ Mobile uses touch controls (mobile UI visible)
   - ✅ Both can fight, shoot, etc.
   - ✅ Server sees both players correctly
   - ✅ No lag or desync issues

---

## Step 10: Troubleshooting Checklist

### Mobile Controls Not Appearing

```csharp
// Debug: Check in any MonoBehaviour
void DebugMobileState()
{
    Debug.Log($"Is Mobile Device: {InputSystemManager.IsMobileDevice}");
    Debug.Log($"GameSettings Mobile: {GameSettings.Instance.IsCurrentPlayerMobile}");
    Debug.Log($"Game State: {GameSettings.Instance.GameState}");
}
```

**If false**: Check `ForceMobileInput` or verify you're on actual mobile OS

**If not InGame**: Mobile controls only show during gameplay, not in menus

### Touch Input Not Working

1. Verify `TouchScreenBehaviour` is on UIDocument GameObject
2. Check console for errors in `TouchScreenBehaviour.OnEnable()`
3. Verify UXML element names match exactly

### Server Doesn't Know Client is Mobile

```csharp
// Check RPC was sent correctly
// In ClientGameSystem, add debug:
Debug.Log($"Sending mobile device: {InputSystemManager.IsMobileDevice}");

// On server, in ServerGameSystem:
Debug.Log($"Received mobile device: {request.IsMobileDevice}");
```

### Controls Show on Wrong Platform

- If mobile UI shows on desktop: uncheck `ForceMobileInput`
- If mobile UI doesn't show on mobile: verify iOS/Android build settings
- If spectator UI wrong: check `GameSettings.SpectatorToggle` state

---

## Step 11: Performance Optimization

### If experiencing lag on mobile:

1. **Reduce joystick update rate**: In `MobileGamepadState`, add debouncing
2. **Reduce UI complexity**: Simplify button styles/colors
3. **Enable burst compilation**: Ensure `[BurstCompile]` on systems
4. **Profile in Profiler**: Use Unity Profiler to find bottlenecks

### Memory profiling:
```csharp
// Check memory used by mobile components
var query = EntityManager.CreateEntityQuery(typeof(MobileInputState));
Debug.Log($"Players with MobileInputState: {query.CalculateEntityCount()}");
```

---

## Step 12: Final Checklist Before Release

- [ ] Compiled without errors
- [ ] PC multiplayer works
- [ ] Mobile multiplayer works
- [ ] Crossplay works (mobile + PC together)
- [ ] All control buttons functional
- [ ] Weapon switching works
- [ ] Aiming works
- [ ] Jumping works
- [ ] Mobile controls hide correctly on menus
- [ ] Mobile controls show/hide with pause
- [ ] Performance is acceptable on mobile
- [ ] No network errors
- [ ] UI elements properly positioned
- [ ] Touch is responsive (<100ms latency)
- [ ] Documentation read and understood

---

## Common Questions

### Q: Can mobile players talk to PC players?
**A**: Yes! They're on the same server, same game logic. Only input method differs.

### Q: Does mobile need different gameplay code?
**A**: No! Both platforms use the same `FirstPersonPlayerInputsSystem`. Only input source differs.

### Q: Can I change mobile control layout?
**A**: Yes! Modify UXML layout and update element positions/sizes as needed.

### Q: How do I adjust button sensitivity?
**A**: Look Sensitivity is in `GameSettings`. Same for mobile and desktop.

### Q: What if I want gamepad support on mobile?
**A**: The input system already supports gamepads. Mobile players with controllers can use them instead of touch.

### Q: Can I detect platform in gameplay code?
**A**: Yes! Query for `MobileInputState`:
```csharp
foreach (var mobileState in SystemAPI.Query<MobileInputState>())
{
    if (mobileState.IsMobile) { /* mobile player */ }
}
```

---

## Next Steps

1. **Read**: `MOBILE_GAMEPLAY_GUIDE.md` - full architecture explanation
2. **Read**: `MOBILE_UI_SETUP.md` - UI element reference
3. **Test**: Follow steps 5-12 above
4. **Deploy**: Build to mobile platforms
5. **Monitor**: Track crossplay usage and performance

---

## Support

If you encounter issues:

1. Check troubleshooting section (Step 10)
2. Review documentation files
3. Check Unity console for errors
4. Verify all files were modified correctly
5. Run Entities Debugger to inspect component state

