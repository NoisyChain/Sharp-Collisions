using Godot;
using FixMath.NET;
using SharpCollisions.Sharp3D;

[Tool] [GlobalClass]
public partial class BallPhysics3D : SharpBody3D
{
    private FixVector3 Direction;

    public override void _Ready()
    {
        base._Ready();
        Direction = FixVector3.Normalize(FixVector3.Zero - FixedPosition);
        Direction.y = Fix64.Zero;
        SetLinearVelocity(Direction * Fix64.Two);
    }

    public override void OnBeginOverlap(CollisionResult3D collision)
    {
        Direction = collision.Normal;
        SetLinearVelocity(Direction * Fix64.Two);
    }

    public override void _FixedProcess(Fix64 delta)
    {
        SetLinearVelocity(Direction);
    }
}
