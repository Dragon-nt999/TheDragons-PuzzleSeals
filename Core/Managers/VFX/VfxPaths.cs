
using System.Collections.Generic;

namespace TheDragonsPuzzleSeals.Core.Managers
{
	public static class VfxPaths
	{
		private static readonly Dictionary<VfxType, string> Paths = new()
		{
			{VfxType.ExplosionSeal, "res://Core/VFX/ExplosionSealVFX.tscn"},
			{VfxType.FlyingPowerSeal, "res://Core/VFX/FlySealPowerVFX.tscn"}
		};

		public static string GetPath(this VfxType type)
		{
			return Paths.TryGetValue(type, out var path) ? path : string.Empty;
		}
	}
}

