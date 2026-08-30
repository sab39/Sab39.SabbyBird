using System.Numerics;

using Sab39.Sabric.Core;
using Sab39.Sabric.UI.BlazorSVG;
using Sab39.SabbyBird.Engine;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Sab39.SabbyBird.UI.BlazorSVG;

/// <summary>
/// One game of SabbyBird: the session it runs, the loop that ticks it, the keys it reads, and the
/// SVG it draws into.
/// </summary>
public sealed partial class SabbyBirdUI : IDisposable
{
    private ElementReference containerDiv;

    private readonly SabbyBirdSession session = new();

    private readonly PressedKeys pressedKeys = new();

    /// <summary>
    /// Raised once, when the game ends. The tick loop stops in the same breath, so what stays on
    /// screen is the frame the game ended on.
    /// </summary>
    [Parameter]
    public EventCallback OnGameOver { get; set; }

    // The world decides how much there is to see, rather than the two of them agreeing separately.
    public float ViewWidth => SabbyBirdSpace.WorldSize.X;
    public float ViewHeight => SabbyBirdSpace.WorldSize.Y;

    /// <remarks>
    /// Up is the whole of the input: a flap is the only thing the player can do, and the effect
    /// edge-triggers on the direction rather than on any particular key.
    /// </remarks>
    protected override void OnInitialized()
    {
        this.session.Init();

        KeyboardInputSource keyboard = new(this.pressedKeys.Keys, ("Space", Vector2.North), ("ArrowUp", Vector2.North));
        this.session.CurrentSpace.Input.AddInputSource(keyboard);
    }

    /// <remarks>
    /// The root renders once and then holds still. Everything that changes is a child component
    /// that invalidates itself off its own change event - the object list included, which is why
    /// this can be a flat false rather than something that has to notice a spawn. What it suppresses
    /// is the render Blazor raises automatically after the key handlers below, which would otherwise
    /// take the whole tree down with it at the OS key-repeat rate.
    /// </remarks>
    protected override bool ShouldRender() => false;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            await this.containerDiv.FocusAsync();
            ScheduleGameTick();
        }
    }

    private void OnKeyDown(KeyboardEventArgs args) => this.pressedKeys.Add(args.Code);
    private void OnKeyUp(KeyboardEventArgs args) => this.pressedKeys.Remove(args.Code);

    private void ScheduleGameTick()
    {
        if (this.isDisposed) return;

        BrowserEnvironment.RequestAnimationFrame(TriggerGameTick);
    }

    private void TriggerGameTick(double tickStamp)
    {
        this.session.Tick((long)tickStamp);

        if (this.session.IsOver)
        {
            // Nothing to await it with - the loop is driven by a void callback from JS - and
            // nothing left for this component to do once it has said so.
            OnGameOver.InvokeAsync();
            return;
        }

        ScheduleGameTick();
    }

    private bool isDisposed;

    /// <remarks>
    /// A scheduled animation frame cannot be cancelled, so the loop is stopped by declining to
    /// schedule the next one. Without this, a component torn down mid-game would go on ticking a
    /// game nothing is rendering.
    /// </remarks>
    public void Dispose() => this.isDisposed = true;
}
