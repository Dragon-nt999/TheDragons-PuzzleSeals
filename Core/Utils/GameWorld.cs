using Godot;

namespace TheDragonsPuzzleSeals.Core.Utils;
public static class GameWorld
{
    public static Vector2 ConvertPositionToWorld(Control target, Node2D node)
    {
        Vector2 nodeCenterLocal = target.Size * 0.5f;
        Vector2 screenPos = target.GetGlobalTransformWithCanvas() * nodeCenterLocal;

        Transform2D mapCanvasTransform = node.GetViewport().GetCanvasTransform();
        Vector2 worlPos = mapCanvasTransform.AffineInverse() * screenPos;

        return worlPos;
    }
}