using System;
using System.Collections.Generic;

namespace BombBoy.Models.Interpreter;

/// <summary>
/// Client participant in the Interpreter pattern.
/// Parses raw console input into a ConsoleExpression tree and interprets it.
/// </summary>
public class ConsoleInterpreter
{
    private static readonly HashSet<string> KnownCheats = new(StringComparer.OrdinalIgnoreCase)
    {
        "noclip",
        "infinitebombs",
        "godmode"
    };

    public string Execute(ConsoleContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        ConsoleExpression expression = BuildSyntaxTree(context.Input);
        expression.Interpret(context);

        string result = context.Output;
        Console.WriteLine($"[Interpreter] {context.Caller.Name} > \"{context.Input}\" => {result.Replace('\n', ' ')}");
        return result;
    }

    public ConsoleExpression BuildSyntaxTree(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return new HelpExpression();

        string trimmed = rawInput.Trim().TrimStart('/');
        string[] tokens = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0)
            return new HelpExpression();

        return ParseTokens(tokens, 0);
    }

    private ConsoleExpression ParseTokens(string[] tokens, int index)
    {
        if (index >= tokens.Length)
            return new HelpExpression();

        string head = tokens[index].ToLowerInvariant();

        // Nonterminal: @scope <statement> (e.g., @all give range 5)
        if (head.StartsWith('@') && index + 1 < tokens.Length)
        {
            ConsoleExpression inner = ParseTokens(tokens, index + 1);
            return new ScopeExpression(head, inner);
        }

        if (head == "help")
        {
            return new HelpExpression();
        }

        // Cheat commands: undo <cheat>, cheat <name>, or bare cheat name
        if (head == "undo" && index + 1 < tokens.Length)
        {
            return new CheatExpression(tokens[index + 1], isUndo: true);
        }

        if (head == "cheat" && index + 1 < tokens.Length)
        {
            return new CheatExpression(tokens[index + 1], isUndo: false);
        }

        if (KnownCheats.Contains(head))
        {
            return new CheatExpression(head, isUndo: false);
        }

        // Terminal: give [optional @scope] <stat> <amount>
        if (head == "give")
        {
            if (index + 2 < tokens.Length && tokens[index + 1].StartsWith('@'))
            {
                string scope = tokens[index + 1];
                string stat = tokens[index + 2];
                int val = (index + 3 < tokens.Length && int.TryParse(tokens[index + 3], out int parsedScoped)) ? parsedScoped : 1;
                return new ScopeExpression(scope, new GiveExpression(stat, val));
            }

            string statName = index + 1 < tokens.Length ? tokens[index + 1] : "";
            int amount = (index + 2 < tokens.Length && int.TryParse(tokens[index + 2], out int parsed)) ? parsed : 1;
            return new GiveExpression(statName, amount);
        }

        // Terminal: spawn <fusion|weapon|powerup|shield|bomb>
        if (head == "spawn")
        {
            string kind = index + 1 < tokens.Length ? tokens[index + 1] : "powerup";
            return new SpawnExpression(kind);
        }

        return new HelpExpression(head);
    }
}
