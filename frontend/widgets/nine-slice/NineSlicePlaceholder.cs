using Godot;

// What a widget with an image shows in edit mode while it has no picture: a drop zone, as the
// image fields of menus have, that lights up while a PNG or GIF is dragged over it.
// Fills its parent; on stream, with edit mode off, it shows nothing.
public partial class NineSlicePlaceholder : Control
{
	private readonly DropZone _zone = new();

	// Whether the widget has no picture to draw.
	public bool Empty { get; set; }

	public NineSlicePlaceholder()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		// A narrow box can't spill over its edge.
		ClipContents = true;

		AddChild(_zone);
		_zone.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_zone.MouseFilter = MouseFilterEnum.Ignore;

		var icon = new TextureRect
		{
			Texture = Icons.Load("upload"),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered,
			MouseFilter = MouseFilterEnum.Ignore,
		};
		var text = new Label
		{
			Text = "Drag a PNG or GIF here",
			HorizontalAlignment = HorizontalAlignment.Center,
			// Wraps in a narrow box instead of being cut off.
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			MouseFilter = MouseFilterEnum.Ignore,
		};
		var rows = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
		rows.AddChild(icon);
		rows.AddChild(text);
		_zone.AddChild(rows);
		_zone.Tinted = [icon, text];
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		Visible = Empty && EditMode.Editing;
		_zone.Hovered = Visible && !Modal.Blocks(this)
			&& FileDrag.Files is [string first, ..]
			&& first.GetExtension().ToLowerInvariant() is "png" or "gif"
			&& _zone.GetGlobalRect().HasPoint(DropPoint.In(this))
			&& !FloatingPanel.Hides(this, DropPoint.In(this));
	}
}
