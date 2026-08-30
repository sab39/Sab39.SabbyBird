using Sab39.Sabric.Engine.Rectro;

namespace Sab39.SabbyBird.Engine;

/// <summary>
/// Anything that exists in a game of SabbyBird.
/// </summary>
public abstract class SabbyBirdObjectBase : RectroObjectBase
{
    public override SabbyBirdSpace Space => (SabbyBirdSpace)base.Space;
}
