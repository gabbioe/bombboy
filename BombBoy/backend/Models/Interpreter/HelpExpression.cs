namespace BombBoy.Models.Interpreter;

/// <summary>
/// TerminalExpression: Outputs available console syntax or reports an unrecognized command.
/// </summary>
public class HelpExpression : ConsoleExpression
{
    private readonly string? _unknownCommand;

    public HelpExpression(string? unknownCommand = null)
    {
        _unknownCommand = string.IsNullOrWhiteSpace(unknownCommand) ? null : unknownCommand.Trim();
    }

    public override void Interpret(ConsoleContext context)
    {
        if (_unknownCommand != null)
        {
            context.AppendOutput($"[Error] Unrecognized command '{_unknownCommand}'. Type '/help' for syntax.");
            return;
        }

        context.AppendOutput(
            "Chat: /@name <msg> | /status\n" +
            "Commands: /give <range|bombs|lives|shield|speed> <N> | " +
            "/spawn <fusion|weapon|powerup|shield|bomb> | " +
            "/@all /@enemies /@alive /@me <cmd>\n" +
            "Cheats: /noclip | /infinitebombs | /godmode | /undo <cheat>");
    }
}
