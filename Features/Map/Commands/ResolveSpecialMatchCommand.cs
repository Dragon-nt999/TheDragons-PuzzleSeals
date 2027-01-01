using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheDragonsPuzzleSeals.Core.Events;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class ResolveSpecialMatchCommand(MapContextModel ctx, 
                                            HashSet<Seal> sealToMergeList) : ICommand
    {
        private readonly MapContextModel _ctx = ctx;
        private readonly HashSet<Seal> _sealToMergeList = sealToMergeList;

        /// <summary>
        /// Main execution function
        /// </summary>
        /// <returns></returns>
        public void Execute()
        {
            foreach (var seal in _sealToMergeList)
            {
                if(GodotObject.IsInstanceValid(seal))
                {
                    // Update data
                    _ctx.SealViews[new Vector2I(seal.Model.X, seal.Model.Y)] = null;
                    _ctx.MapData[seal.Model.X, seal.Model.Y].Type = ObjectType.Null;

                    GameEventBus.Instance.Publish(
                        new SwapExecutedEvent(
                            new Vector2I(seal.Model.X, seal.Model.Y)
                        )
                    );
                }
            }
        }

        public void Undo(){}
    }
}

