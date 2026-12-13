using Godot;

namespace TheDragonsPuzzleSeals.Features.Seals
{
    public class SealModel(int x, int y, SealType type)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
        public SealType Type { get; set; } = type;
        public SealAction? Action { get; set; } = null;
        public Vector2? MoveTo { get; set; } = null;
    }

}
