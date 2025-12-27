using Godot;
using System;

public partial class ColorRect : Godot.ColorRect
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        var colorRect = GetNode<ColorRect>("ColorRect");
        var shaderMaterial = (ShaderMaterial)colorRect.Material;

        // Set screen pixel size (1 / screen resolution)
        Vector2 screenSize = GetViewport().GetVisibleRect().Size;
        shaderMaterial.SetShaderParameter("screen_pixel_size", new Vector2(1.0f / screenSize.X, 1.0f / screenSize.Y));

    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
