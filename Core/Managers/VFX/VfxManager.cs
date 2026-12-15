using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Core.Managers
{
	public partial class VfxManager : Node
	{
		public static VfxManager Instance { get; private set; }
		private readonly Dictionary<VfxType, PackedScene> _loadedCache = [];

		public override void _Ready()
		{
			if(Instance == null) Instance = this;
			else QueueFree();
		}

		public async Task PreloadAndWarmupVfx(params VfxType[] types)
		{
			PreloadVfx(types);

			foreach(var type in types)
			{
				if(_loadedCache.TryGetValue(type, out var scene))
				{
					var dummyVfx = scene.Instantiate<Node2D>();

					dummyVfx.GlobalPosition = Vector2.Zero;

					dummyVfx.Modulate = new Color(1f, 1f, 1f, 1f);

					AddChild(dummyVfx);

					TriggerParticleRecursively(dummyVfx);

					await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
					await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

					dummyVfx.QueueFree();

				}
			}
				
		}

		public PackedScene GetVfx(VfxType type)
		{
			if(!_loadedCache.TryGetValue(type, out var scene))
			{
				scene = GD.Load<PackedScene>(type.GetPath());

				_loadedCache[type] = scene;
			}

			return scene;
		}

		private void PreloadVfx(params VfxType[] types)
		{
			foreach(var type in types)
			{
				string path = type.GetPath();
				if(!string.IsNullOrEmpty(path) && !_loadedCache.ContainsKey(type))
				{
					var scene = GD.Load<PackedScene>(path);
					if(scene != null) _loadedCache[type] = scene;
				}
			}
			
		}

		private static void TriggerParticleRecursively(Node node)
		{
			if(node is GpuParticles2D gpuP)
			{
				gpuP.Restart();
			} else if(node is CpuParticles2D cpuP)
			{
				cpuP.Restart();
			}

			foreach(Node child in node.GetChildren())
			{
				TriggerParticleRecursively(child);
			}
		}

		public void ClearCache()
		{
			_loadedCache.Clear();
		}

	}

}
