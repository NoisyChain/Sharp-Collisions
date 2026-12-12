using Godot;
using FixMath.NET;

namespace SharpCollisions.Sharp2D
{
    [Tool] [GlobalClass]
    public partial class CircleCollider2D : SharpCollider2D
    {
		[Export] private float _radius
        {
            get =>(float)Radius;
            set
            {
                if (Engine.IsEditorHint()) // Avoid any float values changing fixed point raw values when the game runs
                {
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

        public Fix64 Radius;
        
        public override void Initialize()
        {
            base.Initialize();
            Shape = CollisionType2D.Circle;
        }

		public override void DebugDrawShapes(SharpBody2D reference, bool selected)
		{
			if (!Active) return;
			if (!DrawDebugShape) return;

            Color drawColor = selected ? DebugShapeColorSelected : DebugShapeColor;
			FixVector2 newPos = FixVector2.Transform(PositionOffset, reference.FixedPosition, reference.FixedRotation * Fix64.DegToRad);
            DebugDraw3D.DrawCapsuleAb((Vector3)newPos + ((Vector3)reference.Up * (float)Radius), (Vector3)newPos - ((Vector3)reference.Up * (float)Radius), (float)Radius, drawColor);
		}

        public override void UpdateBoundingBox()
		{
			BoundingBox = CollisionMath2D.UpdateCircleBoundingBox(Center, Radius);
		}

        public override void UpdatePoints(FixVector2 position, Fix64 rotation)
        {
            base.UpdatePoints(position, rotation);
        }
    }
}
