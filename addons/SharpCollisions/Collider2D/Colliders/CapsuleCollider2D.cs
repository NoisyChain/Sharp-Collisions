using Godot;
using FixMath.NET;
using System;

namespace SharpCollisions.Sharp2D
{
    [Tool]
    [GlobalClass]
    public partial class CapsuleCollider2D : SharpCollider2D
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

        [Export] private float _height
        {
            get =>(float)Height;
            set
            {
                if (Engine.IsEditorHint()) // Avoid any float values changing fixed point raw values when the game runs
                {
                    raw_Height = ((Fix64)value).RawValue;
                    Height = Fix64.FromRaw(raw_Height);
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
        [Export] private long raw_height
        {
            get => Height.RawValue;
            set
            {
                raw_Height = value;
                Height = Fix64.FromRaw(raw_Height);
            }
        }

        private long raw_Radius;
        private long raw_Height;

        public Fix64 Radius = new Fix64();
        public Fix64 Height = new Fix64();

        public FixVector2 UpperPoint { get; private set; }
        public FixVector2 LowerPoint { get; private set; }

        public override void Initialize()
        {
            base.Initialize();
            Shape = CollisionType2D.Capsule;
            //CreateCapsulePoints();
        }

        public override void DebugDrawShapes(SharpBody2D reference, bool selected)
        {
            if (!Active) return;
            if (!DrawDebugShape) return;

            Color drawColor = selected ? DebugShapeColorSelected : DebugShapeColor;

            //float scaledRadius = (float)Radius;
            //Fix64 scaledHeight = Fix64.Max(Height, Radius);

            //Vector2 PosOffset = (Vector2)PositionOffset;
            //float RotOffset = (float)(RotationOffset * Fix64.DegToRad);

            //Vector2 upPoint = PosOffset + (Vector2.Up * scaledHeight );
            //Vector2 lowPoint = PosOffset - (Vector2.Up * scaledHeight);

            //Vector2 upperPoint0 = SharpHelpers.Rotate2D(upPoint, RotOffset);
            //Vector2 lowerPoint0 = SharpHelpers.Rotate2D(lowPoint, RotOffset);
            //Vector2 upperPoint = SharpHelpers.Transform2D(upperPoint0, (Vector2)reference.FixedPosition, (float)(reference.FixedRotation * Fix64.DegToRad));
            //Vector2 lowerPoint = SharpHelpers.Transform2D(lowerPoint0, (Vector2)reference.FixedPosition, (float)(reference.FixedRotation * Fix64.DegToRad));

            //Vector3 upperPoint3D = new Vector3(upperPoint.X, upperPoint.Y, 0);
            //Vector3 lowerPoint3D = new Vector3(lowerPoint.X, lowerPoint.Y, 0);

            Fix64 clampedHeight = Fix64.Max(Height, Radius);
            FixVector2 upPoint = FixVector2.RotateDegrees(FixVector2.Up * clampedHeight, RotationOffset);
            FixVector2 lowPoint = FixVector2.RotateDegrees(FixVector2.Down * clampedHeight, RotationOffset);
            FixVector2 upperPoint = FixVector2.TransformDegrees(upPoint + PositionOffset, reference.FixedPosition, reference.FixedRotation);
            FixVector2 lowerPoint = FixVector2.TransformDegrees(lowPoint + PositionOffset, reference.FixedPosition, reference.FixedRotation);
            
            DebugDraw3D.DrawCapsuleAb((Vector3)upperPoint, (Vector3)lowerPoint, (float)Radius, drawColor);
        }

        public override void UpdateBoundingBox()
		{
            BoundingBox = CollisionMath2D.UpdateCapsuleBoundingBox(UpperPoint, LowerPoint, Radius);
		}

        private void UpdateCapsulePoints(FixVector2 position, Fix64 rotation)
        {
            FixVector2 CapsuleDirection = new FixVector2(Fix64.Zero, Height - Radius);
            UpperPoint = FixVector2.Rotate(CapsuleDirection, RotationOffset * Fix64.DegToRad);
            LowerPoint = -UpperPoint;
            UpperPoint = FixVector2.Transform(UpperPoint + PositionOffset, position, rotation);
            LowerPoint = FixVector2.Transform(LowerPoint + PositionOffset, position, rotation);
        }

        public override void UpdatePoints(FixVector2 position, Fix64 rotation)
        {
            UpdateCapsulePoints(position, rotation);
            base.UpdatePoints(position, rotation);
        }
    }
}
