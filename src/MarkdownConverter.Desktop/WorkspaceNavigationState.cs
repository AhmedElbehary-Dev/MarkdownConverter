using System;
using System.Collections.Generic;

namespace MarkdownConverter.Desktop;

public sealed class WorkspaceNavigationState
{
    private readonly List<string> _history = [];
    private int _position = -1;

    public string? CurrentRoute => _position >= 0 ? _history[_position] : null;

    public bool CanGoBack => _position > 0;

    public IReadOnlyList<string> History => _history.AsReadOnly();

    public bool Navigate(string route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route);
        if (string.Equals(CurrentRoute, route, StringComparison.Ordinal))
        {
            return false;
        }

        if (_position + 1 < _history.Count)
        {
            _history.RemoveRange(_position + 1, _history.Count - _position - 1);
        }

        _history.Add(route);
        _position = _history.Count - 1;
        return true;
    }

    public bool GoBack()
    {
        if (!CanGoBack)
        {
            return false;
        }

        _position--;
        return true;
    }
}
