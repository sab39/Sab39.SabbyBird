using Sab39.Sabric.Engine.Rectro;
using Sab39.Sabric.UI.BlazorSVG;

namespace Sab39.SabbyBird.UI.BlazorSVG;

/// <summary>
/// Shared geometry for the SabbyBird views - an SVG rectangle's worth of numbers, and nothing
/// about how any particular object looks.
/// </summary>
/// <remarks>
/// A Rectro object is centred on its position and an SVG rect is placed by its top left corner, so
/// the conversion happens once, here. Both corners are worth having: a rect wants the corner and
/// centred text wants the middle.
/// </remarks>
public abstract class SabbyBirdViewBase<TObject> : GameObjectViewBase<TObject>
    where TObject : RectroObjectBase
{
    public float Left => GameObject.Min.X;
    public float Top => GameObject.Min.Y;

    public float CentreX => GameObject.Position.X;
    public float CentreY => GameObject.Position.Y;

    public float Width => GameObject.Size.X;
    public float Height => GameObject.Size.Y;
}
