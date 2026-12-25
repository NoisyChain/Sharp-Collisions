using Godot;

namespace SharpCollisions.Sharp3D
{
	[Tool] [GlobalClass]
	public partial class SharpRenderer3D : Node3D
	{
		[Export] private SharpTransform3D transform;
		[Export] private bool ActiveAsVisible = true;
		[Export] private bool ViewPosition = true;
		[Export] private bool ViewRotation = true;
		[Export] private bool InterpolatePosition;
		[Export] private bool InterpolateRotation;
		[Export(PropertyHint.Range, "1,20")] private float positionInterpolationIntensity = 10f;
		[Export(PropertyHint.Range, "1,20")] private float rotationInterpolationIntensity = 10f;

        public override void _Ready()
        {
            base._Ready();
			ProcessMode = ProcessModeEnum.Always;
			GlobalPosition = (Vector3)transform.FixedPosition;
			GlobalRotation = (Vector3)transform.FixedRotation;
        }

		public override void _Process(double delta)
		{
			if (!IsInstanceValid(this)) return; // Necessary to avoid checking disposed nodes
			if (transform == null) return;

			base._Process(delta);

			if (ViewPosition) GlobalPosition = GetTargetPosition3D(delta);
			if (ViewRotation) GlobalRotationDegrees = GetTargetRotation3D(delta);
		}

		private Vector3 GetTargetPosition3D(double delta)
		{
			if (Engine.IsEditorHint()) return (Vector3)transform.FixedPosition;
			
			if (!InterpolatePosition) return transform.result.position;

			return GlobalPosition.Lerp(transform.result.position, positionInterpolationIntensity * 10f * (float)delta);
		}

		private Vector3 GetTargetRotation3D(double delta)
		{
			if (Engine.IsEditorHint()) return (Vector3)transform.FixedRotation;
			
			if (!InterpolateRotation) return transform.result.rotation;
			
			Quaternion baseRoation = GlobalBasis.GetRotationQuaternion();
			Quaternion targetRotation = Quaternion.FromEuler(transform.result.rotation * (Mathf.Pi / 180f));
			Quaternion result = baseRoation.Slerp(targetRotation, rotationInterpolationIntensity * 10f * (float)delta).Normalized();
			return result.GetEuler() * (180f / Mathf.Pi);
		}
	}
}
