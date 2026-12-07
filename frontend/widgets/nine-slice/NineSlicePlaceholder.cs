using System.Linq;
using Godot;

// What a widget with an image shows in edit mode while it has no picture: a drop zone, as the
// image fields of menus have, that lights up while an image is dragged over it.
// Fills its parent; on stream, with edit mode off, it shows nothing.
public partial class NineSlicePlaceholder : Control
{
	private readonly DropZone _zone = new();

	// Whether the widget has no picture to draw.
	public bool Empty { get; set; }

	// Whether a drop here would reach the widget: if not, the zone doesn't light up.
	public bool TakesDrops { get; set; } = true;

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
			Text = "Drag an image here",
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
		_zone.Hovered = Visible && TakesDrops && !Modal.Blocks(this)
			&& FileDrag.Files is [string first, ..]
			&& ImageContent.Extensions.Contains(first.GetExtension().ToLowerInvariant())
			&& _zone.GetGlobalRect().HasPoint(DropPoint.In(this))
			&& !FloatingPanel.Hides(this, DropPoint.In(this));
	}
}
