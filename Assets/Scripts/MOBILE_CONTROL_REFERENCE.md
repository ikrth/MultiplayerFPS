# Mobile Control Layout - Visual Reference

## Mobile Control Positions

```
┌─────────────────────────────────────────────────────────────────┐
│                                                                 │
│  [MENU]                                                [↑]  [↓]  │
│                                                                 │
│                                                                 │
│                                     ┌──────────────────────┐   │
│  ┌──────────────────────┐          │ JUMP                 │   │
│  │   MOVE STICK        │          ├──────────────────────┤   │
│  │  (left joystick)    │          │ FIRE                 │   │
│  │                      │          ├──────────────────────┤   │
│  │   ◉ (draggable)     │          │ AIM                  │   │
│  │                      │          └──────────────────────┘   │
│  │  (WASD equivalent)  │                                      │
│  └──────────────────────┘                                      │
│                                                                 │
│                                                                 │
│  ┌──────────────────────┐                                      │
│  │   LOOK STICK        │                                      │
│  │  (right joystick)   │                                      │
│  │                      │                                      │
│  │   ◉ (draggable)     │                                      │
│  │                      │                                      │
│  │  (Mouse look equiv) │                                      │
│  └──────────────────────┘                                      │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## Element Positions & Sizes

### Left Joystick (Movement)
- **Position**: Bottom-left corner
- **Size**: 200x200 px
- **Stick Size**: 60x60 px
- **Deadzone**: Inner 20% radius
- **Output**: -1 to 1 on X & Y axis (like WASD)

### Right Joystick (Looking)
- **Position**: Bottom-right corner
- **Size**: 200x200 px
- **Stick Size**: 60x60 px
- **Deadzone**: Inner 20% radius
- **Output**: Delta movement (like mouse)

### Action Buttons (Right side, centered vertically)
- **JUMP Button**: 70x70 px
- **FIRE Button**: 70x70 px (below JUMP)
- **AIM Toggle**: 70x70 px (below FIRE)
- **Gap Between**: 20 px

### Weapon Switch Buttons (Top center)
- **Position**: Top-center of screen
- **UP Button**: 50x50 px
- **DOWN Button**: 50x50 px
- **Gap**: 10 px

### Menu Button (Top left)
- **Position**: Top-left corner
- **Size**: 60x60 px

### Spectator Controls (Top right, if spectator)
- **Position**: Top-right corner
- **UP Button**: 60x40 px
- **DOWN Button**: 60x40 px
- **Gap**: 10 px

---

## Color Scheme

| Control | Background Color | Style |
|---|---|---|
| Move Joystick | RGBA(255, 255, 255, 0.2) | Circular, 100px radius |
| Look Joystick | RGBA(255, 255, 255, 0.2) | Circular, 100px radius |
| Joystick Stick | RGBA(255, 255, 255, 0.6) | Circular, 30px radius |
| Jump Button | RGBA(100, 200, 100, 0.8) | Green |
| Fire Button | RGBA(255, 100, 100, 0.8) | Red |
| Aim Toggle | RGBA(100, 150, 255, 0.8) | Blue |
| Weapon Buttons | RGBA(200, 200, 50, 0.8) | Yellow |
| Menu Button | RGBA(150, 150, 150, 0.8) | Gray |

---

## Touch Interaction Map

### Left Joystick Touch Events
```
Touch Down → Stick center moves to touch position (clamped to radius)
     ↓
Touch Move → Stick follows touch position
     ↓
Touch Up → Stick returns to center, input resets to (0, 0)
```

### Right Joystick Touch Events
```
Same as left joystick, outputs movement delta
```

### Button Touch Events
```
Touch Down → Button pressed (state = 1)
     ↓
Touch Move (outside) → Button release (state = 0)
     ↓
Touch Up → Confirm button release (state = 0)
```

### Toggle Button Touch Events
```
Touch Down → Toggle pressed (state = !previous)
     ↓
Touch Up → Toggle state held (state remains)
(Release = button down on Fire button)
```

---

## Input Value Ranges

| Input | Min | Max | Neutral | Note |
|---|---|---|---|---|
| Move X | -1.0 | 1.0 | 0 | Left/Right |
| Move Y | -1.0 | 1.0 | 0 | Down/Up |
| Look X | -1.0 | 1.0 | 0 | Left/Right |
| Look Y | -1.0 | 1.0 | 0 | Up/Down |
| Jump | 0 | 1 | 0 | Boolean |
| Fire | 0 | 1 | 0 | Boolean |
| Aim | 0 | 1 | 0 | Boolean |
| Up | 0 | 1 | 0 | Boolean |
| Down | 0 | 1 | 0 | Boolean |
| Menu | 0 | 1 | 0 | Boolean |

---

## Opacity & State Changes

### Normal Gameplay
```
Mobile Controls Opacity: 100%
Display: FLEX (visible)
```

### Pause Menu Open
```
Mobile Controls Opacity: 50%
Display: FLEX (visible but faded)
```

### Loading Screen
```
Mobile Controls Opacity: N/A
Display: NONE (hidden)
```

### Main Menu
```
Mobile Controls Opacity: N/A
Display: NONE (hidden)
```

---

## Responsive Design

### Phone (360px width)
```
Joysticks: 150x150 px (reduced from 200)
Buttons: 50x50 px (reduced from 70)
Spacing: 10px (reduced from 20px)
```

### Tablet (768px width)
```
Joysticks: 200x200 px (default)
Buttons: 70x70 px (default)
Spacing: 20px (default)
```

### Large Tablet (1024px+)
```
Joysticks: 250x250 px (increased)
Buttons: 90x90 px (increased)
Spacing: 30px (increased)
```

---

## Touch Feedback (Optional Enhancements)

### Visual Feedback
```
Button Pressed → Change color to lighter shade
Joystick Touched → Stick changes color
Joystick Released → Stick fades back
```

### Haptic Feedback (Mobile)
```
Button Press → Light vibration (50ms)
Jump → Medium vibration (100ms)
Fire → Light pulse (50ms per shot)
Hit Received → Strong vibration (200ms)
```

---

## Gesture Support

### Single Touch (Supported)
- Joystick drag
- Button press
- Swipe (future: weapon select)

### Multi-Touch (Not Required)
- Two-finger zoom (can ignore)
- Three-finger menu (can ignore)

### Accessibility
- Tap-to-hold for sustained actions
- Double-tap for quick actions (future)
- Shake-to-reload (optional)

---

## Device Orientation

### Portrait Mode (Recommended)
```
Joysticks: Bottom corners
Buttons: Right side, centered
Menu: Top-left
Weapon buttons: Top-center
```

### Landscape Mode (Alternative)
```
Joysticks: Bottom-left and bottom-right
Buttons: Right side
Menu: Top-left
Weapon buttons: Top-center
(May require UI redesign)
```

### Rotation Handling
```
If screen rotates:
1. Pause game (optional)
2. Recalculate positions
3. Resume (touch areas update)
```

---

## Network Latency Considerations

### Input → Network → Server Latency
Typical: 50-150ms on mobile

### Compensation
- Client-side prediction active
- Joystick sensitivity adjustable
- Mobile input lag < 100ms target

### High Latency Areas
- Increase prediction window
- Add visual queue for network state
- Show latency indicator

---

## Accessibility Features

### Large Touch Targets
- Buttons: 70x70 px (minimum 44x44px)
- Joysticks: 200x200 px containers
- Padding between controls

### Contrast
- Light backgrounds with darker sticks
- Clear color differentiation (colors + shapes)
- No text-only labels

### Color Blind Support
- Don't use color alone for meaning
- Use shapes: Circle buttons, square buttons
- Add icons/symbols

### Screen Reader
- Add ARIA labels (UIElements auto-handles)
- Describe button purposes
- Announce state changes

---

## Performance Optimization Tips

### Rendering
```
Use simple shapes (no gradients initially)
Avoid animated backgrounds
Cache texture atlases
Use instancing for repeated elements
```

### Touch Processing
```
Debounce joystick updates (20ms minimum)
Batch input updates (frame-based)
Use spatial hashing for multi-touch
```

### Memory
```
Pre-allocate touch input buffers
Reuse position calculation objects
Cache control references
```

---

## Testing Layout on Different Screens

| Device | Resolution | Safe Area | Notes |
|---|---|---|---|
| iPhone 12 mini | 1080x2340 | 1080x2265 | Smaller, notch |
| iPhone 13 | 1170x2532 | 1170x2457 | Standard |
| Samsung S21 | 1440x3200 | 1440x3125 | Larger |
| iPad (9th gen) | 2160x1620 | 2160x1594 | Tablet portrait |
| iPad Pro 12.9" | 2732x2048 | 2732x2022 | Large tablet |

---

## Debug Overlay (Optional)

Enable on-screen debug info:
```
┌─────────────────────────────────┐
│ FPS: 60                         │
│ Network: 45ms ping              │
│ Input: Move(0.5, -0.3)          │
│ Platform: Mobile (Android)      │
│ Players: 4                      │
│ Device: Phone (1080x2340)       │
└─────────────────────────────────┘
```

Add to GameSettings for diagnostic overlay in gameplay.

---

## Quick Copy/Paste UXML

For easy implementation, here's minimal UXML:

```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements">
    <ui:VisualElement name="MobileControls" 
        style="position: absolute; width: 100%; height: 100%; pointer-events: auto;">
        <ui:VisualElement name="JoystickMove" 
            style="position: absolute; left: 20px; bottom: 20px; width: 200px; height: 200px;">
            <ui:VisualElement name="Stick" 
                style="width: 60px; height: 60px; position: absolute; left: 50%; top: 50%; translate: -50% -50%;"/>
        </ui:VisualElement>
        <!-- ... rest of elements ... -->
    </ui:VisualElement>
</ui:UXML>
```

See MOBILE_UI_SETUP.md for complete template.

