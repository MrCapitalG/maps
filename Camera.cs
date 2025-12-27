using Godot;

public partial class Camera : Camera3D
{
    [Export] public float PanSpeed = 25f;
    [Export] public float ZoomSpeed = 10f;
    [Export] public float MinHeight = 5f;
    [Export] public float MaxHeight = 125f;

	private float panIncrement = 1.0f;
    private Vector3 targetPosition;
    private float targetHeight;

	private bool isDragging = false;
    private Vector2 dragStart;
    private Vector2 targetOffset;
    private float smoothSpeed = .25f;

	private RayCast3D ray;
	private PopupMenu contextMenu;

	private MeshInstance3D selectedEntity;
	private MeshInstance3D hoveringEntity;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		ray = GetNode<RayCast3D>("RayCast3D");
		contextMenu = GetTree().Root.GetNode<PopupMenu>("Node/UserInterface/PopupMenu");

        targetPosition = GlobalPosition;
        targetHeight = GlobalPosition.Y;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float d = (float)delta;

		GlobalPosition = GlobalPosition.Lerp(targetPosition, (float)delta * smoothSpeed);

		panIncrement = 1.0f;
		// Accelerator; helps move around faster when zoomed out
		if (Input.IsKeyPressed(Key.Shift))
        {
            panIncrement = 5.0f;
        }

		Vector2 inputDir = Vector2.Zero;
		if (Input.IsKeyPressed(Key.W))
		{
			inputDir.Y += panIncrement;
		}

		if (Input.IsKeyPressed(Key.A))
		{
			inputDir.X += panIncrement;
		}

		if (Input.IsKeyPressed(Key.S))
		{
			inputDir.Y -= panIncrement;
		}

		if (Input.IsKeyPressed(Key.D))
		{
			inputDir.X -= panIncrement;
		}

		Vector3 panDir = new Vector3(inputDir.X, 0, inputDir.Y);//.Normalized();
		targetPosition += panDir * PanSpeed * d;

        // Smooth position interpolation
        Vector3 current = GlobalPosition;
        current.X = Mathf.Lerp(current.X, targetPosition.X, PanSpeed * d);
        current.Z = Mathf.Lerp(current.Z, targetPosition.Z, PanSpeed * d);
        current.Y = Mathf.Lerp(current.Y, targetHeight, ZoomSpeed * d);
        GlobalPosition = current;

		/*//var camera = GetNode<Camera3D>("Camera");

		// Get forward direction (negative Z axis in Godot)
		Vector3 forward = -this.GlobalTransform.Basis.Z;

		// Move forward when W is pressed, backward when S is pressed
		float speed = 5.0f;
		Vector3 velocity = Vector3.Zero;

		if (Input.IsActionPressed("move_forward"))
			velocity += forward;
		if (Input.IsActionPressed("move_backward"))
			velocity -= forward;

		this.GlobalTranslate(velocity * speed * (float)delta);*/
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.IsPressed())
        {
            if (mouseEvent.ButtonIndex == MouseButton.WheelUp)
			{
                //targetHeight = Mathf.Max(MinHeight, targetHeight - 2f);
				targetHeight = Mathf.Max(MinHeight, targetHeight - ZoomSpeed);

			}
            else if (mouseEvent.ButtonIndex == MouseButton.WheelDown)
			{
                //targetHeight = Mathf.Min(MaxHeight, targetHeight + 2f);
				targetHeight = Mathf.Min(MaxHeight, targetHeight + ZoomSpeed);
			}
        }

		if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Middle)
            {
                isDragging = mouseButton.Pressed;
                if (isDragging)
                    dragStart = GetViewport().GetMousePosition();
            }
        }

		if (@event is InputEventMouseMotion mouseMotion)
        {
            HighlightAMuthaFucka(mouseMotion.Position, false);
        }

        if (@event is InputEventMouseMotion motion && isDragging)
        {
			Vector2 delta = motion.Relative;
			Vector3 right = -GlobalTransform.Basis.X; // camera's right
			Vector3 up = GlobalTransform.Basis.Y;     // camera's up
			Vector3 pan = (right * delta.X + up * delta.Y) * smoothSpeed;
			targetPosition += pan;
        }

		if (@event is InputEventMouseButton mouseClickEvent && mouseClickEvent.ButtonIndex == MouseButton.Left && mouseClickEvent.Pressed)
		{
			HighlightAMuthaFucka(mouseClickEvent.Position, true);
		}
		else if (@event is InputEventMouseButton mouseRightClickEvent && mouseRightClickEvent.ButtonIndex == MouseButton.Right && mouseRightClickEvent.Pressed)
		{
			Vector2 mousePos = mouseRightClickEvent.Position;
			Vector3 from = ProjectRayOrigin(mousePos);
			Vector3 to = from + ProjectRayNormal(mousePos) * 1000;

			ray.TargetPosition = ToLocal(to);
			ray.ForceRaycastUpdate();

			if (ray.IsColliding())
			{			
				contextMenu.Position = new Vector2I((int)mousePos.X, (int)mousePos.Y);
				contextMenu.Visible = true;
			}
		}

		/*if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			if (mouseEvent.ButtonIndex == MouseButton.WheelUp)
			{
				this.GlobalTranslate(-this.GlobalTransform.Basis.Z * moveSpeed);
			}
			else if (mouseEvent.ButtonIndex == MouseButton.WheelDown)
			{
				this.GlobalTranslate(this.GlobalTransform.Basis.Z * moveSpeed);
			}
		}*/
	}

	private void HighlightAMuthaFucka(Vector2 mousePosition, bool select)
    {
        GD.Print("Casting rays like a boss...");
		Vector3 from = ProjectRayOrigin(mousePosition);
		Vector3 to = from + ProjectRayNormal(mousePosition) * 1000;

		ray.TargetPosition = ToLocal(to);
		ray.ForceRaycastUpdate();

		if (ray.IsColliding())
		{
			Node3D clicked = ray.GetCollider() as Node3D;
			var id = clicked.GetMeta("id");
			GD.Print($"Clicked on: {id}");

			foreach(Node3D child in clicked.GetChildren())
			{
				GD.Print($"Child: {child.Name}");
				if(child.Name == $"{id}-edge")
				{
					if(child is MeshInstance3D meshInstance3D)
					{
						if(meshInstance3D.MaterialOverride is StandardMaterial3D material)
						{
							if(material.AlbedoColor != Colors.White)
							{
								if(selectedEntity != null)
                                {
                                    if(selectedEntity.MaterialOverride is StandardMaterial3D selectedMaterial)
                                    {
                                        selectedMaterial.AlbedoColor = Colors.Black;
                                    }
                                }

								material.AlbedoColor = Colors.White;
							}
						}
						else
						{
							StandardMaterial3D unselectedMaterial = new StandardMaterial3D();
							unselectedMaterial.AlbedoColor = new Color(0, 0, 0);

							if(hoveringEntity != null)
							{
								hoveringEntity.MaterialOverride = unselectedMaterial;
							}

							StandardMaterial3D selectedMaterial = new StandardMaterial3D();
							selectedMaterial.AlbedoColor = new Color(0, 1, 0);

							meshInstance3D.MaterialOverride = selectedMaterial;
							hoveringEntity = meshInstance3D;
						}
					}

					break;
				}
			}
		}
    }
}