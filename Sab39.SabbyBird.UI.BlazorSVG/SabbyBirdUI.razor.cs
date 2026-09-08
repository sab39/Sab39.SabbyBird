using System.Numerics;

using Sab39.Sabric.Core;
using Sab39.Sabric.UI.BlazorSVG;
using Sab39.SabbyBird.Engine;

using Microsoft.AspNetCore.Components;

namespace Sab39.SabbyBird.UI.BlazorSVG;

/// <summary>
/// One game of SabbyBird: the session it runs, the loop that ticks it, the keys it reads, and the
/// SVG it draws into.
/// </summary>
/// <remarks>
/// The clock, tracker and driver the base brings with it are wildly more machinery than a game this
/// simple needs, and that is the point of them being here: SabbyBird is the small game the
/// framework's ideas get tried in, so it runs the same loop Sporbits does rather than a simpler one
/// of its own.
/// </remarks>
public sealed partial class SabbyBirdUI : GameUIBase<SabbyBirdSession>
{
    /// <summary>
    /// Raised once, when the game ends. The clock stops in the same breath, so what stays on
    /// screen is the frame the game ended on.
    /// </summary>
    [Parameter]
    public EventCallback OnGameOver { get; set; }

    // The world decides how much there is to see, rather than the two of them agreeing separately.
    public float ViewWidth => SabbyBirdSpace.WorldSize.X;
    public float ViewHeight => SabbyBirdSpace.WorldSize.Y;

    protected override SabbyBirdSession CreateSession() => new();

    protected override bool IsGameOver => Session.IsOver;

    // Nothing to await it with - this is a callback from a frame - and nothing left for this
    // component to do once it has said so.
    protected override void NotifyGameOver() => OnGameOver.InvokeAsync();

    /// <remarks>
    /// Up is the whole of the input: a flap is the only thing the player can do, and the effect
    /// edge-triggers on the direction rather than on any particular key.
    /// </remarks>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        KeyboardInputSource keyboard = new(PressedKeys.Keys, ("Space", Vector2.North), ("ArrowUp", Vector2.North));
        Session.CurrentSpace.Input.AddInputSource(keyboard);
    }
}
