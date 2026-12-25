using Godot;
using FixMath.NET;
using SharpCollisions.Sharp2D;

[Tool] [GlobalClass]
public partial class BallPhysics2D : SharpBody2D
{
    private FixVector2 Direction;

    public override void _Ready()
    {
        base._Ready();
        Direction = FixVector2.Normalize(FixVector2.Zero - FixedPosition);
        SetLinearVelocity(Direction * Fix64.Two);
    }

    public override void OnBeginOverlap(CollisionResult2D collision)
    {
        Direction = collision.Normal;
        SetLinearVelocity(Direction * Fix64.Two);
    }
}
