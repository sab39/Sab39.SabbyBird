namespace Sab39.SabbyBird.Engine;

/// <summary>
/// One pipe: a rectangle reaching in from the top or the bottom of the world.
/// </summary>
/// <remarks>
/// A single rectangle rather than a pair with a gap in it, because the pair is a fact about how a
/// level is laid out and the rectangle is the thing the engine has to know about.
///
/// Partial because the Accept override is generated. Nothing else is expected in the other part.
/// </remarks>
public sealed partial class Pipe : SabbyBirdObjectBase;
