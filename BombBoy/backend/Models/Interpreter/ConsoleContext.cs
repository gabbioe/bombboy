using System;
using System.Collections.Generic;
using BombBoy.Services;

namespace BombBoy.Models.Interpreter;

/// <summary>
/// Context participant in the Interpreter pattern.
/// Holds input/output state and game references for console expressions.
/// </summary>
public class ConsoleContext
{
    private readonly List<string> _outputLines = new();

    public string Input { get; set; }
    public string Output
    {
        get => string.Join("\n", _outputLines);
        set
        {
            _outputLines.Clear();
            if (!string.IsNullOrEmpty(value))
                _outputLines.Add(value);
        }
    }

    public Player Caller { get; }
    public Player TargetPlayer { get; set; }
    public Match Match { get; }
    public CheatService Cheats { get; }

    public ConsoleContext(
        string input,
        Player caller,
        Match match,
        CheatService cheats)
    {
        Input = input ?? string.Empty;
        Caller = caller ?? throw new ArgumentNullException(nameof(caller));
        TargetPlayer = caller;
        Match = match ?? throw new ArgumentNullException(nameof(match));
        Cheats = cheats ?? throw new ArgumentNullException(nameof(cheats));
    }

    public void AppendOutput(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            _outputLines.Add(message);
        }
    }
}
