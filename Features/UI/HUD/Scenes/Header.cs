using Godot;
using System;
using TheDragonsPuzzleSeals.Core;
using TheDragonsPuzzleSeals.Core.Events;
using TheDragonsPuzzleSeals.Core.Managers;

namespace TheDragonsPuzzleSeals.Features.UI
{
	public partial class Header : Control
	{
		[Export] private TextureRect _egg;
		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			GameContext.Egg = _egg;
			GameEventBus.Instance.Subscribe<EggReceivePowerEvent>(HandleEggReceivePowerEvent);
		}

		private void HandleEggReceivePowerEvent(EggReceivePowerEvent @event)
		{
			// Change texture Egg by type of seal
			_egg.Texture = TextureManager.Instance.GetEggTexture(@event.SealType);

			Sprite2D mark = _egg.GetNodeOrNull<Sprite2D>($"Mark_{@event.SealType}");

			GD.Print($"Type: {@event.SealType}");

			if(mark != null)
			{
				mark.Visible = true;
				GpuParticles2D gpu = mark.GetNodeOrNull<GpuParticles2D>("Particle");
				if(gpu != null && GameContext.EggReceivePowerNumber <= 9)
				{
					gpu.Visible  = true;
					gpu.Emitting = true;
					if(gpu.ProcessMaterial is ParticleProcessMaterial material)
					{
						material.ScaleMax = GameContext.EggReceivePowerNumber;
					}
				} else
				{
					GameContext.EggType = Seals.SealType.none;
					_egg.Texture = TextureManager.Instance.GetEggTexture(Seals.SealType.none);
					gpu.Visible = false;
					gpu.Emitting = false;
					mark.Visible = false;
				}
			}
		}

		// Called every frame. 'delta' is the elapsed time since the previous frame.
		public override void _Process(double delta)
		{
		}
		public override void _ExitTree()
		{
			if (GameContext.Egg == _egg) GameContext.Egg = null;

			GameEventBus.Instance.Unsubscribe<EggReceivePowerEvent>(HandleEggReceivePowerEvent);
		}
	}
}

