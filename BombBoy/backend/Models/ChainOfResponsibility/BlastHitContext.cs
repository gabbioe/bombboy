using BombBoy.Models.GridEntities;
using BombBoy.Models.Memento;

namespace BombBoy.Models.ChainOfResponsibility;

/// <summary>
/// Request object passed along the Blast/Damage Chain of Responsibility.
/// </summary>
public sealed class BlastHitContext
{
    public Player Victim { get; }
    public Player? Attacker { get; }
    public Blast? Blast { get; }
    public Match Match { get; }
    public PlayerBuffCaretaker BuffCaretaker { get; }

    public int PreviousLives { get; set; }
    public bool VictimDied { get; set; }
    public bool Handled { get; set; }

    public BlastHitContext(
        Player victim,
        Player? attacker,
        Blast? blast,
        Match match,
        PlayerBuffCaretaker buffCaretaker)
    {
        Victim = victim;
        Attacker = attacker;
        Blast = blast;
        Match = match;
        BuffCaretaker = buffCaretaker;
        PreviousLives = victim.Lives;
    }
}
