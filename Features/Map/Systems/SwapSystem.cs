using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
	public class SwapSystem(MapContextModel ctx, Seal seal, Vector2 distance)
    {
        private SwapCommand swap;
        private readonly MatchSystem match = new(ctx);
        private readonly MapContextModel _ctx = ctx;
        List<HashSet<Seal>> _matches = [];

        public async Task Process()
        {
            int currentX = seal.Model.X;
            int currentY = seal.Model.Y;
            int targetX = currentX;
            int targetY = currentY;

            if (MathF.Abs(distance.X) > MathF.Abs(distance.Y))
            {
                targetX += distance.X > 0 ? 1 : -1;
            }
            else
            {
                targetY += distance.Y > 0 ? 1 : -1;
            }

            Vector2I target1 = new(currentX, currentY);
            Vector2I target2 = new(targetX, targetY);

            swap = new SwapCommand(_ctx, target1, target2);
            swap.Execute();
            await MapAnimService.PlaySwap(_ctx.SealViews, target1, target2);

            List<HashSet<Seal>> matches = match.Process();
            if(matches.Count > 0)
            {
                await new ProcessMatchSystem(_ctx, matches).Process();
            } else
            {
                swap.Undo();
                await MapAnimService.PlaySwap(_ctx.SealViews, target2, target1);
            }
        }
    }
}