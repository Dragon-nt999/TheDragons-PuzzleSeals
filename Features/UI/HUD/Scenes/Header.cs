using Godot;
using System;
using TheDragonsPuzzleSeals.Core;

namespace TheDragonsPuzzleSeals.Features.UI
{
	public partial class Header : Control
	{
		[Export] private TextureRect _egg;
		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			GameContext.Egg = _egg;
		}

		// Called every frame. 'delta' is the elapsed time since the previous frame.
		public override void _Process(double delta)
		{
		}
		public override void _ExitTree()
		{
			if (GameContext.Egg == _egg)
				GameContext.Egg = null;
		}
	}
}

