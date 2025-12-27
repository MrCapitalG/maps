using Godot;
using System;
using System.Linq;

public partial class Triangle : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        // Create a MeshInstance3D
        var meshInstance = new MeshInstance3D();

        // Create the mesh
        var mesh = new ArrayMesh();
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);

        // Define triangle vertices
        arrays[(int)Mesh.ArrayType.Vertex] = new Godot.Collections.Array<Vector3>
        {
            new Vector3(0, 0, 0),
            new Vector3(10, 0, 0),
            new Vector3(0, 10, 0)
        }.ToArray();

        // Define triangle indices
        arrays[(int)Mesh.ArrayType.Index] = new Godot.Collections.Array<int> { 0, 1, 2 }.ToArray();

        // Add surface to mesh
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        meshInstance.Mesh = mesh;

        // Optional: add a red material
        var material = new StandardMaterial3D();
        material.AlbedoColor = new Color(1, 0, 0); // Red
        meshInstance.SetSurfaceOverrideMaterial(0, material);

        // Add to scene
        AddChild(meshInstance);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
