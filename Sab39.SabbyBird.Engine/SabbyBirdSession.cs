using Sab39.Sabric.Engine;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// A playthrough of SabbyBird.
/// </summary>
public sealed class SabbyBirdSession : GameSessionBase
{
    public override SabbyBirdSpace CurrentSpace => field ??= new(this);

    /// <summary>
    /// True once the space says the game has finished. A session that is over stops advancing,
    /// whatever keeps calling <see cref="GameSessionBase.Tick"/>.
    /// </summary>
    /// <remarks>
    /// Read from the space, because finishing is something that happens in one. How a space says it
    /// has finished, and what a session does about it, is an open question - see the Sabric repo's
    /// Docs/architecture.md.
    /// </remarks>
    public bool IsOver => CurrentSpace.IsOver;

    protected override void OnInit() => CurrentSpace.Populate();

    protected override void OnTick(long tickStamp)
    {
        if (IsOver) return;

        base.OnTick(tickStamp);
    }
}
