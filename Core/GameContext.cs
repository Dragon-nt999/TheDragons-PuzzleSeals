using Godot;
using TheDragonsPuzzleSeals.Features.Seals;
using TheDragonsPuzzleSeals.Features.UI;

namespace TheDragonsPuzzleSeals.Core;
public static class GameContext
{
	private static TextureRect _egg;
    public static TextureRect Egg
    {
        get => GodotObject.IsInstanceValid(_egg) ? _egg : null;
        set => _egg = value;
    }

    private static SealType _eggType = SealType.none;
    public static SealType EggType
    {
        get => _eggType;
        set => _eggType = value;
    }
}
