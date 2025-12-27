using Godot;
using System.Collections.Generic;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.IO.Esri;
using NetTopologySuite.IO.Esri.Shapefiles.Readers;
using NetTopologySuite.Triangulate.Polygon;
using System.Linq;
using System.IO;

public partial class States : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var import = false;
		var entities = "countries"; // or "states"

		GD.Print($"Loading {entities}...");

		var countryFiles = Directory.GetFiles(ProjectSettings.GlobalizePath($"user://countries"));
		var stateFiles = Directory.GetFiles(ProjectSettings.GlobalizePath($"user://states"));

		var allTheThings = countryFiles.Concat(stateFiles);

		if(allTheThings.Any() && !import)
        {
			// This loads way faster because the meshes are already generated; we're just loading them
			foreach(var file in allTheThings)
			{
				if(file.Contains("United States"))
                {
                    continue;
                }

				char delimiter = '\\';

				var entityName = "";
				int index = file.LastIndexOf(delimiter);
				GD.Print(file);
				if (index >= 0 && index < file.Length - 1)
				{
					entityName = file.Substring(index + 1).Replace(".tres", "");
					GD.Print(entityName);
				}

            	var arrayMesh = ResourceLoader.Load<ArrayMesh>(file);

				var meshInstance = new MeshInstance3D();
				meshInstance.Name = $"{entityName}-mesh";
				meshInstance.Mesh = arrayMesh;
				meshInstance.MaterialOverride = GetEntityMaterial();

				var edgeList = ExtractBoundaryEdges(meshInstance.Mesh);
								
				// Lines
				// - Very clean, but cannot change thinkness unfortunately
				var immediateEdgeMesh = new ImmediateMesh();
				immediateEdgeMesh.SurfaceBegin(Mesh.PrimitiveType.Lines);
				foreach(var edge in edgeList)
                {
                    foreach(var vert in edge)
					{
                    	immediateEdgeMesh.SurfaceAddVertex(vert);
					}
                }
				immediateEdgeMesh.SurfaceEnd();

				// Quads
				// - These can be thick by making them larger based on thickness scaling
				/*float thickness = 0.05f;
				Vector3 up = new Vector3(0, 1, 0); // vertical offset
				immediateEdgeMesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
				foreach (var line in edgeList)
				{
					Vector3 v1 = line[0];
					Vector3 v2 = line[1];

					Vector3 edgeDir = (v2 - v1);
					edgeDir.Y = 0; // flatten to XZ plane
					edgeDir = edgeDir.Normalized();

					// Offset vertically
					//Vector3 offset = up * thickness;
					Vector3 offset = new Vector3(-edgeDir.Z, 0, edgeDir.X) * thickness;

					// Four corners of the quad
					Vector3 p1 = v1 + offset;
					Vector3 p2 = v1 - offset;
					Vector3 p3 = v2 + offset;
					Vector3 p4 = v2 - offset;

					// Triangle 1
					immediateEdgeMesh.SurfaceAddVertex(p1);
					immediateEdgeMesh.SurfaceAddVertex(p2);
					immediateEdgeMesh.SurfaceAddVertex(p3);

					// Triangle 2
					immediateEdgeMesh.SurfaceAddVertex(p2);
					immediateEdgeMesh.SurfaceAddVertex(p4);
					immediateEdgeMesh.SurfaceAddVertex(p3);
				}
				immediateEdgeMesh.SurfaceEnd();
				*/

				StandardMaterial3D material = new StandardMaterial3D();
				material.AlbedoColor = new Color(0, 0, 0);

				var edgeMesh = new MeshInstance3D();
				edgeMesh.Name = $"{entityName}-edge";
				edgeMesh.Translate(new Vector3(0, .01f, 0));
				edgeMesh.Mesh = immediateEdgeMesh;
				edgeMesh.MaterialOverride = material;

				/*var meshInstanceEdge = new MeshInstance3D();
				meshInstanceEdge.Scale = new Vector3(1.5f, 1.5f, 1.5f);
				meshInstanceEdge.Mesh = arrayMesh;
				meshInstanceEdge.MaterialOverride = GetEntityEdgeMaterial();
				AddChild(meshInstanceEdge);*/

				var arrays = meshInstance.Mesh.SurfaceGetArrays(0);
				var vertices = (Vector3[])arrays[(int)Mesh.ArrayType.Vertex];
				var indices = (int[])arrays[(int)Mesh.ArrayType.Index];

				var triangles = new Godot.Collections.Array<Vector3>();
				for (int i = 0; i < indices.Length; i += 3)
				{
					triangles.Add(vertices[indices[i]]);
					triangles.Add(vertices[indices[i + 1]]);
					triangles.Add(vertices[indices[i + 2]]);
				}

				var shape = new ConcavePolygonShape3D();
				shape.Data = triangles.ToArray();

				var collision = new CollisionShape3D();
				collision.Name = $"{entityName}-collision";
				collision.Shape = shape;

				var staticBody = new StaticBody3D();
				staticBody.Name = $"{entityName}-static";
				staticBody.SetMeta("id", entityName);
				staticBody.AddChild(meshInstance);
				staticBody.AddChild(collision);
				staticBody.AddChild(edgeMesh);
				AddChild(staticBody);
			}
        }
		else
        {
			// Much slower as we're generating thousands of meshes, merging them into single entity meshes and saving them off to disk
        	var shapefilePath = "";
			if (entities == "states")
			{
				shapefilePath = ProjectSettings.GlobalizePath("res://data/states/US_State_Boundaries.shp");
			}
			else if (entities == "countries")
			{
				//https://public.opendatasoft.com/explore/assets/georef-world-country-millesime/export/
				shapefilePath = ProjectSettings.GlobalizePath("res://data/countries/country_shapes.shp");
			}
			else if (entities == "roads")
			{
				//https://hub.arcgis.com/datasets/05ee740890f64cb19e8de83da3dd628b_0/explore
				shapefilePath = ProjectSettings.GlobalizePath("res://data/roads/MajorRoads.shp");
			}

			/*var lines = new List<Geometry>();
			while (reader.Read())
			{
				var geom = reader.Geometry;
				if (geom is LineString || geom is MultiLineString)
					lines.Add(geom);
			}

			var polygonizer = new Polygonizer();
			polygonizer.Add(lines);
			var polygons = polygonizer.GetPolygons();

			foreach (Polygon poly in polygons)
			{
				var meshInstance = CreateMeshFromPolygon(poly);
				AddChild(meshInstance);
			}*/

			Geometry stateGeometry;
			foreach (var feature in Shapefile.ReadAllFeatures(shapefilePath, new ShapefileReaderOptions {  GeometryBuilderMode = GeometryBuilderMode.SkipInvalidShapes} ))
			{
				var found = false;

				var entityName = "z";
				foreach (var attrName in feature.Attributes.GetNames())
				{
					if ((entities == "countries" && attrName == "Country") || (entities == "states" && attrName == "NAME") || (entities == "roads" && attrName == "OBJECTID"))
					//if (attrName == "NAME" && (feature.Attributes[attrName] as string == "Idaho" || feature.Attributes[attrName] as string == "Florida" || feature.Attributes[attrName] as string == "Georgia"))
					{
						entityName = feature.Attributes[attrName] as string;
						GD.Print($"{attrName}: {feature.Attributes[attrName]}");
						found = true;
					//	break;
					}
				}

				if (found)
				{
					GD.Print("found!");
					stateGeometry = feature.Geometry;
					//var polygons = LineStringExtracter.GetLines(stateGeometry); // Was trying to read roads here but it wasn't obvious how; holding off
					var polygons = PolygonalExtracter.GetPolygonals<List<Geometry>>(stateGeometry);

					GD.Print($"Total polygons: {polygons.Count}");

					var lines = new List<Geometry>();
					foreach (var geometry in polygons)
					{
						GD.Print("Parsing out polygons");
						if (geometry is Polygon || geometry is MultiPolygon)
						{
							lines.Add(geometry);
						}
						else
						{
							GD.Print($"{geometry.GetType()}");
						}
					}

					GD.Print($"Lines: {lines.Count}");
					/*var polygonizer = new Polygonizer();
					polygonizer.Add(lines);

					var actualPolygons = polygonizer.GetPolygons();

					GD.Print($"Polygons after Polygonizer: {actualPolygons.Count}");
					
					foreach (Polygon poly in actualPolygons)
					{
						var meshInstance = CreateMeshFromPolygon(poly);
						AddChild(meshInstance);
					}*/

					var triangulator = new PolygonTriangulator(lines[0]);
					var triangles = triangulator.GetTriangles();

					var count = 0;
					List<ArrayMesh> meshList = new List<ArrayMesh>();
					foreach (var triangle in triangles)
					{
						var poly = triangle.ToPolygon(new GeometryFactory());
						//var meshInstance = CreateMeshFromPolygon(poly);
						//AddChild(meshInstance);

						var arrayMesh = CreateArrayMeshFromPolygon(poly);
						meshList.Add(arrayMesh);

						count++;
					}

					var meshInstance = MergeAllTheMeshes(meshList);

					meshInstance.MaterialOverride = GetEntityMaterial();
					AddChild(meshInstance);

					// - This was intended to place the mesh at the origin but it didin't do anything for as I could tell, probably needs to be the local transform?
					//meshInstance.GlobalTransform = new Transform3D(Basis.Identity, new Vector3(0, 0, 0));

					// Save off mesh
					var savePath = $"user://{entities}/{entityName}.tres";

					var error = ResourceSaver.Save(meshInstance.Mesh, savePath);
					GD.Print("Save result: ", error);
					GD.Print("Surface count: ", meshInstance.Mesh.GetSurfaceCount());


					//GD.Print("Finished creating mesh!");

					GD.Print($"Total meshes: {count}");

					/*List<Polygon> filtered = new();
					foreach (Polygon outer in actualPolygons)
					{
						bool isContained = false;
						foreach (Polygon other in actualPolygons)
						{
							if (outer == other) continue;

							if (other.Contains(outer))
							{
								isContained = true;
								break;
							}
						}
						if (!isContained)
							filtered.Add(outer);
					}

					foreach(var poly in filtered)
					{
						var meshInstance = CreateMeshFromPolygon(poly);
						AddChild(meshInstance);
					}*/

					var polygon = new List<Vector3>();

					//var i = 0;
					/*GD.Print($"Total Coordinates: {stateGeometry.NumPoints}");
					GD.Print($"Number of Geometries: {stateGeometry.NumGeometries}");
					GD.Print($"Number of Polygons: {polygons.Count}");

					foreach (var statePolygon in polygons)
					{
						/*for (var index = 0; index < statePolygon.Coordinates.Length; index++)
						{
							var coordinate = statePolygon.Coordinates[index];
							polygon.Add(new Vector3(-(float)coordinate.X, 0, (float)coordinate.Y));
							//GD.Print($"X: {polygon[index].X} Z: {polygon[index].Z}");

							/*polygon.Add(new Vector3((float)coordinate.X + 80, (float)coordinate.Y - 25, 0));
							if (index < 3)
							{
								GD.Print($"X: {polygon[index].X} Y: {polygon[index].Y}");
							}*/

							/*if (index < 6)
							{
								GD.Print($"X: {polygon[index].X} Y: {polygon[index].Y}");
							}

							if(index == 6)
							{
								break;
							}
						}*/

						/*GD.Print($"Total Vertices in List: {polygon.Count}");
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
						mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Points, arrays);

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
					break;*/
				}
			}
        }
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	#region Private Methods
	/*
	private MeshInstance3D CreateMeshFromPolygon(Polygon poly)
	{
		//GD.Print("Creating mesh...");
		var coords = poly.ExteriorRing.Coordinates;
		var vertices = new List<Vector3>();
		var indices = new List<int>();

		// Convert coordinates to Vector3
		foreach (var c in coords)
		{
			vertices.Add(new Vector3((float)-c.X, 0, (float)c.Y)); // Flat mesh
																   //GD.Print($"X: {-c.X} Z: {c.Y}");
		}

		// Simple fan triangulation
		for (int i = 1; i < vertices.Count - 1; i++)
		{
			indices.Add(0);
			indices.Add(i);
			indices.Add(i + 1);
		}

		// Build mesh
		var mesh = new ArrayMesh();
		var arrays = new Godot.Collections.Array();
		arrays.Resize((int)Mesh.ArrayType.Max);
		arrays[(int)Mesh.ArrayType.Vertex] = new Godot.Collections.Array<Vector3>(vertices).ToArray();
		arrays[(int)Mesh.ArrayType.Index] = new Godot.Collections.Array<int>(indices).ToArray();
		mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
		//mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Points, arrays);

		var meshInstance = new MeshInstance3D();
		meshInstance.Mesh = mesh;

		// Optional: add material
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = new Color(0.2f, 0.6f, 0.8f);
		meshInstance.SetSurfaceOverrideMaterial(0, mat);

		//GD.Print("Finished creating mesh!");
		return meshInstance;
	}
	*/

	private ArrayMesh CreateArrayMeshFromPolygon(Polygon poly)
	{
		//GD.Print("Creating mesh...");
		var coords = poly.ExteriorRing.Coordinates;
		var vertices = new List<Vector3>();
		var indices = new List<int>();

		// Convert coordinates to Vector3
		foreach (var c in coords)
		{
			vertices.Add(new Vector3((float)-c.X, 0, (float)c.Y)); // Flat mesh
																   //GD.Print($"X: {-c.X} Z: {c.Y}");
		}

		// Simple fan triangulation
		for (int i = 1; i < vertices.Count - 1; i++)
		{
			indices.Add(0);
			indices.Add(i);
			indices.Add(i + 1);
		}

		// Build mesh
		var mesh = new ArrayMesh();
		var arrays = new Godot.Collections.Array();
		arrays.Resize((int)Mesh.ArrayType.Max);
		arrays[(int)Mesh.ArrayType.Vertex] = new Godot.Collections.Array<Vector3>(vertices).ToArray();
		arrays[(int)Mesh.ArrayType.Index] = new Godot.Collections.Array<int>(indices).ToArray();
		mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
		//mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Points, arrays);

		/*var meshInstance = new MeshInstance3D();
		meshInstance.Mesh = mesh;

		// Optional: add material
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = new Color(0.2f, 0.6f, 0.8f);
		meshInstance.SetSurfaceOverrideMaterial(0, mat);

		//GD.Print("Finished creating mesh!");
		return meshInstance;*/
		return mesh;
	}

	private MeshInstance3D MergeAllTheMeshes(List<ArrayMesh> meshList)
	{
		var allVertices = new List<Vector3>();
		var allIndices = new List<int>();
		int vertexOffset = 0;

		foreach (var mesh in meshList)
		{
			for (int surface = 0; surface < mesh.GetSurfaceCount(); surface++)
			{
				var arrays = mesh.SurfaceGetArrays(surface);
				var vertices = (Godot.Collections.Array)arrays[(int)Mesh.ArrayType.Vertex];
				var indices = (Godot.Collections.Array)arrays[(int)Mesh.ArrayType.Index];

				foreach (Vector3 v in vertices)
					allVertices.Add(v);

				foreach (int i in indices)
					allIndices.Add(i + vertexOffset);

				vertexOffset += vertices.Count;
			}
		}

		var combinedMesh = new ArrayMesh();
		var finalArrays = new Godot.Collections.Array();
		finalArrays.Resize((int)Mesh.ArrayType.Max);

		finalArrays[(int)Mesh.ArrayType.Vertex] = allVertices.ToArray();
		finalArrays[(int)Mesh.ArrayType.Index] = allIndices.ToArray();

		combinedMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, finalArrays);

		var meshInstance = new MeshInstance3D();
		meshInstance.Mesh = combinedMesh;

		return meshInstance;
	}

	private Material GetEntityMaterial()
    {
        var material = new StandardMaterial3D();
					
		ShaderMaterial myShaderMaterial = new ShaderMaterial();
		Shader myShader = (Shader)GD.Load(ProjectSettings.GlobalizePath("res://shaders/outline3.gdshader"));
		myShaderMaterial.Shader = myShader;
		myShaderMaterial.SetShaderParameter("outline_color", new Color(0, 0, 0, 1));
		//myShaderMaterial.SetShaderParameter("outline_threshold", 0.001f);

		// Optional: Ensure the main material renders first
		material.RenderPriority = 0;
		myShaderMaterial.RenderPriority = 1; // Render the outline after the main 

		material.AlbedoColor = GetRandomColor();
		//material.NextPass = myShaderMaterial;
		//meshInstance.SetSurfaceOverrideMaterial(0, mat);
		return material;
    }

	private Material GetEntityEdgeMaterial()
    {				
		ShaderMaterial myShaderMaterial = new ShaderMaterial();
		Shader myShader = (Shader)GD.Load(ProjectSettings.GlobalizePath("res://shaders/outline-edge.gdshader"));
		myShaderMaterial.Shader = myShader;
		myShaderMaterial.SetShaderParameter("outline_color", new Color(1, 1, 1, 1)); // Black
		myShaderMaterial.SetShaderParameter("outline_thickness", 5);

		return myShaderMaterial;
    }

	public List<Vector3[]> ExtractBoundaryEdges(Mesh mesh) {
		var edgeMap = new Dictionary<(Vector3, Vector3), int>();
		var arrays = mesh.SurfaceGetArrays(0);
		var vertices = (Vector3[])arrays[(int)Mesh.ArrayType.Vertex];
		var indices = (int[])arrays[(int)Mesh.ArrayType.Index];

		for (int i = 0; i < indices.Length; i += 3) {
			for (int j = 0; j < 3; j++) {
				var v1 = vertices[indices[i + j]];
				var v2 = vertices[indices[i + (j + 1) % 3]];
				var key = (v1, v2);
				var revKey = (v2, v1);

				if (edgeMap.ContainsKey(revKey)) edgeMap[revKey]++;
				else edgeMap[key] = 1;
			}
		}

		var boundaryEdges = new List<Vector3[]>();
		foreach (var kvp in edgeMap) {
			if (kvp.Value == 1) boundaryEdges.Add(new[] { kvp.Key.Item1, kvp.Key.Item2 });
		}
		return boundaryEdges;
	}

	private Color GetRandomColor()
    {
        var color = new Color(
			(float)GD.Randf(),
			(float)GD.Randf(),
			(float)GD.Randf()
		);

		return color;
    }
	#endregion
}
