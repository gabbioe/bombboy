namespace BombBoy.Models.Iterator;

/// <summary>
/// Custom Aggregate interface for game objects that expose an IGameIterator.
/// </summary>
public interface IGameAggregate<out T>
{
    IGameIterator<T> CreateIterator();
}
