using UnityEngine;
using UnityEngine.InputSystem;

public static class InputHandler
{
    private const float GamepadDeadzone = 0.12f;

    /// <summary>
    /// Lit l'entrée de mouvement (clavier + manette)
    /// Retourne un vecteur normalisé entre -1 et 1
    /// </summary>
    public static Vector2 GetMoveInput()
    {
        Vector2 keyboardInput = GetKeyboardMoveInput();
        Vector2 gamepadInput = GetGamepadMoveInput();

        // Préfère l'input le plus fort
        return gamepadInput.sqrMagnitude > keyboardInput.sqrMagnitude ? gamepadInput : keyboardInput;
    }

    private static Vector2 GetKeyboardMoveInput()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current == null)
            return input;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            input.x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            input.x += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            input.y -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            input.y += 1f;

        return Vector2.ClampMagnitude(input, 1f);
    }

    private static Vector2 GetGamepadMoveInput()
    {
        if (Gamepad.current == null)
            return Vector2.zero;

        Vector2 stickInput = Gamepad.current.leftStick.ReadValue();
        
        // Appliquer deadzone
        if (stickInput.magnitude < GamepadDeadzone)
            return Vector2.zero;

        return Vector2.ClampMagnitude(stickInput, 1f);
    }

    /// <summary>
    /// Retourne l'input de zoom depuis le D-Pad (haut/bas)
    /// </summary>
    public static float GetZoomInput()
    {
        if (Gamepad.current == null)
            return 0f;

        Vector2 dpad = Gamepad.current.dpad.ReadValue();
        return dpad.y;
    }
}
