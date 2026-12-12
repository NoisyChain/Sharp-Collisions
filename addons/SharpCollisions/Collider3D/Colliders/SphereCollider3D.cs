using Godot;
using FixMath.NET;

namespace SharpCollisions.Sharp3D
{
    [Tool] [GlobalClass]
    public partial class SphereCollider3D : SharpCollider3D
    {
        [Export] private float _radius
        {
            get => (float)Radius;
            set {
                if (Engine.IsEditorHint()) {  // Avoid any float values changing fixed point raw values when the game runs
                    raw_Radius = ((Fix64)value).RawValue;
                    Radius = Fix64.FromRaw(raw_Radius);
                }
            }
        }

		[ExportSubgroup("Raw Values")]
        [Export] private long raw_radius
        {
            get => Radius.RawValue;
            set
            {
                raw_Radius = value;
                Radius = Fix64.FromRaw(raw_Radius);
            }
        }

        private long raw_Radius;

        public Fix64 Radius = new Fix64();
        
        public override void Initialize()
        {
            base.Initialize();
            Shape = CollisionType3D.Sphere;
        }

        public override void DebugDrawShapes(SharpBody3D reference, bool selected)
        {
            if (!Active) return;
            if (!DrawDebugShape) return;

            Color drawColor = selected ? DebugShapeColorSelected : DebugShapeColor;
            FixVector3 newPos = FixVector3.Transform(PositionOffset, reference.FixedPosition, reference.FixedRotation * Fix64.DegToRad);
            DebugDraw3D.DrawCapsuleAb((Vector3)newPos + ((Vector3)reference.Up * (float)Radius), (Vector3)newPos - ((Vector3)reference.Up * (float)Radius), (float)Radius, drawColor);
        }

        public override void UpdateBoundingBox()
        {
            BoundingBox = CollisionMath3D.UpdateSphereBoundingBox(Center, Radius);
        }

        public override void UpdatePoints(FixVector3 position, FixVector3 rotation)
        {
            base.UpdatePoints(position, rotation);
        }
    }
}
