using System;
using BombBoy.Models.Adapter;

namespace BombBoy.Models.Mediator;

/// <summary>
/// ConcreteColleague 3: Sound alert colleague.
/// Triggers audio cues via ISoundEffectService when notified by the Mediator on whispers or status queries.
/// </summary>
public sealed class SoundColleague : ChatColleague
{
    private readonly ISoundEffectService _soundService;

    public SoundColleague(ChatMediator mediator, ISoundEffectService soundService)
        : base(mediator, "colleague-sound", "SoundCue")
    {
        _soundService = soundService ?? throw new ArgumentNullException(nameof(soundService));
    }

    public override void Notify(string senderName, string message, string channel)
    {
        if (channel == "Whisper" || channel == "Status")
        {
            _soundService.PlaySound(SoundEffectType.ButtonClick);
        }
    }
}
