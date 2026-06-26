using Microsoft.Xna.Framework.Input;

namespace TheWarioHop;

public static class InputManager
{
    private static KeyboardState _currentKeyState;
    private static KeyboardState _previousKeyState;

    
    public static void Update()
    {
        _previousKeyState = _currentKeyState;
        _currentKeyState = Keyboard.GetState();
    }

    
    public static bool IsKeyPressed(Keys key)
    {
        return _currentKeyState.IsKeyDown(key) && _previousKeyState.IsKeyUp(key);
    }

    
    public static bool IsKeyHeld(Keys key)
    {
        return _currentKeyState.IsKeyDown(key);
    }
}