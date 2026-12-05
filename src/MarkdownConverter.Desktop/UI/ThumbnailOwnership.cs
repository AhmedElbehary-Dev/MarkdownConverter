using System;
using System.Collections.Generic;
using System.Linq;

namespace MarkdownConverter.Desktop.UI;

internal sealed class ThumbnailOwnership<TItem> : IDisposable where TItem : class
{
    private readonly HashSet<TItem> _items = [];
    private readonly Func<TItem, IDisposable?> _getResource;
    private readonly Action<TItem, IDisposable?> _setResource;
    private readonly Func<TItem, IDisposable?> _createResource;

    public ThumbnailOwnership(
        Func<TItem, IDisposable?> getResource,
        Action<TItem, IDisposable?> setResource,
        Func<TItem, IDisposable?> createResource)
    {
        _getResource = getResource;
        _setResource = setResource;
        _createResource = createResource;
    }

    public void Reconcile(IEnumerable<TItem> currentItems)
    {
        var current = new HashSet<TItem>(currentItems);
        foreach (var removed in _items.Except(current).ToArray())
        {
            _getResource(removed)?.Dispose();
            _setResource(removed, null);
            _items.Remove(removed);
        }

        foreach (var item in current)
        {
            _items.Add(item);
            if (_getResource(item) is null && _createResource(item) is { } resource)
                _setResource(item, resource);
        }
    }

    public void Dispose()
    {
        foreach (var item in _items)
        {
            _getResource(item)?.Dispose();
            _setResource(item, null);
        }
        _items.Clear();
    }
}
