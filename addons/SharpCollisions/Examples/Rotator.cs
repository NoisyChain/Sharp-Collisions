using Godot;
using FixMath.NET;
using SharpCollisions.Sharp3D;
using SharpCollisions;

[Tool] [GlobalClass]
public partial class Rotator : SharpNode
{
    private FixVector3 _rotationSpeed => (FixVector3)RotationSpeed;
    
    [Export] private Vector3 RotationSpeed;
    [Export] private SharpBody3D Body;

    public override void _FixedProcess(Fix64 delta)
    {
        Body.SetAngularVelocity(_rotationSpeed * delta);
    }
}
