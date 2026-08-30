using System.Numerics;

using Sab39.Sabric.Core;
using Sab39.Sabric.Engine;
using Sab39.Sabric.Engine.Rectro;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// Keeps a stream of pipes coming past the bird: a new pair appears off the right edge once there is
/// room for one, and a pair that has scrolled off the left is taken out of the space.
/// </summary>
/// <remarks>
/// The pipes are kinematic and carry the scroll speed as their own velocity, so nothing here pushes
/// them along - the engine moves them like anything else that has one. What is left for an effect is
/// the part that isn't motion: deciding when a pair is due, and when one is spent.
///
/// Spawning and despawning rather than recycling the same pipes round the loop. A recycled pipe has
/// to be teleported, which means writing a position straight onto a live object; a new one is built
/// inert and handed to the space, which is the lifecycle game objects already have.
/// </remarks>
public sealed class PipeScrollEffect(float speed, float spacing) : GameEffectBase
{
    // Cast rather than a second backing field, as the object side does: provably safe from the
    // space that attached it.
    public override SabbyBirdSpace Space => (SabbyBirdSpace)base.Space;

    /// <summary>
    /// How fast the pipes travel left, in world units per second.
    /// </summary>
    public float Speed { get; } = speed;

    /// <summary>
    /// How far apart consecutive pairs are, in world units.
    /// </summary>
    public float Spacing { get; } = spacing;

    private const float PipeWidth = 22;
    private const float GapHeight = 55;

    /// <summary>
    /// The least pipe there is either side of a gap, so a gap is never flush with the top or the
    /// bottom of the world.
    /// </summary>
    private const float MinPipeLength = 15;

    /// <summary>
    /// Where a pair is built: far enough out that it slides into view rather than appearing in it.
    /// </summary>
    private static float spawnX => SabbyBirdSpace.WorldSize.X + (PipeWidth / 2);

    public override void Update(long delta, IEffectContext context)
    {
        // Snapshotted, because both halves of this go on to change the list it came from.
        var pipes = Space.GameObjects.OfType<Pipe>().ToList();

        foreach (var spent in pipes.Where(pipe => pipe.Max.X < 0)) Space.Remove(spent);

        var rightmost = pipes.Count > 0 ? pipes.Max(pipe => pipe.Position.X) : float.NegativeInfinity;
        if (rightmost <= spawnX - Spacing) Spawn();
    }

    /// <summary>
    /// A pipe down from the ceiling and a pipe up from the floor, with a gap somewhere between them
    /// for the bird to get through.
    /// </summary>
    private void Spawn()
    {
        var lowest = MinPipeLength + (GapHeight / 2);
        var highest = SabbyBirdSpace.WorldSize.Y - MinPipeLength - (GapHeight / 2);

        var sample = Random.Shared.NextSingle();
        var gapCentre = float.Lerp(lowest, highest, sample);

        Record(sample, gapCentre);

        Space.Add(NewPipe(0, gapCentre - (GapHeight / 2)));
        Space.Add(NewPipe(gapCentre + (GapHeight / 2), SabbyBirdSpace.WorldSize.Y));
    }

    /// <summary>
    /// Every gap this effect has picked, most recent last: the raw sample it drew and where that
    /// put the centre.
    /// </summary>
    /// <remarks>
    /// Formatted here rather than kept as numbers, because the only consumer is a readout. The
    /// sample is worth carrying alongside the centre it produced: the two together say whether a
    /// run of similar gaps came from the draw or from what was done with it.
    /// </remarks>
    public IReadOnlyList<string> SpawnLog => this.spawnLog;

    private readonly List<string> spawnLog = [];

    public int SpawnCount { get; private set; }

    private const int SpawnLogLength = 8;

    private void Record(float sample, float gapCentre)
    {
        SpawnCount++;

        this.spawnLog.Add($"{sample:F4} -> {gapCentre:F1}");
        if (this.spawnLog.Count > SpawnLogLength) this.spawnLog.RemoveAt(0);
    }

    /// <remarks>
    /// Kinematic: a pipe moves, and is never to be shoved aside by the bird hitting it.
    /// </remarks>
    private Pipe NewPipe(float top, float bottom)
        => new()
        {
            BodyType = RectroBodyType.Kinematic,
            Position = new(spawnX, (top + bottom) / 2),
            Size = new(PipeWidth, bottom - top),
            Velocity = Vector2.West * Speed,
        };
}
