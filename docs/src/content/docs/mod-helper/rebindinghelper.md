---
title: Rebinding Helper
description: Register rebindable keyboard, mouse, and gamepad inputs
sidebar:
  badge: 
    text: New!
    variant: success
---

# ModHelper.RebindingHelper

Used to create custom inputs with default keyboard, mouse, and controller bindings that the player can change and save in your mod's options menu.

## RegisterRebindable

Registers an input and returns an `InputConsts.InputCommandType` which you can pass to `InputLibrary.GetInputCommand`.

Must be called in `Start()`. The input will automatically appear in your mod's options menu. The name of each rebind must be unique within your mod. The name is also part of the saved input's identifier, so keep it the same between versions.

```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public InputConsts.InputCommandType rebindButton;

    public void Start() {
        rebindButton = ModHelper.RebindingHelper.RegisterRebindable("Test Button", "Tooltip", Key.Z, GamepadBinding.LeftShoulder, false);
    }
}
```

The boolean argument determines whether the input is an axis (true) or a button (false). You can optionally pass a pressed threshold as the last argument, which defaults to 0.4.

You can also register two bindings for a positive and negative input, or use `MouseBinding` instead of `Key`.

### Overloads

```csharp
InputConsts.InputCommandType RegisterRebindable(string name, string tooltip, Key keyboardKeybind, GamepadBinding gamepadKeybind, bool axis, float pressedThreshold = 0.4f);

InputConsts.InputCommandType RegisterRebindable(string name, string tooltip, MouseBinding mouseKeybind, GamepadBinding gamepadKeybind, bool axis, float pressedThreshold = 0.4f);

InputConsts.InputCommandType RegisterRebindable(string name, string tooltip, Key positiveKeyboardKeybind, GamepadBinding positiveGamepadKeybind, Key negativeKeyboardKeybind, GamepadBinding negativeGamepadKeybind, bool axis, float pressedThreshold = 0.4f);

InputConsts.InputCommandType RegisterRebindable(string name, string tooltip, MouseBinding positiveMouseKeybind, GamepadBinding positiveGamepadKeybind, MouseBinding negativeMouseKeybind, GamepadBinding negativeGamepadKeybind, bool axis, float pressedThreshold = 0.4f);
```

`Key` is from `UnityEngine.InputSystem`. `MouseBinding` and `GamepadBinding` are from `OWML.Common.Enums`.

Use `Key.None`, `MouseBinding.None`, or `GamepadBinding.None` if you don't want to assign a default binding for that input.

### Keyboard Bindings

- `A` through `Z`
- `Digit0` through `Digit9`
- `Space`, `Enter`, `Tab`, `Backspace`, `Escape`
- `Backquote`, `Quote`, `Semicolon`, `Comma`, `Period`, `Slash`, `Backslash`, `LeftBracket`, `RightBracket`, `Minus`, `Equals`
- `LeftShift`, `RightShift`, `LeftCtrl`, `RightCtrl`, `LeftAlt`, `RightAlt`
- `LeftArrow`, `RightArrow`, `UpArrow`, `DownArrow`
- `PageUp`, `PageDown`, `Home`, `End`, `Insert`, `Delete`
- `Numpad0` through `Numpad9`
- `NumpadEnter`, `NumpadDivide`, `NumpadMultiply`, `NumpadPlus`, `NumpadMinus`, `NumpadPeriod`, `NumpadEquals`
- `F1` through `F12`
- `None`

### Mouse Bindings

- `Left`, `Right`, `Middle`, `Back`, `Forward`
- `DeltaUp`, `DeltaDown`, `DeltaLeft`, `DeltaRight`
- `ScrollUp`, `ScrollDown`, `ScrollLeft`, `ScrollRight`
- `None`

### Gamepad Bindings

- `DPadUp`, `DPadDown`, `DPadLeft`, `DPadRight`
- `UpButton` (Y/Triangle), `DownButton` (A/Cross), `LeftButton` (X/Square), `RightButton` (B/Circle)
- `LeftStickClick`, `RightStickClick`
- `LeftStickLeft`, `LeftStickRight`, `LeftStickUp`, `LeftStickDown`
- `RightStickLeft`, `RightStickRight`, `RightStickUp`, `RightStickDown`
- `LeftShoulder`, `RightShoulder`, `LeftTrigger`, `RightTrigger`
- `Start`, `Select`, `Share`, `SystemButton` (depending on controller support)
- `None`

## RegisterComposite

Combines two registered dual inputs into a single 2D input. The X axis is passed first, then the Y axis. A composite doesn't show up in the rebinding menu, since the two individual inputs can be rebound instead.

```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public InputConsts.InputCommandType rebindX;
    public InputConsts.InputCommandType rebindY;
    public InputConsts.InputCommandType rebindComposite;

    public void Start() {
        rebindX = ModHelper.RebindingHelper.RegisterRebindable("Test X", "X Tooltip", Key.D, GamepadBinding.LeftStickRight, Key.A, GamepadBinding.LeftStickLeft, true);
        ModHelper.RebindingHelper.FlipImages(rebindX);

        rebindY = ModHelper.RebindingHelper.RegisterRebindable("Test Y", "Y Tooltip", Key.W, GamepadBinding.LeftStickUp, Key.S, GamepadBinding.LeftStickDown, true);
        rebindComposite = ModHelper.RebindingHelper.RegisterComposite("Test Composite Axis", rebindX, rebindY);
    }
}
```

Use `OWInput.GetAxisValue(InputLibrary.GetInputCommand(rebindComposite))` to get the 2D input value.

## FlipImages

Flips the images for the positive and negative bindings in the rebinding menu. This is useful for X axes, where the negative binding is left and the positive binding is right. It does not affect the value of the input.

Can be passed either a registered `InputCommandType` or its `RebindableID`.

```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public void Start() {
        var rebindX = ModHelper.RebindingHelper.RegisterRebindable("Test X", "X Tooltip", Key.D, GamepadBinding.LeftStickRight, Key.A, GamepadBinding.LeftStickLeft, true);
        ModHelper.RebindingHelper.FlipImages(rebindX);
    }
}
```

## Getting An Input's Value

To retrieve an input value you first retrieve the command associated with the input, then get the value from the command. Use the input command types you registered in `Start()` in the examples above.

For button or axis inputs:
```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public InputConsts.InputCommandType rebindButton;

    public void Update() {
        var command = InputLibrary.GetInputCommand(rebindButton);
        if (command == null) return;

        var val = OWInput.GetValue(command);
    }
}
```

For composite inputs:
```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public InputConsts.InputCommandType rebindComposite;

    public void Update() {
        var command = InputLibrary.GetInputCommand(rebindComposite);
        if (command == null) return;

        var val = OWInput.GetAxisValue(command);
    }
}
```

For buttons, you can also use `OWInput.IsPressed(command)` to check if the button is held, `OWInput.IsNewlyPressed(command)` to check if it was just pressed, and `OWInput.IsNewlyReleased(command)` to check if it was just released.

## Types of Input

The following table shows typical behavior for different input types. The exact behavior of triggers and sticks can depend on the game's input processing and deadzone settings.

| Axis/Button | Single/Dual | Example Binding | Pressed Threshold | GetValue Behaviour | OWInput.IsPressed Behaviour | 
| ----------- | ----------- | --------------- | ------------------| ------------------ | --------------------------- |
| Button      | Single      | Z                  | Default (0.4) | 0 when not pressed, 1 pressed.                                                                           | Same as GetValue. |
| Button      | Single      | RT                 | Default (0.4) | 0 when trigger is not pressed, and remaining 0 until roughly half pressed, depending on deadzone config. | Returns false until the value exceeds the deadzone value, which is roughly 0.5. |
| Button      | Single      | RT                 | 0.7           | 0 when trigger is not pressed, and remaining 0 until roughly half pressed, depending on deadzone config. | Returns false until the value exceeds 0.7. |
| Axis        | Single      | Z                  | Default (0.4) | 0 when not pressed, 1 pressed.                                                                           | Same as GetValue. |
| Axis        | Single      | RT                 | Default (0.4) | 0 when trigger is not pressed, increases as soon as trigger is pressed until 1.                          | Returns false if value is under 0.4, true if 0.4 or above. |
| Axis        | Single      | RT                 | 0.7           | 0 when trigger is not pressed, increases as soon as trigger is pressed until 1.                          | Returns false if value is under 0.7, true if 0.7 or above. |
| Button      | Dual        | Z, X               | Default (0.4) | 0 when neither or both pressed, 1 when Z pressed, -1 when X pressed.                                     | False when neither or both pressed, true if one pressed. |
| Button      | Dual        | LT, RT             | Default (0.4) | 0 when trigger is not pressed, and remaining 0 until roughly half pressed, depending on deadzone config. | Returns false until the value exceeds the deadzone value, which is roughly 0.5. |
| Button      | Dual        | LT, RT             | 0.7           | 0 when trigger is not pressed, and remaining 0 until roughly half pressed, depending on deadzone config. | Returns false until the value exceeds 0.7. |
| Axis        | Dual        | Z, X               | Default (0.4) | 0 when neither or both pressed, 1 when Z pressed, -1 when X pressed.                                     | False when neither or both pressed, true if one pressed. |
| Axis        | Dual        | LT, RT             | Default (0.4) | 0 when trigger is not pressed. LT increases to 1, RT decreases to -1.                                    | Returns false if value is under 0.4, true if 0.4 or above. |
| Axis        | Dual        | LT, RT             | 0.7           | 0 when trigger is not pressed. LT increases to 1, RT decreases to -1.                                    | Returns false if value is under 0.7, true if 0.7 or above. |

### Axis vs Button

A button input is for inputs that are either on or off, and need no precision inbetween. This would include jumping, tool usage, interaction, etc. Button inputs are usually not bound to triggers or joysticks, but can be - their behaviour in these situations is complicated.

Axis inputs are designed for inputs that need precision, rather than just on or off. This would include zooming in or out, movement, or any other control usually bound to triggers or joysticks. Axis inputs can also be bound to normal buttons however.

### Single vs Dual

A single input has one binding per control scheme, and usually has a value between 0 and 1.

A dual input has two bindings per control scheme, one for the positive direction and one for the negative direction. The positive binding is passed first when registering the input. For example, D and the stick tilted to the right would be positive, and A and the stick tilted to the left would be negative. When neither or both keys are pressed, the value is 0.

For horizontal inputs, use [FlipImages](#flipimages) to display the negative binding on the left and the positive binding on the right.

### Composite

Composite inputs combine two dual inputs into one 2D axis. For example, you can combine the horizontal (A/D) and vertical (W/S) axes to create a movement input.

Both of the individual axes can still be used on their own. See [RegisterComposite](#registercomposite) for how to create a composite input.

## Rebindables

A list of all the rebindable inputs registered by your mod, containing their `RebindableID`, name, and tooltip. Composite inputs are not included in this list.

You can use this to add your rebindable inputs to a custom options menu. The ID used to create a rebinding control is separate from the command type used to read the input.

```csharp title="MyCoolMod.cs"
public class MyCoolMod : ModBehaviour {
    public void Start() {
        ModHelper.RebindingHelper.RegisterRebindable("Test Button", "Tooltip", Key.Z, GamepadBinding.LeftShoulder, false);
    }

    public override void SetupOptionsMenu(IOptionsMenuManager optionsManager) {
        var (menu, button) = optionsManager.CreateStandardTab("MY INPUTS");

        foreach (var rebind in ModHelper.RebindingHelper.Rebindables) {
            optionsManager.CreateRebinding(menu, rebind.name, rebind.tooltip, rebind.id);
        }
    }
}
```

These inputs will still appear in your mod's normal options menu and both menus change the same bindings.
