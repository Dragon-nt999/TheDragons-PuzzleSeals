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

    private static int _eggReceivePowerNumber = 0;
    public static int EggReceivePowerNumber
    {
        get => _eggReceivePowerNumber;
        set => _eggReceivePowerNumber = value;
        /*set
        {
            if(value > 9)
            {
                _eggReceivePowerNumber = 1;
                _eggType = SealType.none;
            }
            else
            {
                _eggReceivePowerNumber = value;
            }
        }*/
    }
}
