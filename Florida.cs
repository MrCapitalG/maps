using Godot;
using System.Collections.Generic;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.IO.Esri;
using System.Linq;

public partial class Florida : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!this.Visible)
		{
			return;
		}
		
		var shapefilePath = ProjectSettings.GlobalizePath("res://data/tl_2025_us_state.shp");
		
		Geometry stateGeometry;
		foreach (var feature in Shapefile.ReadAllFeatures(shapefilePath))
		{
			var found = false;

			foreach (var attrName in feature.Attributes.GetNames())
			{
				if (attrName == "NAME" && feature.Attributes[attrName] as string == "Florida")
				{
					GD.Print($"{attrName}: {feature.Attributes[attrName]}");
					found = true;
					break;
				}
			}

			if (found)
			{
				stateGeometry = feature.Geometry;
				var polygons = PolygonalExtracter.GetPolygonals<List<Geometry>>(stateGeometry);

				//var polygon = new List<Vector3>();
				var polygon = new List<Vector3>();

				//var i = 0;
				GD.Print($"Total Coordinates: {stateGeometry.NumPoints}");
				GD.Print($"Number of Geometries: {stateGeometry.NumGeometries}");
				GD.Print($"Number of Polygons: {polygons.Count}");

				foreach (var statePolygon in polygons)
				{
					for (var index = 0; index < statePolygon.Coordinates.Length; index++)
					{
						var coordinate = statePolygon.Coordinates[index];

						/*polygon.Add(new Vector3((float)coordinate.X + 80, (float)coordinate.Y - 25, 0));
						if (index < 3)
						{
							GD.Print($"X: {polygon[index].X} Y: {polygon[index].Y}");
						}*/

						polygon.Add(new Vector3(-(float)coordinate.X, 0, (float)coordinate.Y));
						/*if (index < 6)
						{
							GD.Print($"X: {polygon[index].X} Y: {polygon[index].Y}");
						}

						if(index == 6)
                        {
							break;
                        }*/
					}

					GD.Print($"Total Vertices in List: {polygon.Count}");
					GD.Print($"Total Vertices in polygon coordinates: {statePolygon.Coordinates.Length}");

					var mesh = new ArrayMesh();

					// Define arrays for vertices and indices
					var arrays = new Godot.Collections.Array();
					var verts = new Godot.Collections.Array<Vector3>(polygon);
					//var indices = new Godot.Collections.Array<int> { 0, 1, 2 }; // Triangle
					var indices = new Godot.Collections.Array<int>();
					for (var index = 0; index < statePolygon.Coordinates.Length; index++)
					{
						indices.Add(index);
					}

					arrays.Resize((int)Mesh.ArrayType.Max);
					arrays[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
					arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();

					// Add surface to mesh
					mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.LineStrip, arrays);

					// Create MeshInstance3D and assign mesh
					var meshInstance = new MeshInstance3D();
					meshInstance.Mesh = mesh;

					var material = new StandardMaterial3D();
					material.AlbedoColor = new Color(0, 1, 0); // Green
					meshInstance.SetSurfaceOverrideMaterial(0, material);

					AddChild(meshInstance);
				}

				//GD.Print($"     SHAPE: {feature.Geometry}");
				//GD.Print();
				break;
			}
		}
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
