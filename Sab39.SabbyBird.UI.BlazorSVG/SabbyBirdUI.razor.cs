using Sab39.Sabric.UI.BlazorSVG;
using Sab39.SabbyBird.Engine;

using Microsoft.AspNetCore.Components;

namespace Sab39.SabbyBird.UI.BlazorSVG;

/// <summary>
/// One game of SabbyBird: the session it runs, the loop that ticks it, and the SVG it draws into.
/// </summary>
/// <remarks>
/// There is no input handling here yet, and no focus taken, because there is nothing to press: the
/// flap is an effect and effects do not exist. What holds focus while a game is on screen is the
/// shell's business until that changes.
/// </remarks>
public sealed partial class SabbyBirdUI : IDisposable
{
    private readonly SabbyBirdSession session = new();

    /// <summary>
    /// Raised once, when the game ends. The tick loop stops in the same breath, so what stays on
    /// screen is the frame the game ended on.
    /// </summary>
    [Parameter]
    public EventCallback OnGameOver { get; set; }

    // The world decides how much there is to see, rather than the two of them agreeing separately.
    public float ViewWidth => SabbyBirdSpace.WorldSize.X;
    public float ViewHeight => SabbyBirdSpace.WorldSize.Y;

    protected override void OnInitialized() => this.session.Init();

    /// <remarks>
    /// The root renders once and then holds still. Everything that changes is a child component
    /// that invalidates itself off its own change event - the object list included, which is why
    /// this can be a flat false rather than something that has to notice a spawn.
    /// </remarks>
    protected override bool ShouldRender() => false;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender) ScheduleGameTick();
    }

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
