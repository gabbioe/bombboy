namespace BombBoy.Models.Interpreter;

/// <summary>
/// AbstractExpression participant in the Interpreter pattern.
/// </summary>
public abstract class ConsoleExpression
{
    public abstract void Interpret(ConsoleContext context);
}
