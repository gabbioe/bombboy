using System;
using System.Collections.Generic;
using BombBoy.Models.Items;

namespace BombBoy.Models.Iterator;

/// <summary>
/// Traverses active items (weapons and power-ups) spawned on the map floor.
/// Supports optional coordinate filtering (e.g., finding items at a player's or explosion's tile for pickup/despawning).
/// </summary>
public sealed class ActiveMapItemIterator : IGameIterator<IItem>
{
    private readonly List<IItem> _itemsSnapshot;
    private readonly int? _filterX;
    private readonly int? _filterY;
    private int _currentIndex;

    public ActiveMapItemIterator(IEnumerable<IItem> items, int? filterX = null, int? filterY = null)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));
        _itemsSnapshot = new List<IItem>(items);
        _filterX = filterX;
        _filterY = filterY;
        Reset();
    }

    public void Reset()
    {
        _currentIndex = 0;
        AdvanceToNextMatching();
    }

    public bool HasNext() => _currentIndex < _itemsSnapshot.Count;

    public IItem Next()
    {
        if (!HasNext())
        {
            throw new InvalidOperationException("No more active map items in ActiveMapItemIterator.");
        }

        IItem current = _itemsSnapshot[_currentIndex];
        _currentIndex++;
        AdvanceToNextMatching();
        return current;
    }

    private void AdvanceToNextMatching()
    {
        while (_currentIndex < _itemsSnapshot.Count)
        {
            var candidate = _itemsSnapshot[_currentIndex];
            bool matchesX = !_filterX.HasValue || candidate.X == _filterX.Value;
            bool matchesY = !_filterY.HasValue || candidate.Y == _filterY.Value;

            if (matchesX && matchesY)
            {
                return;
            }

            _currentIndex++;
        }
    }
}
