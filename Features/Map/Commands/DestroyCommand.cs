using Godot;
using System.Collections.Generic;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class DestroyCommand(MapContextModel ctx, HashSet<Seal> seals) : ICommand
    {
        private readonly HashSet<Seal> _seals = seals;
        private readonly MapContextModel _ctx = ctx;

        public void Execute()
        {
            if (_seals.Count > 0)
            {
                foreach (var seal in _seals)
                {
                    if(GodotObject.IsInstanceValid(seal))
                    {
                        // Update data
                        _ctx.SealViews[new Vector2I(seal.Model.X, seal.Model.Y)] = null;
                        _ctx.MapData[seal.Model.X, seal.Model.Y].Type = ObjectType.Null;
                        
                        if(GDObject.Check(seal)) seal.QueueFree();
                    }
                }
            }
        }

        public void Undo(){}

    }
}
