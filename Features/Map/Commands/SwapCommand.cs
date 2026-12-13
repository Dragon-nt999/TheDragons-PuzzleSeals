using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheDragonsPuzzleSeals.Core.Events;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class SwapCommand(MapContextModel ctx, Vector2I from, Vector2I to) : ICommand
    {
        private readonly MapContextModel _ctx = ctx;
        private readonly Vector2I _from = from;
        private readonly Vector2I _to = to;

        public void Execute()
        {
            Process(_from, _to);
        }

        public void Undo()
        {
            Process(_to, _from, true);
        }

        private void Process(Vector2I f, Vector2I t, bool isUndo = false)
        {
            Seal seal1 = _ctx.SealViews[f];
            Seal seal2 = _ctx.SealViews[t];

            if(!GDObject.Check(seal1, seal2)) return;

            seal1.Model.MoveTo = _ctx.ConvertPosition(t.X, t.Y);
            seal2.Model.MoveTo = _ctx.ConvertPosition(f.X, f.Y);

            // Bus Events to Hightlight StoneCell
            GameEventBus.Instance.Publish(
                new SwapExecutedEvent(
                    f
                )
            );

            GameEventBus.Instance.Publish(
                new SwapExecutedEvent(
                    t
                )
            );

            seal1.Model.Action = SealAction.Swap;
            seal2.Model.Action = SealAction.Swap;

            SwapData(f, t);
        }

        private void SwapData(Vector2I from, Vector2I to)
        {

            // Update seal' model
            if (GodotObject.IsInstanceValid(_ctx.SealViews[from]))
            {
                _ctx.SealViews[from].Model.X = to.X;
                _ctx.SealViews[from].Model.Y = to.Y;
            }

            if (GodotObject.IsInstanceValid(_ctx.SealViews[to]))
            {
                _ctx.SealViews[to].Model.X = from.X;
                _ctx.SealViews[to].Model.Y = from.Y;
            }

            (_ctx.SealViews[from], _ctx.SealViews[to]) =
                    (_ctx.SealViews[to], _ctx.SealViews[from]);

        }
    }
}
