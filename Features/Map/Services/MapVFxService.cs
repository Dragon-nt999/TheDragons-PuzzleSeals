using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using TheDragonsPuzzleSeals.Core.Managers;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class MapVFxService()
    {
        public static SceneTree GetSceneTree()
        {
            return Engine.GetMainLoop() as SceneTree;
        }

        public static async Task PlayExplosionSealVfx(Seal seal)
        {
            if(!GDObject.Check(seal)) return;

            PackedScene scene = VfxManager.Instance.GetVfx(VfxType.ExplosionSeal);
            if(!GDObject.Check(scene)) return;

            if(GetSceneTree().CurrentScene == null) return;

			var vfx = scene.Instantiate<Node2D>();
			vfx.ZIndex = 10;
			GetSceneTree().CurrentScene.AddChild(vfx);
			seal.VfxRemote.RemotePath = vfx.GetPath();
			SetParticleColor(vfx, "Flash", seal.Model.Type.GetColor());

			// Play VFX by color
			var animPlayer = vfx.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
			string nameAnim = "Explosion_" + seal.Model.Type;

			if(animPlayer != null)
			{
				if(animPlayer.HasAnimation(nameAnim))
				{
					animPlayer.Play(nameAnim);
				}
			}

            await GetSceneTree().ToSignal(
				animPlayer,
				AnimationPlayer.SignalName.AnimationFinished
			);

			// Remove Vfx
			if(GDObject.Check(vfx))
			{
				vfx.QueueFree();
			}
        }

        public static Node2D GetFlySealPowerVfx(Seal seal)
		{
            PackedScene scene = VfxManager.Instance.GetVfx(VfxType.FlyingPowerSeal);
            if(!GDObject.Check(scene)) return null;

            if(GetSceneTree().CurrentScene == null) return null;

			var vfx = scene.Instantiate<Node2D>();
			vfx.ZIndex = 10;
			GetSceneTree().CurrentScene.AddChild(vfx);
			vfx.Position = seal.GlobalPosition;
			SetParticleColor(vfx, "Particle", seal.Model.Type.GetColor());
			SetTextureMark(vfx, "Mark", seal.Model.Type);

            return vfx;
		}

        private static void SetParticleColor(Node parent, string nodeName, Color color)
		{
			var particle = parent.GetNodeOrNull<GpuParticles2D>(nodeName);
			if(particle != null)
			{
				particle.Modulate = color;
			}
		}

		private static void SetTextureMark(Node parent, string nodeName,
										   SealType type = SealType.blue,
										   String prefix = "Seal_mark_")
		{
			var sprite = parent.GetNodeOrNull<Sprite2D>(nodeName);
			if(sprite != null)
			{
				sprite.Texture = TextureManager.Instance.GetSealMarkTexture(type);
			}
		}
    }
}
