using System.Numerics;

using Sab39.Sabric.Core;
using Sab39.Sabric.Engine;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// Pulls one object downwards at a constant acceleration.
/// </summary>
/// <remarks>
/// Told what it acts on rather than sweeping the space: the pipes are kinematic and scroll sideways,
/// and gravity that had to be handed a list of exceptions would say less than gravity that is handed
/// the one thing that falls.
/// </remarks>
public sealed class GravityEffect(GameObjectBase target, float strength) : GameEffectBase
{
    public GameObjectBase Target { get; } = target;

    /// <summary>
    /// How hard, in world units per second squared.
    /// </summary>
    public float Strength { get; } = strength;

    public override void Update(long delta, IEffectContext context)
        => context.ApplyAcceleration(Target, Vector2.South * Strength);
}
