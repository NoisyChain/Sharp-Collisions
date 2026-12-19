using Godot;
using Godot.Collections;
using FixMath.NET;
using System;

namespace SharpCollisions.Sharp3D
{
    [Tool] [GlobalClass]
    public partial class BoxCollider3D : ConvexShapeCollider3D
    {
        [Export] private Vector3 _extents
        {
            get => (Vector3)Extents;
            set {
                if (Engine.IsEditorHint()) {  // Avoid any float values changing fixed point raw values when the game runs
                    raw_Extents_X = ((Fix64)value.X).RawValue;
                    raw_Extents_Y = ((Fix64)value.Y).RawValue;
                    raw_Extents_Z = ((Fix64)value.Z).RawValue;
                    Extents = new FixVector3(Fix64.FromRaw(raw_Extents_X), Fix64.FromRaw(raw_Extents_Y), Fix64.FromRaw(raw_Extents_Z));
                }
            }
        }

        [ExportSubgroup("Raw Values")]
        [Export] private long raw_extents_x
        {
            get => Extents.x.RawValue;
            set
            {
                raw_Extents_X = value;
                Extents = new FixVector3(Fix64.FromRaw(raw_Extents_X), Fix64.FromRaw(raw_Extents_Y), Fix64.FromRaw(raw_Extents_Z));
            }
        }
        [Export] private long raw_extents_y
        {
            get => Extents.y.RawValue;
            set
            {
                raw_Extents_Y = value;
                Extents = new FixVector3(Fix64.FromRaw(raw_Extents_X), Fix64.FromRaw(raw_Extents_Y), Fix64.FromRaw(raw_Extents_Z));
            }
        }
        [Export] private long raw_extents_z
        {
            get => Extents.z.RawValue;
            set
            {
                raw_Extents_Z = value;
                Extents = new FixVector3(Fix64.FromRaw(raw_Extents_X), Fix64.FromRaw(raw_Extents_Y), Fix64.FromRaw(raw_Extents_Z));
            }
        }

        private long raw_Extents_X;
        private long raw_Extents_Y;
        private long raw_Extents_Z;

        public FixVector3 Extents = new FixVector3();

        public override void Initialize()
        {
            base.Initialize();
        }

        public override void DebugDrawShapes(SharpBody3D reference, bool selected)
        {
            if (!Active) return;
            if (!DrawDebugShape) return;

            Color drawColor = selected ? DebugShapeColorSelected : DebugShapeColor;

            Vector3 rot = (Vector3)((reference.FixedRotation + RotationOffset) * Fix64.DegToRad);
            Vector3 pos = (Vector3)(reference.FixedPosition + PositionOffset);
            DebugDraw3D.DrawBox(pos, Quaternion.FromEuler(rot), (Vector3)Extents * 2, drawColor, true);
        }

        protected override void CreatePolygonPoints()
        {
            FixVector3 up = FixVector3.RotateDegrees(FixVector3.Up, RotationOffset);
            FixVector3 right = FixVector3.RotateDegrees(FixVector3.Right, RotationOffset);
            FixVector3 forward = FixVector3.RotateDegrees(FixVector3.Forward, RotationOffset);
            FixVector3 pointX = right * Extents.x;
            FixVector3 pointY = up * Extents.y;
            FixVector3 pointZ = forward * Extents.z;
            FixVector3 negPointX = -pointX;
            FixVector3 negPointY = -pointY;
            FixVector3 negPointZ = -pointZ;
            Points = [
                negPointX + negPointY + pointZ,
                negPointX + negPointY + negPointZ,
                pointX + negPointY + negPointZ,
                pointX + negPointY + pointZ,
                negPointX + pointY + pointZ,
                negPointX + pointY + negPointZ,
                pointX + pointY + negPointZ,
                pointX + pointY + pointZ
            ];
        }

        protected override void CreateFaces()
        {
            Faces = new Array<Vector3I>()
            {
                new Vector3I(0, 1, 2),
                new Vector3I(0, 2, 3),
                new Vector3I(4, 1, 0),
                new Vector3I(1, 4, 5),
                new Vector3I(5, 2, 1),
                new Vector3I(2, 5, 6),
                new Vector3I(7, 3, 2),
                new Vector3I(6, 7, 2),
                new Vector3I(0, 3, 4),
                new Vector3I(7, 4, 3),
                new Vector3I(6, 5, 4),
                new Vector3I(7, 6, 4),
            };
        }

        protected override void UpdatePolygonPoints(FixVector3 position, FixVector3 rotation)
        {
            CreatePolygonPoints();
            for (int i = 0; i < Points.Length; i++)
            {
				Points[i] = FixVector3.Transform(Points[i] + PositionOffset, position, rotation);
            }
        }
    }
}
