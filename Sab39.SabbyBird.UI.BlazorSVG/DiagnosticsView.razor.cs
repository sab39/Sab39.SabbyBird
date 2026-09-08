using Sab39.Sabric.UI;
using Sab39.Sabric.UI.BlazorSVG;
using Sab39.SabbyBird.Engine;

using Microsoft.AspNetCore.Components;

namespace Sab39.SabbyBird.UI.BlazorSVG;

/// <summary>
/// A readout over the top of the game: where the pipe gaps are coming from, and what the pipes on
/// screen actually are.
/// </summary>
/// <remarks>
/// Three things, chosen so that a disagreement between them localises a fault rather than merely
/// reporting one. Reading down the panel walks the pipeline from the random draw to the screen, and
/// the first line that stops varying is where to look:
///
/// - two freshly drawn random numbers, redrawn every frame. If these hold still, randomness itself
///   is what is broken, and nothing else on the panel matters.
/// - what the effect drew and what it computed from it, per spawn. If these vary while the pipes on
///   screen do not, the gaps are being picked correctly and something downstream is losing them.
/// - the live pipes' own geometry, straight off the game objects. If this varies too, then what is
///   wrong is the rendering rather than the game.
///
/// It re-renders every frame, which is the one thing on screen that does. Nothing else here should
/// grow that habit.
///
/// Every frame rather than every tick, which is what it used to be: a tick is 4ms, so watching the
/// session directly would redraw this a couple of hundred times a second to show a reading nobody
/// can follow at a quarter of that.
/// </remarks>
public sealed partial class DiagnosticsView : SubscribingViewBase<FrameTracker>
{
    [Parameter]
    [EditorRequired]
    public SabbyBirdSession Session { get; set; } = default!;

    /// <summary>
    /// What says when to redraw. Nothing is read off it - the numbers all come from the session.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public FrameTracker Tracker { get; set; } = default!;

    protected override FrameTracker? Source => Tracker;

    protected override void Subscribe(FrameTracker source) => source.Framed += HandleFramed;
    protected override void Unsubscribe(FrameTracker source) => source.Framed -= HandleFramed;

    private void HandleFramed(object? sender, EventArgs args) => Invalidate();

    public string Text
    {
        get
        {
            var space = Session.CurrentSpace;
            var pipes = space.GameObjects.OfType<Pipe>().ToList();

            // Two sources rather than one: Random.Shared and a fresh instance are seeded by
            // different routes, so if only one of them holds still that is worth knowing.
            List<string> lines =
            [
                $"shared random : {Random.Shared.NextSingle():F4}",
                $"fresh random  : {new Random().NextSingle():F4}",
                $"spawns        : {space.Pipes.SpawnCount}",
                .. space.Pipes.SpawnLog.Select(entry => $"    {entry}"),
                $"live pipes    : {pipes.Count}",
                .. pipes.Select(pipe => $"    x={pipe.Position.X:F0} y={pipe.Position.Y:F1} h={pipe.Size.Y:F1}"),
            ];

            return string.Join('\n', lines);
        }
    }
}
