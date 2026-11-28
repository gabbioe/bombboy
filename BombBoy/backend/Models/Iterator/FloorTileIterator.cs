using System;
using BombBoy.Models.Tiles;

namespace BombBoy.Models.Iterator;

/// <summary>
/// Traverses the 2D Map grid and yields only walkable empty floor tiles ("Tile")
/// where random items (power-ups and weapons) are allowed to spawn.
/// </summary>
public sealed class FloorTileIterator : IGameIterator<(int X, int Y, BasicTile Tile)>
{
    private readonly Map _map;
    private int _currentX;
    private int _currentY;
    private (int X, int Y, BasicTile Tile)? _nextFloorTile;

    public FloorTileIterator(Map map)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        Reset();
    }

    public void Reset()
    {
        _currentX = 1;
        _currentY = 1;
        AdvanceToNextFloorTile();
    }

    public bool HasNext() => _nextFloorTile.HasValue;

    public (int X, int Y, BasicTile Tile) Next()
    {
        if (!_nextFloorTile.HasValue)
        {
            throw new InvalidOperationException("No more floor tiles available in FloorTileIterator.");
        }

        var current = _nextFloorTile.Value;
        AdvanceToNextFloorTile();
        return current;
    }

    private void AdvanceToNextFloorTile()
    {
        _nextFloorTile = null;
        int maxX = _map.GetX() - 1;
        int maxY = _map.GetY() - 1;

        while (_currentX < maxX)
        {
            while (_currentY < maxY)
            {
                int x = _currentX;
                int y = _currentY;
                _currentY++;

                var tile = _map.GetTile(x, y);
                if (tile != null && tile.Type == "Tile")
                {
                    _nextFloorTile = (x, y, tile);
                    return;
                }
            }

            _currentX++;
            _currentY = 1;
        }
    }
}
