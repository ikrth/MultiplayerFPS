# Mobile UI Setup - Quick Reference

## UXML Structure Required

Your gameplay scene's UIDocument must include this exact structure for mobile controls to work:

```xml
<?xml version="1.0" encoding="utf-8"?>
<ui:UXML
    xmlns:ui="UnityEngine.UIElements"
    xmlns:uie="UnityEditor.UIElements"
>
    <!-- Main mobile controls panel -->
    <ui:VisualElement name="MobileControls" style="position: absolute; width: 100%; height: 100%; pointer-events: auto;">
        
        <!-- LEFT JOYSTICK - Movement Control -->
        <ui:VisualElement name="JoystickMove" style="position: absolute; left: 20px; bottom: 20px; width: 200px; height: 200px; background-color: rgba(255, 255, 255, 0.2); border-radius: 100px;">
            <ui:VisualElement name="Stick" style="position: absolute; width: 60px; height: 60px; background-color: rgba(255, 255, 255, 0.6); border-radius: 30px; left: 50%; top: 50%; translate: -50% -50%;"/>
        </ui:VisualElement>

        <!-- RIGHT JOYSTICK - Look Control -->
        <ui:VisualElement name="JoystickLook" style="position: absolute; right: 20px; bottom: 20px; width: 200px; height: 200px; background-color: rgba(255, 255, 255, 0.2); border-radius: 100px;">
            <ui:VisualElement name="Stick" style="position: absolute; width: 60px; height: 60px; background-color: rgba(255, 255, 255, 0.6); border-radius: 30px; left: 50%; top: 50%; translate: -50% -50%;"/>
        </ui:VisualElement>

        <!-- ACTION BUTTONS - Right side -->
        <ui:VisualElement style="position: absolute; right: 20px; top: 50%; translate: 0 -50%; display: flex; flex-direction: column; gap: 20px;">
            <!-- Jump Button -->
            <ui:Button name="ButtonJump" text="JUMP" style="width: 70px; height: 70px; background-color: rgba(100, 200, 100, 0.8); border-radius: 35px; font-size: 12px; font-weight: bold;"/>
            
            <!-- Shoot Button -->
            <ui:Button name="ButtonShoot" text="FIRE" style="width: 70px; height: 70px; background-color: rgba(255, 100, 100, 0.8); border-radius: 35px; font-size: 12px; font-weight: bold;"/>
            
            <!-- Aim Toggle -->
            <ui:Toggle name="ButtonAim" label="AIM" style="width: 70px; height: 70px; background-color: rgba(100, 150, 255, 0.8); border-radius: 35px;"/>
        </ui:VisualElement>

        <!-- WEAPON SWITCHING - Player only -->
        <ui:VisualElement name="PlayerContainer" style="position: absolute; left: 50%; top: 20px; translate: -50% 0; display: flex; flex-direction: row; gap: 10px;">
            <ui:Button name="ButtonUp" text="↑" style="width: 50px; height: 50px; background-color: rgba(200, 200, 50, 0.8); border-radius: 25px; font-size: 20px; font-weight: bold;"/>
            <ui:Button name="ButtonDown" text="↓" style="width: 50px; height: 50px; background-color: rgba(200, 200, 50, 0.8); border-radius: 25px; font-size: 20px; font-weight: bold;"/>
        </ui:VisualElement>

        <!-- MENU BUTTON - Top left -->
        <ui:Button name="ButtonMenu" text="MENU" style="position: absolute; left: 20px; top: 20px; width: 60px; height: 60px; background-color: rgba(150, 150, 150, 0.8); border-radius: 30px; font-size: 12px; font-weight: bold;"/>

        <!-- SPECTATOR CONTROLS - Spectator only -->
        <ui:VisualElement name="SpectatorContainer" style="position: absolute; right: 20px; top: 20px; display: flex; flex-direction: column; gap: 10px;">
            <ui:Button name="ButtonUp" text="UP" style="width: 60px; height: 40px; background-color: rgba(150, 200, 255, 0.8); border-radius: 5px; font-size: 10px;"/>
            <ui:Button name="ButtonDown" text="DOWN" style="width: 60px; height: 40px; background-color: rgba(150, 200, 255, 0.8); border-radius: 5px; font-size: 10px;"/>
        </ui:VisualElement>

    </ui:VisualElement>
</ui:UXML>
```

---

## Critical Element Names

These names **MUST** match exactly or mobile controls will fail:

| UI Element Name | Purpose | Type | Required |
|---|---|---|---|
| `JoystickMove` | Left movement stick container | VisualElement | ✅ YES |
| `JoystickLook` | Right looking stick container | VisualElement | ✅ YES |
| `ButtonJump` | Jump action | PressedButton | ✅ YES |
| `ButtonShoot` | Fire weapon | PressedButton | ✅ YES |
| `ButtonAim` | Aiming toggle | Toggle | ✅ YES |
| `ButtonMenu` | Pause menu | PressedButton | ✅ YES |
| `ButtonUp` | Scroll up (weapons) | PressedButton | ✅ YES |
| `ButtonDown` | Scroll down (weapons) | PressedButton | ✅ YES |
| `PlayerContainer` | Weapon buttons wrapper | VisualElement | ✅ YES |
| `SpectatorContainer` | Spectator-only controls | VisualElement | ✅ YES |

### Stick Child Element
Inside each Joystick container, you **MUST** have a child VisualElement named:
```
<VisualElement name="Stick" ... />
```

---

## CSS/Style Classes (Optional)

Add these to your stylesheet for quick styling:

```uss
.mobile-controls {
    position: absolute;
    width: 100%;
    height: 100%;
    pointer-events: auto;
}

.joystick-container {
    position: absolute;
    width: 200px;
    height: 200px;
    background-color: rgba(255, 255, 255, 0.2);
    border-radius: 100px;
    justify-content: center;
    align-items: center;
}

.joystick-stick {
    width: 60px;
    height: 60px;
    background-color: rgba(255, 255, 255, 0.6);
    border-radius: 30px;
}

.action-button {
    width: 70px;
    height: 70px;
    border-radius: 35px;
    font-weight: bold;
    justify-content: center;
    align-items: center;
}

.action-button:hover {
    background-color: rgba(255, 255, 255, 0.95);
}

.button-jump {
    background-color: rgba(100, 200, 100, 0.8);
}

.button-shoot {
    background-color: rgba(255, 100, 100, 0.8);
}

.button-aim {
    background-color: rgba(100, 150, 255, 0.8);
}

.button-weapon {
    background-color: rgba(200, 200, 50, 0.8);
    width: 50px;
    height: 50px;
    border-radius: 25px;
}

.button-menu {
    background-color: rgba(150, 150, 150, 0.8);
    width: 60px;
    height: 60px;
    border-radius: 30px;
}

.button-spectator {
    background-color: rgba(150, 200, 255, 0.8);
    width: 60px;
    height: 40px;
}
```

---

## Integration with Existing GameplayUI

If you already have a GameplayUI UXML, add this to your root element:

```xml
<!-- Add to your existing gameplay UI root -->
<ui:VisualElement name="MobileControlsOverlay">
    <!-- Insert the mobile controls structure from above -->
</ui:VisualElement>
```

### Important: Display Binding

The mobile controls container automatically binds its visibility to:
```
GameSettings.MobileControlsVisibility
```

This means:
- ✅ Shows when: Mobile device + InGame state
- ❌ Hides when: Desktop + InGame, or any Loading/Menu state

**You don't need to manually set visibility** - it's automatic!

---

## Testing Checklist

Before building to mobile, verify:

- [ ] All element names in UXML match table above
- [ ] Each joystick container has a child `<Stick>` element
- [ ] `MobileGamepadBehaviour` script is attached to UIDocument GameObject
- [ ] `TouchScreenBehaviour` script is attached to same GameObject
- [ ] UXML file is referenced in UIDocument inspector
- [ ] Game runs on desktop with `ForceMobileInput` enabled
- [ ] Mobile controls appear after entering gameplay
- [ ] Both joysticks respond to touch/drag
- [ ] Buttons respond to press
- [ ] Controls disappear in menu/loading screens
- [ ] Player movement works from joystick input
- [ ] Looking/camera movement works from right joystick
- [ ] Jump, shoot, aim buttons work
- [ ] Weapon switching buttons work (Up/Down)

---

## Common Issues & Fixes

### Controls Not Appearing
**Problem**: Mobile controls invisible
**Solution**: 
1. Verify `GameSettings.IsCurrentPlayerMobile == true`
2. Check `GameSettings.GameState == GlobalGameState.InGame`
3. Inspect UXML element names - they're case-sensitive!

### Joystick Not Responding
**Problem**: Touch doesn't move stick
**Solution**:
1. Confirm `Stick` child element exists inside container
2. Verify `MobileGamepadBehaviour` is enabled
3. Check pointer-events not blocked by another UI element

### Button Not Responding
**Problem**: Touch on button doesn't work
**Solution**:
1. Verify button name matches exactly (case-sensitive)
2. Ensure button is inside the main MobileControls element
3. Check it's not hidden behind other UI

### Both Mobile & Desktop UI Showing
**Problem**: Both control schemes visible
**Solution**:
1. Disable `ForceMobileInput` flag on InputSystemManager
2. Check GameSettings.IsCurrentPlayerMobile flag
3. Remove desktop UI during mobile gameplay

---

## Touch Input Mapping

| Touch Action | Maps To | Control |
|---|---|---|
| Touch & drag left joystick | Movement | WASD |
| Touch & drag right joystick | Camera look | Mouse delta |
| Press Jump button | Jump | Space |
| Press & hold Shoot | Fire weapon | LMB |
| Press Aim button | Aim | RMB |
| Press Up button | Weapon up | Scroll Up |
| Press Down button | Weapon down | Scroll Down |
| Press Menu button | Pause | ESC |

---

## Performance Tips

1. **Reduce UI update frequency**: Less frequent joystick position updates
2. **Use simple colors**: Avoid complex gradients
3. **Disable shadows on buttons**: Lighter UI rendering
4. **Use opacity instead of visibility**: Better performance for show/hide
5. **Cache element references**: Avoid repeated Q<>() queries

---

## Advanced Customization

### Change Button Size
```xml
<ui:Button name="ButtonJump" style="width: 100px; height: 100px;" />
```

### Move Joystick Position
```xml
<ui:VisualElement name="JoystickMove" style="left: 50px; bottom: 50px;" />
```

### Change Button Color
```xml
<ui:Button name="ButtonShoot" style="background-color: rgba(255, 0, 0, 1.0);" />
```

### Add Button Labels
```xml
<ui:Button name="ButtonJump">
    <ui:Label text="JUMP" style="font-size: 16px; color: white;" />
</ui:Button>
```

