using Godot;
using System;
using FixMath.NET;

namespace SharpCollisions.Sharp3D
{
	[GlobalClass]
	public partial class PlayerExample3D : SharpNode
	{
		[Export] private CharacterController3D controller;

		private FixVector3 VerticalVelocity;
        private FixVector3 LateralVelocity;
        private FixVector3 UpVector = FixVector3.Up;

        private Fix64 speed = Fix64.Two;
        private Fix64 jumpSpeed = (Fix64)5;
        private Fix64 gravity = (Fix64)9.81f;
        private Fix64 fallSpeedLimit = (Fix64)10;
        private Fix64 ceilingUnstickForce = (Fix64)1.25f;
        private Fix64 worldBounds = (Fix64)10;

        public override void _Instance()
        {
            base._Instance();
			controller._Instance();
        }


		public override void _FixedProcess(Fix64 delta)
        {
            /*FixVector3 AddDegrees = new FixVector3(Fix64.Zero, Fix64.Zero, (Fix64)90);

            
            if (Input.IsActionPressed("ui_home"))
            {
                RotateDegrees(AddDegrees * delta);
            }
            if (Input.IsActionPressed("ui_end"))
            {
                RotateDegrees(-AddDegrees * delta);
            }
            if (Input.IsActionPressed("ui_page_up"))
                Input3D.y = Fix64.One;
            else if (Input.IsActionPressed("ui_page_down"))
                Input3D.y = Fix64.NegativeOne;
            */

            if (controller.IsOnGround())
            {
                UpVector = controller.GroundNormal;
                VerticalVelocity = -UpVector;
                if (Input.IsActionPressed("left"))
                    LateralVelocity.x = Fix64.NegativeOne;
                else if (Input.IsActionPressed("right"))
                    LateralVelocity.x = Fix64.One;
                else
                    LateralVelocity.x = Fix64.Zero;
                
                if (Input.IsActionPressed("up"))
                    LateralVelocity.z = Fix64.NegativeOne;
                else if (Input.IsActionPressed("down"))
                    LateralVelocity.z = Fix64.One;
                else
                    LateralVelocity.z = Fix64.Zero;
                LateralVelocity = FixVector3.Normalize(LateralVelocity);

                //LateralVelocity = FixVector3.Reject(LateralVelocity, UpVector);
                //if (KeepVelocityOnSlopes)
                    //LateralVelocity = FixVector3.Normalize(LateralVelocity);
                
                LateralVelocity *= speed;

                if (Input.IsActionPressed("jump"))
                {
                    UpVector = FixVector3.Up;
                    if (!controller.KeepSlopeVelocityOnJump)
                    {
                        LateralVelocity = FixVector3.Reject(LateralVelocity, UpVector);
                        LateralVelocity = FixVector3.Normalize(LateralVelocity);
                        LateralVelocity *= speed;
                    }

                    VerticalVelocity = UpVector * jumpSpeed;
                }
            }
            else
            {
                UpVector = FixVector3.Up;

                //if (StopAirVelocityOnCeiling && GetCeiling() != null && !IsAngularCeiling())
                    //Add a bit of extra force or else the body gets stuck on the ceiling for some reason
                    //VerticalVelocity = -UpVector * ceilingUnstickForce;
                
                VerticalVelocity -= UpVector * gravity * delta;
                
                if (VerticalVelocity.y < -fallSpeedLimit)
                    VerticalVelocity = -UpVector * fallSpeedLimit;
            }
            
            FixVector3 finalVelocity = LateralVelocity + VerticalVelocity;
		    
            if (FixVector3.Distance(controller.FixedPosition, FixVector3.Zero) > worldBounds)
            { 
                LateralVelocity = FixVector3.Zero;
                VerticalVelocity = FixVector3.Zero;
                controller.SetPosition(FixVector3.Up);
            }

			controller.Move(finalVelocity);            
        }
	}
}
