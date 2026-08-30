namespace Sab39.SabbyBird.Engine;

/// <summary>
/// The bird.
/// </summary>
/// <remarks>
/// Nothing here makes it fall or flap: both of those are effects, and an effect is told what it acts
/// on rather than the object knowing what acts on it.
///
/// Partial because the Accept override is generated. Nothing else is expected in the other part.
/// </remarks>
public sealed partial class Bird : SabbyBirdObjectBase;
