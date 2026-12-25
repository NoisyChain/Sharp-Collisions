using System.Collections.Generic;
using FixMath.NET;
using Godot;

namespace SharpCollisions.Sharp2D
{
    [Tool] [GlobalClass]
    public partial class CharacterController2D : SharpBody2D
    {
        [Export(PropertyHint.Range, "0,89")]
        public int SlopeLimit = 45;
        [Export(PropertyHint.Range, "0,89")]
        public int CeilingAngleLimit = 45;
        [Export] public bool KeepVelocityOnSlopes = true;
        [Export] public bool KeepSlopeVelocityOnJump = true;
        [Export] public bool StopAirVelocityOnCeiling = true;
        [Export] public bool RotateOnMovingPlatformer = true;
        [Export(PropertyHint.Layers2DPhysics)]
		public int FloorLayers = 1;

        private SurfaceData2D GroundData;
        private SurfaceData2D WallData;
        private SurfaceData2D CeilingData;

        public FixVector2 GroundNormal => GroundData.Normal;
        public Fix64 GroundAngle => FixVector2.AngleDegrees(GroundNormal, Up);
        public FixVector2 WallNormal => WallData.Normal;
        public Fix64 WallAngle => FixVector2.AngleDegrees(WallNormal, Up);
        public FixVector2 CeilingNormal => CeilingData.Normal;
        public Fix64 CeilingAngle => FixVector2.AngleDegrees(CeilingNormal, Up);

        [Export] private Label debug;
        private string debugText;

        private List<FixVector2> contactPoints = new List<FixVector2>();

        public bool IsOnGround() 
        {
            if (!HasColliders()) return false;
            return (GetCollider(0).collisionFlags & CollisionFlags.Below) > 0 && IsWalkableSlope() && GroundData.ID > -1;
        }
        public bool IsOnCeiling()
        {
            if (!HasColliders()) return false;
            return (GetCollider(0).collisionFlags & CollisionFlags.Above) > 0 && !IsAngularCeiling(CeilingAngle);
        }
        public bool IsOnWalls()
        {
            if (!HasColliders()) return false;
            return (GetCollider(0).collisionFlags & CollisionFlags.Walls) > 0;
        }

        public void Move(FixVector2 velocity)
        {
            contactPoints.Clear();
            SetLinearVelocity(velocity);
            string groundAngle = IsOnGround() ? GroundAngle.ToString() : "No Ground";
            if (debug != null && HasColliders()) debugText = "Position: " + FixedPosition +
                "\nRotation: " + FixedRotation +
                "\nVelocity: " + LinearVelocity +
                "\nNormal: " + GroundData.Normal + 
                "\nFlags: " + GetCollider(0).collisionFlags.ToString() + 
                "\nCollisions: " + ConfirmedCollisionCount() + 
                //"\nContact Point: " + (GetCollisions().Count > 0 ? GetCollision(0).ContactPoint : 0) + 
                "\nFloor angle: " + groundAngle;
            GroundData.ID = -1;
            GroundData.Normal = FixVector2.Up;
        }

        public override void _Process(double delta)
        {
            base._Process(delta);
            if (debug != null) debug.Text = debugText;
        }

        public override void RenderNode(bool debug)
        {
            base.RenderNode(debug);
            if (debug)
            {
                foreach (FixVector3 point in contactPoints)
                    CustomDebugDraw.DrawSimpleSphere((Vector3)point, Vector3.Right, Vector3.Up, Vector3.Forward, 0.2f, Colors.Orange);
            }
        }

        public void GetSurfaceData(CollisionResult2D surface)
        {
            if (!IsValidFloor(surface.CollidedWith.CollisionLayers)) return;
            Fix64 err = (Fix64)0.1;
            Fix64 surfaceDot = FixVector2.Dot(surface.Normal, Up);
            Fix64 surfaceAngle = FixVector2.AngleDegrees(surface.Normal, Up);
            //Check floor
            if (surfaceDot > err)
            {
                if (IsOnWalls() && surfaceAngle > (Fix64)(SlopeLimit + 1)) return;

                GroundData.ID = (int)surface.CollidedWith.GetBodyID();
                GroundData.Normal = surface.Normal;
                return;
            }
            //Check ceiling
            else if (surfaceDot < err)
            {
                CeilingData.ID = (int)surface.CollidedWith.GetBodyID();
                CeilingData.Normal = surface.Normal;
                return;
            }
            //Check wall
            else if (IsOnWalls() && Fix64.Abs(surfaceDot) < err)
            {
                WallData.ID = (int)surface.CollidedWith.GetBodyID();
                WallData.Normal = surface.Normal;
                return;
            }
        }

        public bool IsValidFloor(int colliderLayer)
        {
            return ((FloorLayers & colliderLayer) & SharpHelpers.mask) != 0;
        }

        public bool IsWalkableSlope()
        {
            return Fix64.Abs(GroundAngle) <= (Fix64)SlopeLimit + Fix64.One;
        }

        public bool IsAngularCeiling(Fix64 angle)
        {
            return Fix64.Abs(angle) >= (Fix64)CeilingAngleLimit + Fix64.One;
        }

        public override void OnBeginOverlap(CollisionResult2D collision)
        {
            base.OnBeginOverlap(collision);
            
            GD.Print($"Collision in! :: {collision.CollidedWith.GetBodyID()}");
        }

        public override void OnOverlap(CollisionResult2D collision)
        {
            base.OnOverlap(collision);
            GetSurfaceData(collision);
            contactPoints.Add(collision.ContactPoint);
        }

        public override void OnEndOverlap(CollisionResult2D collision)
        {
            base.OnEndOverlap(collision);
            GD.Print($"Collision out! :: {collision.CollidedWith.GetBodyID()}");
        }
    }
}
