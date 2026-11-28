namespace BombBoy.Models.Iterator;

/// <summary>
/// Custom Iterator interface defining standard traversal operations across game collections.
/// </summary>
public interface IGameIterator<out T>
{
    bool HasNext();
    T Next();
    void Reset();
}
