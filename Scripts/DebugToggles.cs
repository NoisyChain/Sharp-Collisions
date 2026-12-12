using Godot;
using SharpCollisions;
using System;

public partial class DebugToggles : Control
{
	[Export] private SharpManager manager;
	[Export] private CheckBox check_DrawShape;
	[Export] private CheckBox check_DrawPartitioning;

	private void _on_check_box_shapes_pressed()
	{
		manager.ToggleDebugDrawShapes(check_DrawShape.ButtonPressed);
	}

	private void _on_check_box_space_pressed()
	{
		manager.ToggleDebugDrawSpacePartitioning(check_DrawPartitioning.ButtonPressed);
	}
	
}
