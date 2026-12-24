using System;
using System.Collections.Generic;

public enum WindowType
{
    MainMenu,
    Lobby,
    Settings,
    Gameplay
}

public sealed class WindowNavigation<T>
{
    private readonly Stack<T> history = new();

    public bool CanGoBack => history.Count > 0;
    public event Action<T> WindowChanged;

    public void Open(T from, T to)
    {
        history.Push(from);
        WindowChanged?.Invoke(to);
    }

    public void Back()
    {
        var previous = history.Pop();
        WindowChanged?.Invoke(previous);
    }

    public void Reset(T root)
    {
        history.Clear();
        WindowChanged?.Invoke(root);
    }

    public void SetReturnWindow(T returnTo)
    {
        history.Clear();
        history.Push(returnTo);
    }
}
