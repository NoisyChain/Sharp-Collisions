using Godot;
using System;
using FixMath.NET;

namespace SharpCollisions.Sharp2D
{
	[GlobalClass]
	public partial class PlayerExample2D : SharpNode
	{
		[Export] private CharacterController2D controller;

		private FixVector2 VerticalVelocity;
        private FixVector2 LateralVelocity;
        private FixVector2 UpVector = FixVector2.Up;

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
            if (controller.IsOnGround())
            {
                UpVector = controller.GroundNormal;
                VerticalVelocity = -UpVector;
                if (Input.IsActionPressed("left") && !Input.IsActionPressed("right"))
                    LateralVelocity = FixVector2.Left;
                if (!Input.IsActionPressed("left") && Input.IsActionPressed("right"))
                    LateralVelocity = FixVector2.Right;
                if (!Input.IsActionPressed("left") && !Input.IsActionPressed("right"))
                    LateralVelocity = FixVector2.Zero;

                LateralVelocity = FixVector2.Reject(LateralVelocity, UpVector);
                if (controller.KeepVelocityOnSlopes)
                    LateralVelocity = FixVector2.Normalize(LateralVelocity);
                LateralVelocity *= speed;

                if (Input.IsActionPressed("jump"))
                {
                    UpVector = FixVector2.Up;
                    if (!controller.KeepSlopeVelocityOnJump)
                    {
                        LateralVelocity = FixVector2.Reject(LateralVelocity, UpVector);
                        LateralVelocity = FixVector2.Normalize(LateralVelocity);
                        LateralVelocity *= speed;
                    }

                    VerticalVelocity = UpVector * jumpSpeed;
                }
            }
            else
            {
                UpVector = FixVector2.Up;

                if (controller.StopAirVelocityOnCeiling && controller.IsOnCeiling())
                    //Add a bit of extra force or else the body gets stuck on the ceiling for some reason
                    VerticalVelocity = -UpVector * ceilingUnstickForce;
                
                VerticalVelocity -= UpVector * gravity * delta;
                
                if (VerticalVelocity.y < -fallSpeedLimit)
                    VerticalVelocity = -UpVector * fallSpeedLimit;
            }

            VerticalVelocity -= UpVector * gravity * delta;
                
                if (VerticalVelocity.y < -fallSpeedLimit)
                    VerticalVelocity = -UpVector * fallSpeedLimit;
            
            FixVector2 finalVelocity = LateralVelocity + VerticalVelocity;
		    
            if (FixVector2.Distance(controller.FixedPosition, FixVector2.Zero) > worldBounds)
            { 
                LateralVelocity = FixVector2.Zero;
                VerticalVelocity = FixVector2.Zero;
                controller.SetPosition(FixVector2.Zero);
            }

            if (Input.IsActionPressed("rotate_left") && !Input.IsActionPressed("rotate_right"))
                controller.FixedRotation -= new Fix64(45) * delta;
            if (!Input.IsActionPressed("rotate_left") && Input.IsActionPressed("rotate_right"))
                controller.FixedRotation += new Fix64(45) * delta;

            controller.Move(finalVelocity);

            //GD.Print(Collisions.Count);

            /*if (Input.IsActionPressed("ui_page_up"))
            {
                RotateDegrees((Fix64)90 * delta);
            }
            if (Input.IsActionPressed("ui_page_down"))
            {
                RotateDegrees((Fix64)(-90) * delta);
            }
            Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_down", "ui_up");
		    FixVector2 FixInput = inputDir != Vector2.Zero ? 
                        FixVector2.Normalize((FixVector2)inputDir) : FixVector2.Zero;
            FixVector2 finalVelocity = FixInput * (Fix64)2;
            if (Input.IsActionPressed("ui_left"))
                RotateDegrees((Fix64)90 * delta);
            if (Input.IsActionPressed("ui_right"))
                RotateDegrees((Fix64)(-90) * delta);

            FixVector2 targetPos = Manager.GetBodyByIndex(1).Position;
            FixVector2 directionToTarget = targetPos - Position;

            Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_down", "ui_up");
		    FixVector2 FixInput = inputDir != Vector2.Zero ? 
                        FixVector2.Normalize((FixVector2)inputDir) : FixVector2.Zero;

            Fix64 relativeRotation = FixVector2.Angle(directionToTarget + FixVector2.Up, FixVector2.Up);
            Fix64 correctedRotation = relativeRotation + Fix64.PiOver2;

            FixVector2 rotatedInput = FixVector2.Rotate(FixInput, correctedRotation);
		    
            FixVector2 finalVelocity = rotatedInput * (Fix64)2;

            SetRotation(correctedRotation);
            SetVelocity(finalVelocity);
            
            GD.Print(FixVector2.Length(directionToTarget));*/
        }
		
	}
}
