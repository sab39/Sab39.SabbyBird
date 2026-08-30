using System.Numerics;

using Sab39.Sabric.Core;
using Sab39.Sabric.Engine;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// Throws the bird upwards each time the player asks it to go up.
/// </summary>
public sealed class FlapEffect(GameObjectBase target, float speed) : InputEffectBase
{
    public GameObjectBase Target { get; } = target;

    /// <summary>
    /// How fast a flap leaves the bird going up, in world units per second.
    /// </summary>
    public float Speed { get; } = speed;

    /// <remarks>
    /// Edge-triggered here rather than by the input layer, because a source reports a direction
    /// being *held* and a flap is a press. Holding up should be one flap, not thrust.
    /// </remarks>
    private bool wasFlapping;

    public override void Update(long delta, IEffectContext context)
    {
        var flapping = MovementDirection.Y < 0;

        if (flapping && !this.wasFlapping)
        {
            // A flap sets the bird's upward speed rather than adding to it, so a burst of presses
            // doesn't launch it off the top. Expressed as the delta-v that gets there from where it
            // currently is, which is what the context's read side is for.
            context.ApplyDeltaV(Target, (Vector2.North * Speed) - new Vector2(0, context.GetVelocity(Target).Y));
        }

        this.wasFlapping = flapping;
    }
}
