using Godot;

namespace SharpCollisions.Sharp2D
{
	[Tool] [GlobalClass]
	public partial class SharpRenderer2D : Node3D
	{
		[Export] private SharpTransform2D transform;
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
			GlobalRotation = new Vector3(0.0f, 0.0f, (float)transform.FixedRotation);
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

			Vector3 positionResult = new Vector3(transform.result.position.X, transform.result.position.Y, 0.0f);
			
			if (!InterpolatePosition) return positionResult;

			return GlobalPosition.Lerp(positionResult, positionInterpolationIntensity * 10f * (float)delta);			
		}

		private Vector3 GetTargetRotation3D(double delta)
		{
			if (Engine.IsEditorHint()) return new Vector3(0.0f, 0.0f, (float)transform.FixedRotation);

			Vector3 rotationResult = new Vector3(0.0f, 0.0f, transform.result.rotation);
			
			if (!InterpolateRotation) return rotationResult;

			Quaternion baseRoation = GlobalBasis.GetRotationQuaternion();
			Quaternion targetRotation = Quaternion.FromEuler(rotationResult * (Mathf.Pi / 180f));
			Quaternion result = baseRoation.Slerp(targetRotation, rotationInterpolationIntensity * 10f * (float)delta).Normalized();
			return result.GetEuler() * (180f / Mathf.Pi);
		}
	}
}
