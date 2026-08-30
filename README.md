# SabbyBird

A Flappy Bird clone, and **a proof of concept rather than a game anyone is trying to finish.**

## Why it exists

The chain runs backwards from somewhere else entirely. [Sporbits](https://github.com/sab39/Sab39.Sporbits)
is the real objective; Sporbits needed an engine, so [Sabric](https://github.com/sab39/Sab39.Sabric)
exists; Sabric was then made to abstract its physics away behind a seam, on the argument that a
framework worth having ought to be able to express something like Mario or Flappy Bird, where a real
physics engine would be silly.

That argument was purely theoretical for as long as Aether.Physics2D was the only thing under the
seam — an abstraction with one implementation is indistinguishable from that implementation's API
with the names changed. So `Sabric.Engine.Rectro` was written as a second implementation: purely X/Y
axis-aligned rectangles, resolving collisions by stopping dead rather than by exchanging momentum.

**SabbyBird is the consumer that drives Rectro from the outside**, taking the Flappy Bird half of the
original argument literally. Its job is to be the smallest thing that still exercises the seam for
real, and it is done when it has done that.

## What it exercises

Gravity is one effect, the flap a second, and a third keeps a stream of pipes coming; the bird dies
on touching a pipe or on leaving the world through the top or the bottom. Between them those cover
`ApplyAcceleration`, `ApplyDeltaV` and the effect context's read side — the flap is spelled as a
delta-v computed from the current velocity, so that it sets an upward speed rather than stacking.

`DiagnosticsView` is an on-screen readout of where the pipe gaps are coming from, and is the one
thing in the tree that re-renders per tick.

## Structure

```
Sab39.SabbyBird.Engine
Sab39.SabbyBird.UI.BlazorSVG
Sab39.SabbyBird.UI.BlazorSVG.Web
Sab39.SabbyBird.UI.BlazorSVG.Web.Client
```

Deliberately **no `.Core` and no plain `.UI`**, which Sporbits has and has found nothing to put in.
Whether those layers pull their weight is an open question in Sabric's `Docs/architecture.md`, and
going without them here is the cheapest way to find out.

The design this repo exists to check is documented on the Sabric side, in `Docs/architecture.md`
under **The second engine** and **Effects**.
