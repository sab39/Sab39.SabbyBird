using System.Numerics;

using Sab39.Sabric.Engine;
using Sab39.Sabric.Engine.Rectro;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// The space a game of SabbyBird is played in: the bird, and the pipes it has to get through.
/// </summary>
/// <remarks>
/// Nothing in here moves. Falling, flapping and scrolling are all effects, and effects do not exist
/// yet - see the Sabric repo's Docs/WIP/effects-and-rectro.md.
/// </remarks>
public sealed class SabbyBirdSpace(GameSessionBase session) : RectroSpace(session)
{
    /// <summary>
    /// How big the world is, with (0,0) at its top left corner and Y increasing downwards.
    /// </summary>
    /// <remarks>
    /// The game's own, not a Sabric concept: something has to say how far down the ground is, and
    /// the UI takes its viewBox from here rather than the two of them agreeing by coincidence.
    /// </remarks>
    public static Vector2 WorldSize => new(200, 150);

    public Bird Bird => field ??= new() { Position = new(50, WorldSize.Y / 2), Size = new(10, 10) };

    /// <summary>
    /// Fills the space with what a game of SabbyBird starts with.
    /// </summary>
    /// <remarks>
    /// Standing in for a level, as Sporbits' Populate does. This is the one place that decides what
    /// is in the space, and where the level machinery attaches once there is any - see the open
    /// questions in the Sabric repo's Docs/architecture.md.
    /// </remarks>
    public void Populate()
    {
        Add(Bird);

        AddPipes(110, 60);
        AddPipes(170, 95);
    }

    private const float PipeWidth = 22;
    private const float GapHeight = 55;

    /// <summary>
    /// A pipe down from the ceiling and a pipe up from the floor at <paramref name="x"/>, with a
    /// gap around <paramref name="gapCentre"/> for the bird to get through.
    /// </summary>
    private void AddPipes(float x, float gapCentre)
    {
        Add(NewPipe(x, 0, gapCentre - (GapHeight / 2)));
        Add(NewPipe(x, gapCentre + (GapHeight / 2), WorldSize.Y));
    }

    /// <remarks>
    /// Kinematic: a pipe is going to move once there is something to move it, and it is never to be
    /// shoved aside by the bird hitting it. Static would look identical while nothing moves and be
    /// the wrong thing to have said.
    /// </remarks>
    private static Pipe NewPipe(float x, float top, float bottom)
        => new()
        {
            BodyType = RectroBodyType.Kinematic,
            Position = new(x, (top + bottom) / 2),
            Size = new(PipeWidth, bottom - top),
        };

    /// <summary>
    /// True once the game has been running for <see cref="TimeLimitMillis"/>.
    /// </summary>
    /// <remarks>
    /// A stand-in for losing, and the only thing that happens in SabbyBird at all right now: with
    /// nothing moving there is no collision to lose to. It is here so the start / game over loop
    /// has something to end on.
    /// </remarks>
    public bool IsOver => Session.TotalMillis >= TimeLimitMillis;

    private const long TimeLimitMillis = 10_000;
}
