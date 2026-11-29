namespace BombBoy.Models.Interpreter;

/// <summary>
/// TerminalExpression: Bridges cheat activation and undo commands to CheatService.
/// </summary>
public class CheatExpression : ConsoleExpression
{
    private readonly string _cheatName;
    private readonly bool _isUndo;

    public CheatExpression(string cheatName, bool isUndo = false)
    {
        _cheatName = (cheatName ?? string.Empty).Trim().ToLowerInvariant();
        _isUndo = isUndo;
    }

    public override void Interpret(ConsoleContext context)
    {
        var target = context.TargetPlayer;

        if (_isUndo)
        {
            context.Cheats.UndoCheat(target.Id, _cheatName);
            context.AppendOutput($"[Cheat] Reverted '{_cheatName}' on {target.Name}.");
            return;
        }

        bool activated = context.Cheats.TryActivateCheat(target, _cheatName);
        if (activated)
        {
            context.AppendOutput($"[Cheat] Activated '{_cheatName}' for {target.Name}.");
        }
        else
        {
            context.AppendOutput($"[Cheat] '{_cheatName}' is already active or unknown for {target.Name}.");
        }
    }
}
