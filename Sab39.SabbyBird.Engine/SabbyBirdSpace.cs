using System.Numerics;

using Sab39.Sabric.Engine;
using Sab39.Sabric.Engine.Rectro;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// The space a game of SabbyBird is played in: the bird, the pipes it has to get through, and the
/// effects that make all of it move.
/// </summary>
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

    public GravityEffect Gravity => field ??= new(Bird, 160);

    /// <remarks>
    /// Held by the space rather than by the effect that reads it, so that the UI has somewhere to
    /// hand a source that isn't inside an effect - and so that more than one effect could read the
    /// same input if a game ever wanted that.
    /// </remarks>
    public PlayerInput Input => field ??= new();

    public FlapEffect Flap => field ??= new(Bird, Input, 60);

    public PipeScrollEffect Pipes => field ??= new(speed: 45, spacing: 90);

    /// <summary>
    /// Fills the space with what a game of SabbyBird starts with.
    /// </summary>
    /// <remarks>
    /// Standing in for a level, as Sporbits' Populate does. This is the one place that decides what
    /// is in the space, and where the level machinery attaches once there is any - see the open
    /// questions in the Sabric repo's Docs/architecture.md.
    ///
    /// No pipes: there is no such thing as the pipes a game starts with, only the stream of them
    /// PipeScrollEffect keeps up. Effects first, so nothing that attaches can find one missing.
    /// </remarks>
    public void Populate()
    {
        AddEffect(Gravity);
        AddEffect(Flap);
        AddEffect(Pipes);

        Add(Bird);
    }

    /// <summary>
    /// True once the bird has hit something or left the world.
    /// </summary>
    public bool IsOver { get; private set; }

    /// <remarks>
    /// Anything the bird touches is fatal, because a pipe is the only thing there is to touch.
    /// </remarks>
    protected override void OnCollision(CollisionInfo collision)
    {
        if (collision.Involves(Bird)) IsOver = true;
    }

    /// <remarks>
    /// The floor and the ceiling are checked rather than built, because a rectangle the bird stops
    /// dead against is not what either of them is: leaving through the top of the world has to be
    /// fatal too, or flying over the pipes is a way of never losing.
    /// </remarks>
    protected override void OnAdvance(long delta)
    {
        base.OnAdvance(delta);

        if (Bird.Min.Y < 0 || Bird.Max.Y > WorldSize.Y) IsOver = true;
    }
}
