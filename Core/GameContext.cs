using Godot;
public static class GameContext
{
	private static TextureRect _egg;
    public static TextureRect Egg
    {
        get => GodotObject.IsInstanceValid(_egg) ? _egg : null;
        set => _egg = value;
    }
}
