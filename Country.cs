using System.Collections.Generic;
using System.Linq;
using Godot;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.IO.Esri;


public partial class Country : Node3D
{
	public override void _Ready()
	{
		if (!this.Visible)
		{
			return;
		}

		/*var shapefilePath = ProjectSettings.GlobalizePath("res://data/tl_2025_us_state.shp");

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

				var polygon = new List<Vector2>();
				//var i = 0;
				GD.Print($"Total Coordinates: {stateGeometry.NumPoints}");
				GD.Print($"Number of Geometries: {stateGeometry.NumGeometries}");
				GD.Print($"Number of Polygons: {polygons.Count}");

				foreach (var statePolygon in polygons)
				{
					for (var index = 0; index < statePolygon.Coordinates.Length; index++)
					{
						var coordinate = statePolygon.Coordinates[index];

						polygon.Add(new Vector2((float)coordinate.X + 80, (float)coordinate.Y - 25));
						//GD.Print($"X: {coordinate.X} Y: {coordinate.Y}");

						if (index > 2500)
							break;
					}

					// Very last vertex must be the starting vertex
					//polygon.Add(new Vector2((float)statePolygon.Coordinates[0].X + 80, (float)statePolygon.Coordinates[0].Y - 25));

					GD.Print($"Total Vertices in List: {polygon.Count}");
					GD.Print($"Total Vertices in polygon coordinates: {statePolygon.Coordinates.Length}");

					CsgPolygon3D myStatePolygon = new CsgPolygon3D();
					myStatePolygon.Polygon = polygon.ToArray();
					myStatePolygon.Depth = 1.0f;
					myStatePolygon.Mode = CsgPolygon3D.ModeEnum.Depth;

					var stateMaterial = new StandardMaterial3D();
					stateMaterial.AlbedoColor = new Color(1.0f, 0.0f, 0.0f);
					myStatePolygon.Material = stateMaterial;
					AddChild(myStatePolygon);
				}

				//GD.Print($"     SHAPE: {feature.Geometry}");
				//GD.Print();
				break;
			}
		}

		/*var polygon = new Vector2[]
		{
			new Vector2(-1, -1),
			new Vector2(1, -1),
			new Vector2(1, 1),
			new Vector2(-1, 1)
		};*/

		//countryPolygon.Polygon = polygon;
		//countryPolygon.Depth = 2.0f;
		//countryPolygon.Mode = CsgPolygon3D.ModeEnum.Depth;
		//countryPolygon.PathLocal = true;

		//var mat = new StandardMaterial3D();
		//mat.AlbedoColor = new Color(1.0f, 0.0f, 0.0f);
		//countryPolygon.Material = mat;

		//AddChild(countryPolygon);

		CsgPolygon3D box = new CsgPolygon3D();
		var boxPolygon = new Vector2[]
		{
			new Vector2(-1, -1),
			new Vector2(1, -1),
			new Vector2(1, 1),
			new Vector2(-1, 1)
		};

		box.Polygon = boxPolygon;
		box.Depth = 2.0f;
		box.Mode = CsgPolygon3D.ModeEnum.Depth;
		//box.PathLocal = true;

		var mat2 = new StandardMaterial3D();
		mat2.AlbedoColor = new Color(0.0f, 1.0f, 0.0f);
		box.Material = mat2;

		//AddChild(box);
	}

	public override void _Process(double delta)
	{
	}
}