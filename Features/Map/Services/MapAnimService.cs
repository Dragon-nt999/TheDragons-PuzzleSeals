using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TheDragonsPuzzleSeals.Core;
using TheDragonsPuzzleSeals.Core.Events;
using TheDragonsPuzzleSeals.Core.Managers;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class MapAnimService()
    {
        /// <summary>
        /// Play swap animation
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <returns></returns>
        public static async Task PlaySwap(Dictionary<Vector2I, Seal> sealViews,
                                          Vector2I target1, 
                                          Vector2I target2)
        {
            Seal s1 = sealViews[target1];
            Seal s2 = sealViews[target2];

            if(!GDObject.Check(s1, s2)) return;

            List<Tween> tweens = [];

            tweens.Add(SealGlow(s1));
            tweens.Add(SealGlow(s2));
            tweens.Add(MoveTo(s1));
            tweens.Add(MoveTo(s2));

            await WaitAll(tweens);
        }

        /// <summary>
        /// Helper for await all tween
        /// </summary>
        /// <param name="tweens"></param>
        /// <returns></returns>
        public static async Task WaitAll(List<Tween> tweens)
        {
            var tasks = tweens.Where(t => t != null && t.IsValid())
                              .Select(async t => await t.ToSignal(t, Tween.SignalName.Finished));

            if(tasks.Any()) await Task.WhenAll(tasks);
        }

        /// <summary>
        /// Move seal by swap or cascade
        /// </summary>
        /// <param name="seal"></param>
        /// <param name="delay"></param>
        /// <param name="duration"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Tween MoveTo(Seal seal, 
                                    double delay = 0, 
                                    double duration = 0.2,
                                    Animtype type = Animtype.Move)
        {
            if (!GodotObject.IsInstanceValid(seal)) return null;

            var movePos = seal.Model.MoveTo.Value;
            Tween tween = seal.CreateTween();

            if (delay > 0) tween.TweenInterval(delay);

            if(type == Animtype.Fall)
            {
                tween.SetTrans(Tween.TransitionType.Bounce); 
                tween.SetEase(Tween.EaseType.Out);
            } else
            {
                tween.SetTrans(Tween.TransitionType.Back); 
                tween.SetEase(Tween.EaseType.Out);
            }

            tween.TweenProperty(seal, "position", movePos, duration);

            return tween;
        }

        /// <summary>
        /// Play destroy all seal in Match-3
        /// </summary>
        /// <param name="seals"></param>
        /// <returns></returns>
        public static async Task PlayDestroy(HashSet<Seal> seals)
        {
            List<Tween> tweens = [];
            // Create Tween
            foreach(Seal seal in seals)
            {
                if(!GDObject.Check(seal)) return;

                Tween tween = seal.CreateTween();
                float delay = seal.Model.Y * 0.05f;
                delay = Mathf.Clamp(delay, 0.005f, 0.05f);
                tween.TweenInterval(delay);
                
                tween.Parallel().TweenProperty(seal, "scale", Vector2.One * 1.3f, 0.2f);
                tween.Parallel().TweenProperty(seal.Sprite, "self_modulate",
                                                new Color(2f, 2f, 2f, 1f),
                                                0.2f);

                // Hide seal
                tween.TweenCallback(Callable.From(
                    () =>
                    {
                        seal.Visible = false;
                    }
                ));

                tweens.Add(tween);

                // Play Vfx Explosion
                _= MapVFxService.PlayExplosionSealVfx(seal);

            }

            await WaitAll(tweens);
        }

        /// <summary>
        /// Move Seal Power to Egg
        /// </summary>
        /// <param name="seals"></param>
        /// <returns></returns>
        public static async Task PlayFlySealPowerVfx(HashSet<Seal> seals)
        {
            List<Tween> tweens = [];
            // Create Tween
            foreach(Seal seal in seals)
            {
                if(!GDObject.Check(seal)) return;

                if(seal.Model.Type != GameContext.EggType && GameContext.EggType != SealType.none) return;

                Node2D vfx = MapVFxService.GetFlySealPowerVfx(seal);

                if (vfx == null || !GDObject.Check(vfx)) return;

                var egg = GameContext.Egg;
                if (egg == null)
                {
                    vfx.QueueFree();
                    return;
                }

                Tween tween = vfx.CreateTween();

                tween.TweenInterval(0.5);

                tweens.Add(tween);

                // Move Seal Power
                Tween tweenMove = vfx.CreateTween();

                //Calculate path
                float amplitude       = (float)GD.RandRange(30.0, 80.0);
                int frequency         = GD.RandRange(1, 3);
                int direction         = GD.Randf() > 0.5f ? 1 : -1;
                double randomDuration = GD.RandRange(1.5, 1.7);
                float waveAmplitude   = (float)GD.RandRange(15.0, 35.0);
                float waveFrequency   = (float)GD.RandRange(2.0, 4.0);

                Vector2 baseScale   = Vector2.One; 
                float maxScaleBonus = (float)GD.RandRange(1, 1.5);

                // Get Position vfx and Egg on Header
                Vector2 startPos  = vfx.Position;
                Vector2 targetEgg = GameWorld.ConvertPositionToWorld(GameContext.Egg, vfx);

                Vector2 moveDir = (targetEgg - startPos).Normalized();
                Vector2 perpendicular = new(-moveDir.Y, moveDir.X);

                tweenMove.TweenMethod(Callable.From<float>((t) =>
                {
                    if(!GDObject.Check(vfx)) return;

                    Vector2 linearPos = startPos.Lerp(targetEgg, t);

                    float arcFactor = Mathf.Sin(t * Mathf.Pi); 
                    float arcOffset = arcFactor * amplitude * direction;

                    float waveOffset = Mathf.Sin(t * Mathf.Pi * waveFrequency) * waveAmplitude * arcFactor;

                    vfx.Position = linearPos + (perpendicular * (arcOffset + waveOffset));

                    vfx.Scale = baseScale + (Vector2.One * (arcFactor * maxScaleBonus));
                }), 0.0f, 1.0f, randomDuration)
                    .SetTrans(Tween.TransitionType.Quint)
                    .SetEase(Tween.EaseType.In);

                // Remove Vfx
                tweenMove.TweenCallback(Callable.From(
                    () =>
                    {
                        GameContext.EggType = seal.Model.Type;
                        GameContext.EggReceivePowerNumber++;

                        // Bus Event to Egg HUD
                        GameEventBus.Instance.Publish(new EggReceivePowerEvent(GameContext.EggType));

                        // Remove Vfx
                        if(GDObject.Check(vfx))
                        {
                            var particles = vfx.GetNodeOrNull<GpuParticles2D>("Particle");
                            var mark = vfx.GetNodeOrNull<Sprite2D>("Mark");
                            if (particles != null)
                            {
                                particles.Emitting = false;
                                mark.QueueFree();

                                particles.Finished += () =>
                                {
                                    if (GDObject.Check(vfx))
                                    {
                                        vfx.QueueFree();
                                    }
                                };
                            }
                            else
                            {
                                mark.QueueFree();
                                vfx.QueueFree();
                            }
                        }
                    }
			    ));
            }

            await WaitAll(tweens);
        }


        /// <summary>
        /// Plays cascading seals
        /// </summary>
        /// <param name="seals"></param>
        /// <returns></returns>
        public static async Task PlayCascade(List<Seal> seals)
        {
            if(seals.Count > 0)
            {
                List<Tween> tweens = [];
                foreach(var seal in seals)
                {
                    if(seal == null || seal.Model == null 
                            || seal.Model.MoveTo == null)
                    {
                        return;
                    }

                    float distance = Mathf.Abs(seal.Model.MoveTo.Value.Y - seal.Position.Y);
                    float gravityFactor = 0.08f;
                    float duration = distance * gravityFactor * gravityFactor;
                    duration = Mathf.Clamp(duration, 0.05f, 0.5f);

                    float delay = (float)GD.RandRange(0.01, 0.1);

                    // Apply to new seal on Map
                    if(seal.Model.Action == SealAction.Refill)
                    {
                        tweens.Add(DropSealToOriginal(seal));
                    }

                    tweens.Add(MoveTo(seal, delay, duration, Animtype.Fall));
                }

                await WaitAll(tweens);
            }
        }

        /// <summary>
        /// Drop seal to mask position
        /// Use for new Seal
        /// </summary>
        /// <param name="seal"></param>
        /// <param name="duration"></param>
        /// <returns>Tween</returns>
        private static Tween DropSealToOriginal(Seal seal,
                                    double duration = 0.2f)
        {
            Tween tween = seal.CreateTween();
            
            var target = seal.Mask.Size / 2f;

            tween.TweenProperty(seal.Sprite, "position", target, duration);

            return tween;
        }

        /// <summary>
        /// Glow Seal before destroy
        /// </summary>
        /// <param name="seal"></param>
        /// <param name="glowIntensity"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        public static Tween SealGlow(Seal seal, float glowIntensity = 2.0f, double duration = 0.1f)
        {
            Tween tween = seal.CreateTween();

            tween.TweenProperty(seal.Sprite, 
                                "self_modulate",
                                new Color(glowIntensity, glowIntensity, glowIntensity, 1f),
                                duration
                                );

            tween.TweenProperty(seal.Sprite,
                                "self_modulate",
                                Colors.White,
                                duration
                                );

            return tween;
        }

        /// <summary>
        /// Play merge and destroy seals
        /// </summary>
        /// <param name="sealToMergeList"></param>
        /// <returns></returns>
        public static async Task PlayMergeSpecialSealsAndDestroy(HashSet<Seal> sealToMergeList)
        {
            List<Tween> tweens = [];
            foreach (var seal in sealToMergeList)
            {
                if(GodotObject.IsInstanceValid(seal))
                {
                    // Create Tween
                    Tween tween = seal.CreateTween();
                    float delay = seal.Model.X * 0.05f;
                    delay = Mathf.Clamp(delay, 0.005f, 0.03f);
                    tween.TweenInterval(delay);

                    tween.SetTrans(Tween.TransitionType.Quad); 
                    tween.SetEase(Tween.EaseType.In);
                    
                    // Glow
                    tween.TweenProperty(seal.Sprite,
                                "self_modulate",
                                new Color(2.0f, 2.0f, 2.0f, 1f),
                                0.2f
                                );
                    
                    // Move
                    tween.TweenProperty(seal, "position", seal.Model.MoveTo.Value, 0.2f);
                    tween.TweenCallback(Callable.From(
                        () =>
                        {
                            seal.QueueFree();
                        }
                    ));

                    tweens.Add(tween);
                }
            }

            await WaitAll(tweens);
        }

        /// <summary>
        /// Spawn Special Seals
        /// </summary>
        /// <param name="specialSeals"></param>
        /// <returns></returns>
        public static async Task PlaySpawnSpecialSeals(HashSet<Seal> specialSeals)
        {
            List<Tween> tweens = [];
            foreach(Seal seal in specialSeals)
            {
                if(!GDObject.Check(seal)) return;
  
                Tween tween = seal.CreateTween();

                tween.TweenInterval(0.35f);

                tween.TweenCallback(Callable.From(
                    () =>
                    {
                        seal.ZIndex = 9;
                        seal.Sprite.Texture = TextureManager.Instance.GetSealTexture(seal.Model.Type);
                    }
                ));

                tween.SetTrans(Tween.TransitionType.Back); 
                tween.SetEase(Tween.EaseType.Out);

                tween.TweenProperty(seal, "scale", Vector2.One * 2f, 0.15f);

                tween.TweenProperty(seal, "scale", Vector2.One * 1.1f, 0.15f);

                tween.TweenCallback(Callable.From(
                    () =>
                    {
                        seal.ZIndex = 0;
                    }
                ));

                tweens.Add(tween);
            }

            await WaitAll(tweens);
        }
    }
}
